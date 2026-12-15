using AspNetCoreHero.ToastNotification.Abstractions;
using AutoMapper;
using DosyaPortali.Hubs;
using DosyaPortali.Models;
using DosyaPortali.Services;
using DosyaPortali.Repositories;
using DosyaPortali.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace DosyaPortali.Controllers
{
    [Authorize(Roles = "Admin")]
    public class UserController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly RoleManager<AppRole> _roleManager;
        private readonly FileRepository _fileRepository;
        private readonly IMapper _mapper;
        private readonly INotyfService _notyf;

        private readonly IHubContext<GeneralHub> _hub;

        private readonly ActivityService _activity;

        public UserController(UserManager<AppUser> userManager, RoleManager<AppRole> roleManager, FileRepository fileRepository, IMapper mapper, INotyfService notyf, IHubContext<GeneralHub> hub, ActivityService activity)
        {
            _activity = activity;
            _hub = hub;
            _userManager = userManager;
            _roleManager = roleManager;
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

        public ActionResult Add()
        {
            return View(new RegisterModel());
        }

        [HttpPost]
        public async Task<ActionResult> Add(RegisterModel model)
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
                _notyf.Error("Kullanıcı eklenemedi!");
                return View(model);
            }

            await _userManager.AddToRoleAsync(user, "User");
            _notyf.Success("Kullanıcı eklendi.");
            await _hub.Clients.All.SendAsync("onChange", "Kullanıcı eklendi.");
            await _activity.LogAsync(User.Identity?.Name ?? "-", $"{user.Email} kullanıcısını ekledi.");

            return RedirectToAction("Index");
        }

        public async Task<ActionResult> Roles(int id)
        {
            var user = await _userManager.FindByIdAsync(id.ToString());

            if (user == null)
            {
                return NotFound();
            }

            var roles = await _roleManager.Roles.ToListAsync();
            var userRoles = await _userManager.GetRolesAsync(user);

            var model = new UserRoleModel
            {
                UserId = user.Id,
                FullName = user.FullName,
                AllRoles = roles.Select(r => r.Name!).ToList(),
                SelectedRoles = userRoles.ToList()
            };

            return View(model);
        }

        [HttpPost]
        public async Task<ActionResult> Roles(UserRoleModel model)
        {
            var user = await _userManager.FindByIdAsync(model.UserId.ToString());

            if (user == null)
            {
                return NotFound();
            }

            if (!model.SelectedRoles.Contains("Admin") && await IsLastAdminAsync(user))
            {
                _notyf.Error("Sistemde en az bir adet yönetici üye olması gerekir!");
                return RedirectToAction("Index");
            }

            var userRoles = await _userManager.GetRolesAsync(user);
            await _userManager.RemoveFromRolesAsync(user, userRoles);
            await _userManager.AddToRolesAsync(user, model.SelectedRoles);
            _notyf.Success("Kullanıcı rolleri güncellendi.");

            return RedirectToAction("Index");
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

            user.FullName = model.FullName;
            user.Email = model.Email;
            user.UserName = model.Email;

            var result = await _userManager.UpdateAsync(user);

            if (!result.Succeeded)
            {
                _notyf.Error("Kullanıcı güncellenemedi!");
                return View(model);
            }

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
            await _hub.Clients.All.SendAsync("onChange", "Kullanıcı silindi.");
            await _activity.LogAsync(User.Identity?.Name ?? "-", $"{user.Email} kullanıcısını sildi.");
            _notyf.Success("Kullanıcı silindi.");

            return RedirectToAction("Index");
        }

        private async Task<UserModel> ToModelAsync(AppUser user)
        {
            var model = _mapper.Map<UserModel>(user);
            var roles = await _userManager.GetRolesAsync(user);
            model.Roles = roles.ToList();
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