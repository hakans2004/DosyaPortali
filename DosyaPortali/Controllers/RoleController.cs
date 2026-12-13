using AspNetCoreHero.ToastNotification.Abstractions;
using AutoMapper;
using DosyaPortali.Models;
using DosyaPortali.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DosyaPortali.Controllers
{
    [Authorize(Roles = "Admin")]
    public class RoleController : Controller
    {
        private readonly RoleManager<AppRole> _roleManager;
        private readonly UserManager<AppUser> _userManager;
        private readonly IMapper _mapper;
        private readonly INotyfService _notyf;

        public RoleController(RoleManager<AppRole> roleManager, UserManager<AppUser> userManager, IMapper mapper, INotyfService notyf)
        {
            _roleManager = roleManager;
            _userManager = userManager;
            _mapper = mapper;
            _notyf = notyf;
        }

        public async Task<ActionResult> Index()
        {
            var roles = await _roleManager.Roles.ToListAsync();
            var roleModels = _mapper.Map<List<RoleModel>>(roles);
            return View(roleModels);
        }

        public ActionResult Add()
        {
            return View(new RoleModel());
        }

        [HttpPost]
        public async Task<ActionResult> Add(RoleModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            if (await _roleManager.RoleExistsAsync(model.Name))
            {
                _notyf.Error("Girilen rol adı kayıtlıdır!");
                return View(model);
            }

            var result = await _roleManager.CreateAsync(new AppRole { Name = model.Name });

            if (!result.Succeeded)
            {
                _notyf.Error("Rol eklenemedi!");
                return View(model);
            }

            _notyf.Success("Rol eklendi.");
            return RedirectToAction("Index");
        }

        public async Task<ActionResult> Delete(int id)
        {
            var role = await _roleManager.FindByIdAsync(id.ToString());

            if (role == null)
            {
                return NotFound();
            }

            return View(_mapper.Map<RoleModel>(role));
        }

        [HttpPost]
        public async Task<ActionResult> Delete(RoleModel model)
        {
            var role = await _roleManager.FindByIdAsync(model.Id.ToString());

            if (role == null)
            {
                return NotFound();
            }

            if (role.Name == "Admin" || role.Name == "User")
            {
                _notyf.Error("Admin ve User rolleri silinemez!");
                return RedirectToAction("Index");
            }

            var users = await _userManager.GetUsersInRoleAsync(role.Name!);

            if (users.Count > 0)
            {
                _notyf.Error("Bu role sahip kullanıcılar var!");
                return RedirectToAction("Index");
            }

            await _roleManager.DeleteAsync(role);
            _notyf.Success("Rol silindi.");
            return RedirectToAction("Index");
        }
    }
}
