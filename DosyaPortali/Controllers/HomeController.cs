using AspNetCoreHero.ToastNotification.Abstractions;
using DosyaPortali.Hubs;
using DosyaPortali.Models;
using DosyaPortali.Repositories;
using DosyaPortali.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace DosyaPortali.Controllers
{
    public class HomeController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly INotyfService _notyf;
        private readonly CategoryRepository _categoryRepository;

        private readonly IHubContext<GeneralHub> _hub;

        public HomeController(UserManager<AppUser> userManager, SignInManager<AppUser> signInManager, INotyfService notyf, CategoryRepository categoryRepository, IHubContext<GeneralHub> hub)
        {
            _hub = hub;
            _userManager = userManager;
            _signInManager = signInManager;
            _notyf = notyf;
            _categoryRepository = categoryRepository;
        }

        public async Task<ActionResult> Index()
        {
            var categories = await _categoryRepository.Where(c => c.IsActive).ToListAsync();
            return View(categories);
        }

        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<ActionResult> Login(LoginModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _userManager.FindByEmailAsync(model.Email);

            if (user == null || !await _userManager.CheckPasswordAsync(user, model.Password))
            {
                _notyf.Error("E-posta veya parola geçersizdir!");
                return View(model);
            }

            await _signInManager.SignInAsync(user, model.RememberMe);

            if (await _userManager.IsInRoleAsync(user, "Admin"))
            {
                return RedirectToAction("Index", "Admin");
            }

            return RedirectToAction("Index");
        }

        public ActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<ActionResult> Register(RegisterModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            if (await _userManager.FindByEmailAsync(model.Email) != null)
            {
                _notyf.Error("Girilen e-posta adresi kayıtlıdır!");
                return View(model);
            }

            var user = new AppUser
            {
                FullName = model.FullName,
                UserName = model.Email,
                Email = model.Email
            };

            var result = await _userManager.CreateAsync(user, model.Password);

            if (!result.Succeeded)
            {
                _notyf.Error("Üye kaydı yapılamadı. Bilgileri kontrol ediniz!");
                return View(model);
            }

            await _userManager.AddToRoleAsync(user, "User");
            await _hub.Clients.All.SendAsync("onChange", "Yeni üye kaydoldu.");
            _notyf.Success("Üye kaydı yapılmıştır. Oturum açınız.");

            return RedirectToAction("Login");
        }

        public async Task<ActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index");
        }

        public ActionResult AccessDenied()
        {
            return View();
        }
    }
}