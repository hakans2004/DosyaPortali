using System.Security.Claims;
using AspNetCoreHero.ToastNotification.Abstractions;
using AutoMapper;
using DosyaPortali.Helpers;
using DosyaPortali.Hubs;
using DosyaPortali.Models;
using DosyaPortali.Repositories;
using DosyaPortali.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace DosyaPortali.Controllers
{
    [Authorize]
    public class MyFileController : Controller
    {
        private readonly FileRepository _fileRepository;
        private readonly CategoryRepository _categoryRepository;
        private readonly UserFileRepository _userFileRepository;
        private readonly IMapper _mapper;
        private readonly INotyfService _notify;

        private static readonly string[] BlockedExtensions = { ".exe", ".bat", ".cmd", ".msi", ".ps1", ".vbs" };
        private const long MaxFileSize = 20 * 1024 * 1024;
        private const long StorageLimit = 200 * 1024 * 1024;

        private readonly IHubContext<GeneralHub> _hub;

        public MyFileController(FileRepository fileRepository, CategoryRepository categoryRepository, UserFileRepository userFileRepository, IMapper mapper, INotyfService notify, IHubContext<GeneralHub> hub)
        {
            _hub = hub;
            _fileRepository = fileRepository;
            _categoryRepository = categoryRepository;
            _userFileRepository = userFileRepository;
            _mapper = mapper;
            _notify = notify;
        }

        private int UserId
        {
            get { return int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!); }
        }

        private string UploadFolder
        {
            get { return Path.Combine(Directory.GetCurrentDirectory(), "Uploads"); }
        }

        public ActionResult Index()
        {
            return View();
        }

        public async Task<ActionResult> List()
        {
            var files = await _fileRepository.GetForUserAsync(UserId);
            var fileModels = _mapper.Map<List<FileModel>>(files);

            for (var i = 0; i < files.Count; i++)
            {
                fileModels[i].IsOwner = files[i].AppUserId == UserId;
            }

            return Json(fileModels);
        }

        public async Task<ActionResult> Storage()
        {
            var used = await UsedBytesAsync();
            return Json(new { used, limit = StorageLimit });
        }

        private async Task<long> UsedBytesAsync()
        {
            var userId = UserId;
            return await _fileRepository.Where(f => f.AppUserId == userId).SumAsync(f => f.SizeBytes);
        }

        public async Task<ActionResult> Add()
        {
            await FillCategoriesAsync();
            return View(new FileModel());
        }

        [HttpPost]
        public async Task<ActionResult> Add(FileModel model)
        {
            var file = model.UploadFile;

            if (file == null)
            {
                ModelState.AddModelError("UploadFile", "Bir dosya seçiniz!");
            }
            else if (BlockedExtensions.Contains(Path.GetExtension(file.FileName).ToLower()))
            {
                ModelState.AddModelError("UploadFile", "Bu dosya türüne izin verilmiyor!");
            }
            else if (file.Length > MaxFileSize)
            {
                ModelState.AddModelError("UploadFile", "Dosya en fazla 20 MB olabilir!");
            }
            else if (await UsedBytesAsync() + file.Length > StorageLimit)
            {
                ModelState.AddModelError("UploadFile", "Depolama alanınız yetersiz!");
            }

            if (!ModelState.IsValid)
            {
                await FillCategoriesAsync();
                return View(model);
            }

            Directory.CreateDirectory(UploadFolder);
            var storedName = Guid.NewGuid().ToString() + Path.GetExtension(file!.FileName).ToLower();

            using (var stream = new FileStream(Path.Combine(UploadFolder, storedName), FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            await _fileRepository.AddAsync(new FileItem
            {
                Title = model.Title,
                Description = model.Description,
                StoredFileName = storedName,
                OriginalName = file.FileName,
                ContentType = file.ContentType,
                SizeBytes = file.Length,
                CategoryId = model.CategoryId,
                AppUserId = UserId,
                IsActive = true,
                IsPublic = model.IsPublic,
                Created = DateTime.Now,
                Updated = DateTime.Now
            });

            _notify.Success("Dosya yüklendi.");
            await _hub.Clients.All.SendAsync("onChange", "Bir üye dosya yükledi.");
            return RedirectToAction("Index");
        }

        public async Task<ActionResult> Update(int id)
        {
            var file = await _fileRepository.GetByIdAsync(id);

            if (file == null || file.AppUserId != UserId)
            {
                return NotFound();
            }

            await FillCategoriesAsync();
            return View(_mapper.Map<FileModel>(file));
        }

        [HttpPost]
        public async Task<ActionResult> Update(FileModel model)
        {
            var file = await _fileRepository.GetByIdAsync(model.Id);

            if (file == null || file.AppUserId != UserId)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                await FillCategoriesAsync();
                return View(model);
            }

            file.Title = model.Title;
            file.Description = model.Description;
            file.CategoryId = model.CategoryId;
            file.IsPublic = model.IsPublic;
            file.Updated = DateTime.Now;
            await _fileRepository.UpdateAsync(file);

            _notify.Success("Dosya bilgileri güncellendi.");
            return RedirectToAction("Index");
        }

        public async Task<ActionResult> Preview(int id)
        {
            var file = await _fileRepository.GetByIdAsync(id);

            if (file == null || !await _fileRepository.CanViewAsync(file, UserId))
            {
                return NotFound();
            }

            var type = PreviewTypes.Get(file.OriginalName);
            var path = Path.Combine(UploadFolder, file.StoredFileName);

            if (type == null || !System.IO.File.Exists(path))
            {
                return NotFound();
            }

            Response.Headers["X-Content-Type-Options"] = "nosniff";
            return PhysicalFile(path, type);
        }

        public async Task<ActionResult> Download(int id)
        {
            var file = await _fileRepository.GetByIdAsync(id);

            if (file == null)
            {
                return NotFound();
            }

            if (!await _fileRepository.CanViewAsync(file, UserId))
            {
                return NotFound();
            }

            var path = Path.Combine(UploadFolder, file.StoredFileName);

            if (!System.IO.File.Exists(path))
            {
                return NotFound();
            }

            file.DownloadCount++;
            await _fileRepository.UpdateAsync(file);
            await _hub.Clients.All.SendAsync("onChange", "Bir dosya indirildi.");

            return PhysicalFile(path, file.ContentType, file.OriginalName);
        }

        [HttpPost]
        public async Task<ActionResult> Delete(int id)
        {
            var file = await _fileRepository.GetByIdAsync(id);

            if (file == null || file.AppUserId != UserId)
            {
                return Json(new ResultModel { Status = false, Message = "Dosya bulunamadı." });
            }

            var path = Path.Combine(UploadFolder, file.StoredFileName);

            if (System.IO.File.Exists(path))
            {
                System.IO.File.Delete(path);
            }

            await _fileRepository.DeleteAsync(id);
            await _hub.Clients.All.SendAsync("onChange", "Bir üye dosya sildi.");
            return Json(new ResultModel { Status = true, Message = "Dosya silindi." });
        }

        private async Task FillCategoriesAsync()
        {
            var categories = await _categoryRepository.Where(c => c.IsActive).ToListAsync();

            ViewBag.Categories = categories.Select(c => new SelectListItem
            {
                Text = c.Name,
                Value = c.Id.ToString()
            }).ToList();
        }
    }
}
