using System.Security.Claims;
using System.Security.Cryptography;
using AspNetCoreHero.ToastNotification.Abstractions;
using DosyaPortali.Models;
using DosyaPortali.Services;
using DosyaPortali.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DosyaPortali.Controllers
{
    [Authorize]
    public class ShareController : Controller
    {
        private readonly FileRepository _fileRepository;
        private readonly INotyfService _notify;

        private const int LinkDays = 7;

        private readonly ActivityService _activity;

        public ShareController(FileRepository fileRepository, INotyfService notify, ActivityService activity)
        {
            _activity = activity;
            _fileRepository = fileRepository;
            _notify = notify;
        }

        public async Task<ActionResult> Index(int id)
        {
            var file = await FindManagedFileAsync(id);

            if (file == null)
            {
                return NotFound();
            }

            return View(file);
        }

        [HttpPost]
        public async Task<ActionResult> Create(int id)
        {
            var file = await FindManagedFileAsync(id);

            if (file == null)
            {
                return NotFound();
            }

            file.ShareToken = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
            file.ShareExpires = DateTime.Now.AddDays(LinkDays);
            await _fileRepository.UpdateAsync(file);

            _notify.Success("Paylaşım linki oluşturuldu.");
            await _activity.LogAsync(User.Identity?.Name ?? "-", $"\"{file.Title}\" için paylaşım linki oluşturdu.");
            return RedirectToAction("Index", new { id });
        }

        [HttpPost]
        public async Task<ActionResult> Remove(int id)
        {
            var file = await FindManagedFileAsync(id);

            if (file == null)
            {
                return NotFound();
            }

            file.ShareToken = null;
            file.ShareExpires = null;
            await _fileRepository.UpdateAsync(file);

            _notify.Success("Paylaşım linki kaldırıldı.");
            await _activity.LogAsync(User.Identity?.Name ?? "-", $"\"{file.Title}\" paylaşım linkini kaldırdı.");
            return RedirectToAction("Index", new { id });
        }

        [AllowAnonymous]
        public async Task<ActionResult> Download(string id)
        {
            var file = string.IsNullOrEmpty(id)
                ? null
                : await _fileRepository.Where(f => f.ShareToken == id && f.ShareExpires > DateTime.Now && f.IsActive).FirstOrDefaultAsync();

            if (file == null)
            {
                return Content("Bu bağlantı geçersiz veya süresi dolmuş.", "text/plain; charset=utf-8");
            }

            var path = Path.Combine(Directory.GetCurrentDirectory(), "Uploads", file.StoredFileName);

            if (!System.IO.File.Exists(path))
            {
                return NotFound();
            }

            return PhysicalFile(path, file.ContentType, file.OriginalName);
        }

        private async Task<FileItem?> FindManagedFileAsync(int id)
        {
            var file = await _fileRepository.GetByIdAsync(id);
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            if (file == null || (file.AppUserId != userId && !User.IsInRole("Admin")))
            {
                return null;
            }

            return file;
        }
    }
}
