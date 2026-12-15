using AspNetCoreHero.ToastNotification.Abstractions;
using DosyaPortali.Repositories;
using DosyaPortali.Services;
using DosyaPortali.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DosyaPortali.Controllers
{
    [Authorize(Roles = "Admin")]
    public class SettingController : Controller
    {
        private readonly SettingRepository _settingRepository;
        private readonly ActivityService _activity;
        private readonly INotyfService _notify;

        public SettingController(SettingRepository settingRepository, ActivityService activity, INotyfService notify)
        {
            _settingRepository = settingRepository;
            _activity = activity;
            _notify = notify;
        }

        public async Task<ActionResult> Index()
        {
            var setting = await _settingRepository.GetAsync();

            return View(new SettingModel
            {
                StorageLimitMb = setting.StorageLimitMb,
                MaxFileSizeMb = setting.MaxFileSizeMb,
                BlockedExtensions = setting.BlockedExtensions
            });
        }

        [HttpPost]
        public async Task<ActionResult> Index(SettingModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var extensions = model.BlockedExtensions
                .Split(new[] { ',', ' ', ';' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(e => e.Trim().ToLower())
                .Select(e => e.StartsWith(".") ? e : "." + e)
                .Distinct();

            var setting = await _settingRepository.GetAsync();
            setting.StorageLimitMb = model.StorageLimitMb;
            setting.MaxFileSizeMb = model.MaxFileSizeMb;
            setting.BlockedExtensions = string.Join(",", extensions);
            await _settingRepository.UpdateAsync(setting);

            await _activity.LogAsync(User.Identity?.Name ?? "-", "Site ayarlarını güncelledi.");
            _notify.Success("Ayarlar kaydedildi.");

            return RedirectToAction("Index");
        }
    }
}
