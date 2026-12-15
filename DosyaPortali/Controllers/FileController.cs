using System.Security.Claims;
using AspNetCoreHero.ToastNotification.Abstractions;
using AutoMapper;
using DosyaPortali.Helpers;
using DosyaPortali.Hubs;
using DosyaPortali.Models;
using DosyaPortali.Services;
using DosyaPortali.Repositories;
using DosyaPortali.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace DosyaPortali.Controllers
{
    [Authorize(Roles = "Admin")]
    public class FileController : Controller
    {
        private readonly FileRepository _fileRepository;
        private readonly CategoryRepository _categoryRepository;
        private readonly IMapper _mapper;
        private readonly INotyfService _notify;
        private readonly UserFileRepository _userFileRepository;
        private readonly UserManager<AppUser> _userManager;


        private readonly IHubContext<GeneralHub> _hub;

        private readonly ActivityService _activity;
        private readonly SettingRepository _settingRepository;

        public FileController(FileRepository fileRepository, CategoryRepository categoryRepository, IMapper mapper, INotyfService notify, UserFileRepository userFileRepository, UserManager<AppUser> userManager, IHubContext<GeneralHub> hub, ActivityService activity, SettingRepository settingRepository)
        {
            _activity = activity;
            _settingRepository = settingRepository;
            _hub = hub;
            _fileRepository = fileRepository;
            _categoryRepository = categoryRepository;
            _mapper = mapper;
            _notify = notify;
            _userFileRepository = userFileRepository;
            _userManager = userManager;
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
            var files = await _fileRepository.GetAllWithDetailsAsync();
            var fileModels = _mapper.Map<List<FileModel>>(files);
            return Json(fileModels);
        }

        private bool IsAjax
        {
            get { return Request.Headers["X-Requested-With"] == "XMLHttpRequest"; }
        }

        private async Task<ActionResult> AddFailedAsync(FileModel model)
        {
            if (IsAjax)
            {
                var message = string.Join(" ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
                return Json(new { status = false, message });
            }

            await FillCategoriesAsync();
            return View(model);
        }

        public async Task<ActionResult> Add()
        {
            await FillCategoriesAsync();
            return View(new FileModel { IsActive = true });
        }

        [HttpPost]
        public async Task<ActionResult> Add(FileModel model)
        {
            var setting = await _settingRepository.GetAsync();

            if (model.UploadFile == null)
            {
                ModelState.AddModelError("UploadFile", "Bir dosya seçiniz!");
            }

            if (!ModelState.IsValid)
            {
                return await AddFailedAsync(model);
            }

            var file = model.UploadFile!;
            var extension = Path.GetExtension(file.FileName).ToLower();

            if (setting.IsBlocked(extension))
            {
                ModelState.AddModelError("UploadFile", "Bu dosya türüne izin verilmiyor!");
                return await AddFailedAsync(model);
            }

            if (file.Length > setting.MaxFileBytes)
            {
                ModelState.AddModelError("UploadFile", $"Dosya en fazla {setting.MaxFileSizeMb} MB olabilir!");
                return await AddFailedAsync(model);
            }

            Directory.CreateDirectory(UploadFolder);

            var storedName = Guid.NewGuid().ToString() + extension;
            var path = Path.Combine(UploadFolder, storedName);

            using (var stream = new FileStream(path, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            var item = new FileItem
            {
                Title = model.Title,
                Description = model.Description,
                StoredFileName = storedName,
                OriginalName = file.FileName,
                ContentType = file.ContentType,
                SizeBytes = file.Length,
                CategoryId = model.CategoryId,
                AppUserId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!),
                IsActive = model.IsActive,
                IsPublic = model.IsPublic,
                Created = DateTime.Now,
                Updated = DateTime.Now
            };

            await _fileRepository.AddAsync(item);
            await _hub.Clients.All.SendAsync("onChange", "Yeni dosya yüklendi.");
            await _activity.LogAsync(User.Identity?.Name ?? "-", $"\"{item.Title}\" dosyasını yükledi.");
            _notify.Success("Dosya yüklendi.");

            if (IsAjax)
            {
                return Json(new { status = true, redirect = Url.Action("Index") });
            }

            return RedirectToAction("Index");
        }

        public async Task<ActionResult> Update(int id)
        {
            var file = await _fileRepository.GetByIdAsync(id);

            if (file == null)
            {
                return NotFound();
            }

            var fileModel = _mapper.Map<FileModel>(file);
            await FillCategoriesAsync();

            return View(fileModel);
        }

        [HttpPost]
        public async Task<ActionResult> Update(FileModel model)
        {
            if (!ModelState.IsValid)
            {
                await FillCategoriesAsync();
                return View(model);
            }

            var file = await _fileRepository.GetByIdAsync(model.Id);

            if (file == null)
            {
                return NotFound();
            }

            file.Title = model.Title;
            file.Description = model.Description;
            file.CategoryId = model.CategoryId;
            file.IsActive = model.IsActive;
            file.IsPublic = model.IsPublic;
            file.Updated = DateTime.Now;

            await _fileRepository.UpdateAsync(file);
            _notify.Success("Dosya bilgileri güncellendi.");

            return RedirectToAction("Index");
        }

        public async Task<ActionResult> Preview(int id)
        {
            var file = await _fileRepository.GetByIdAsync(id);

            if (file == null)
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

            var path = Path.Combine(UploadFolder, file.StoredFileName);

            if (!System.IO.File.Exists(path))
            {
                return NotFound();
            }

            return PhysicalFile(path, file.ContentType, file.OriginalName);
        }

        [HttpPost]
        public async Task<ActionResult> Delete(int id)
        {
            var result = new ResultModel();
            var file = await _fileRepository.GetByIdAsync(id);

            if (file == null)
            {
                result.Status = false;
                result.Message = "Dosya bulunamadı.";
                return Json(result);
            }

            var path = Path.Combine(UploadFolder, file.StoredFileName);

            if (System.IO.File.Exists(path))
            {
                System.IO.File.Delete(path);
            }

            await _fileRepository.DeleteAsync(id);
            await _hub.Clients.All.SendAsync("onChange", "Dosya silindi.");
            await _activity.LogAsync(User.Identity?.Name ?? "-", $"\"{file.Title}\" dosyasını sildi.");

            result.Status = true;
            result.Message = "Dosya silindi.";
            return Json(result);
        }

        public async Task<ActionResult> Access(int id)
        {
            var file = await _fileRepository.GetByIdAsync(id);

            if (file == null)
            {
                return NotFound();
            }

            var users = await _userManager.Users.Where(u => u.Id != file.AppUserId).ToListAsync();
            var selected = await _userFileRepository.Where(u => u.FileItemId == id).Select(u => u.AppUserId).ToListAsync();

            var model = new FileAccessModel
            {
                FileId = file.Id,
                Title = file.Title,
                Users = _mapper.Map<List<UserModel>>(users),
                SelectedUserIds = selected
            };

            return View(model);
        }

        [HttpPost]
        public async Task<ActionResult> Access(FileAccessModel model)
        {
            var oldRecords = await _userFileRepository.Where(u => u.FileItemId == model.FileId).ToListAsync();

            foreach (var record in oldRecords)
            {
                await _userFileRepository.DeleteAsync(record.Id);
            }

            foreach (var userId in model.SelectedUserIds)
            {
                await _userFileRepository.AddAsync(new UserFile { FileItemId = model.FileId, AppUserId = userId });
            }

            _notify.Success("Dosya erişimi güncellendi.");

            return RedirectToAction("Index");
        }

        private async Task FillCategoriesAsync()
        {
            var categories = await _categoryRepository.GetAllAsync();

            ViewBag.Categories = categories.Select(c => new SelectListItem
            {
                Text = c.Name,
                Value = c.Id.ToString()
            }).ToList();
        }
    }
}