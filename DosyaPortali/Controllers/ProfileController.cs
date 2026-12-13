using AspNetCoreHero.ToastNotification.Abstractions;
using DosyaPortali.Models;
using DosyaPortali.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace DosyaPortali.Controllers
{
    [Authorize]
    public class ProfileController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly INotyfService _notyf;

        public ProfileController(UserManager<AppUser> userManager, SignInManager<AppUser> signInManager, INotyfService notyf)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _notyf = notyf;
        }

        public async Task<ActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            return View(new ProfileModel { FullName = user!.FullName, Email = user.Email });
        }

        [HttpPost]
        public async Task<ActionResult> Index(ProfileModel model)
        {
            var user = await _userManager.GetUserAsync(User);
            model.Email = user!.Email;

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            user.FullName = model.FullName;
            await _userManager.UpdateAsync(user);
            _notyf.Success("Profil güncellendi.");

            return RedirectToAction("Index");
        }

        public ActionResult Password()
        {
            return View();
        }

        [HttpPost]
        public async Task<ActionResult> Password(PasswordModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _userManager.GetUserAsync(User);
            var result = await _userManager.ChangePasswordAsync(user!, model.CurrentPassword, model.NewPassword);

            if (!result.Succeeded)
            {
                _notyf.Error("Mevcut parola hatalı!");
                return View(model);
            }

            await _signInManager.RefreshSignInAsync(user!);
            _notyf.Success("Parola değiştirildi.");

            return RedirectToAction("Index");
        }
    }
}
