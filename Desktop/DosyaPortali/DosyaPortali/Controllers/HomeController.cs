using System.Security.Claims;
using AspNetCoreHero.ToastNotification.Abstractions;
using DosyaPortali.Models;
using DosyaPortali.Repositories;
using DosyaPortali.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DosyaPortali.Controllers
{
    public class HomeController : Controller
    {
        private readonly UserRepository _userRepository;
        private readonly INotyfService _notyf;

        public HomeController(UserRepository userRepository, INotyfService notyf)
        {
            _userRepository = userRepository;
            _notyf = notyf;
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

            var hash = AppUser.HashPassword(model.Password);
            var user = await _userRepository
                .Where(u => u.Email == model.Email && u.PasswordHash == hash)
                .SingleOrDefaultAsync();

            if (user == null)
            {
                _notyf.Error("E-posta veya parola geçersizdir!");
                return View(model);
            }

            if (user.Role != "Admin")
            {
                _notyf.Error("Bu bölüme sadece yöneticiler girebilir!");
                return View(model);
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.FullName),
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role)
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            var properties = new AuthenticationProperties
            {
                AllowRefresh = true,
                IsPersistent = model.RememberMe
            };

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal, properties);

            return RedirectToAction("Index", "Admin");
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

            var emailExists = await _userRepository.Where(u => u.Email == model.Email).AnyAsync();

            if (emailExists)
            {
                _notyf.Error("Girilen e-posta adresi kayıtlıdır!");
                return View(model);
            }

            var user = new AppUser
            {
                FullName = model.FullName,
                Email = model.Email,
                PasswordHash = AppUser.HashPassword(model.Password),
                Role = "User"
            };

            await _userRepository.AddAsync(user);
            _notyf.Success("Üye kaydı yapılmıştır. Oturum açınız.");

            return RedirectToAction("Login");
        }

        public async Task<ActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }

        public ActionResult AccessDenied()
        {
            return View();
        }
    }
}