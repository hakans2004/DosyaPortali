using AspNetCoreHero.ToastNotification.Abstractions;
using AutoMapper;
using DosyaPortali.Models;
using DosyaPortali.Repositories;
using DosyaPortali.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DosyaPortali.Controllers
{
    [Authorize(Roles = "Admin")]
    public class UserController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly FileRepository _fileRepository;
        private readonly IMapper _mapper;
        private readonly INotyfService _notyf;

        public UserController(UserManager<AppUser> userManager, FileRepository fileRepository, IMapper mapper, INotyfService notyf)
        {
            _userManager = userManager;
            _fileRepository = fileRepository;
            _mapper = mapper;
            _notyf = notyf;
        }

        public async Task<ActionResult> Index()
        {
            var users = await _userManager.Users.ToListAsync();
            var userModels = new List<UserModel>();

            foreach (var user in users)
            {
                userModels.Add(await ToModelAsync(user));
            }

            return View(userModels);
        }

        public async Task<ActionResult> Update(int id)
        {
            var user = await _userManager.FindByIdAsync(id.ToString());

            if (user == null)
            {
                return NotFound();
            }

            return View(await ToModelAsync(user));
        }

        [HttpPost]
        public async Task<ActionResult> Update(UserModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _userManager.FindByIdAsync(model.Id.ToString());

            if (user == null)
            {
                return NotFound();
            }

            var other = await _userManager.FindByEmailAsync(model.Email);

            if (other != null && other.Id != user.Id)
            {
                _notyf.Error("Girilen e-posta adresi kayıtlıdır!");
                return View(model);
            }

            if (model.Role != "Admin" && await IsLastAdminAsync(user))
            {
                _notyf.Error("Sistemde en az bir adet yönetici üye olması gerekir!");
                return View(model);
            }

            user.FullName = model.FullName;
            user.Email = model.Email;
            user.UserName = model.Email;

            var result = await _userManager.UpdateAsync(user);

            if (!result.Succeeded)
            {
                _notyf.Error("Kullanıcı güncellenemedi!");
                return View(model);
            }

            var roles = await _userManager.GetRolesAsync(user);
            await _userManager.RemoveFromRolesAsync(user, roles);
            await _userManager.AddToRoleAsync(user, model.Role);
            _notyf.Success("Kullanıcı güncellendi.");

            return RedirectToAction("Index");
        }

        public async Task<ActionResult> Delete(int id)
        {
            var user = await _userManager.FindByIdAsync(id.ToString());

            if (user == null)
            {
                return NotFound();
            }

            return View(await ToModelAsync(user));
        }

        [HttpPost]
        public async Task<ActionResult> Delete(UserModel model)
        {
            var user = await _userManager.FindByIdAsync(model.Id.ToString());

            if (user == null)
            {
                return NotFound();
            }

            if (await IsLastAdminAsync(user))
            {
                _notyf.Error("Sistemde en az bir adet yönetici üye olması gerekir!");
                return RedirectToAction("Index");
            }

            var hasFiles = await _fileRepository.Where(f => f.AppUserId == model.Id).AnyAsync();

            if (hasFiles)
            {
                _notyf.Error("Bu kullanıcının yüklediği dosyalar var, önce dosyaları silin!");
                return RedirectToAction("Index");
            }

            await _userManager.DeleteAsync(user);
            _notyf.Success("Kullanıcı silindi.");

            return RedirectToAction("Index");
        }

        private async Task<UserModel> ToModelAsync(AppUser user)
        {
            var model = _mapper.Map<UserModel>(user);
            var roles = await _userManager.GetRolesAsync(user);
            model.Role = roles.FirstOrDefault() ?? "User";
            return model;
        }

        private async Task<bool> IsLastAdminAsync(AppUser user)
        {
            if (!await _userManager.IsInRoleAsync(user, "Admin"))
            {
                return false;
            }

            var admins = await _userManager.GetUsersInRoleAsync("Admin");
            return admins.Count < 2;
        }
    }
}