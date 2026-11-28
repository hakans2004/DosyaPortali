using AspNetCoreHero.ToastNotification.Abstractions;
using AutoMapper;
using DosyaPortali.Repositories;
using DosyaPortali.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DosyaPortali.Controllers
{
    [Authorize(Roles = "Admin")]
    public class UserController : Controller
    {
        private readonly UserRepository _userRepository;
        private readonly FileRepository _fileRepository;
        private readonly IMapper _mapper;
        private readonly INotyfService _notyf;

        public UserController(UserRepository userRepository, FileRepository fileRepository, IMapper mapper, INotyfService notyf)
        {
            _userRepository = userRepository;
            _fileRepository = fileRepository;
            _mapper = mapper;
            _notyf = notyf;
        }

        public async Task<ActionResult> Index()
        {
            var users = await _userRepository.GetAllAsync();
            var userModels = _mapper.Map<List<UserModel>>(users);
            return View(userModels);
        }

        public async Task<ActionResult> Update(int id)
        {
            var user = await _userRepository.GetByIdAsync(id);

            if (user == null)
            {
                return NotFound();
            }

            var userModel = _mapper.Map<UserModel>(user);
            return View(userModel);
        }

        [HttpPost]
        public async Task<ActionResult> Update(UserModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _userRepository.GetByIdAsync(model.Id);

            if (user == null)
            {
                return NotFound();
            }

            var emailExists = await _userRepository.Where(u => u.Email == model.Email && u.Id != model.Id).AnyAsync();

            if (emailExists)
            {
                _notyf.Error("Girilen e-posta adresi kayıtlıdır!");
                return View(model);
            }

            if (user.Role == "Admin" && model.Role != "Admin")
            {
                var adminCount = await _userRepository.Where(u => u.Role == "Admin").CountAsync();

                if (adminCount < 2)
                {
                    _notyf.Error("Sistemde en az bir adet yönetici üye olması gerekir!");
                    return View(model);
                }
            }

            user.FullName = model.FullName;
            user.Email = model.Email;
            user.Role = model.Role;
            await _userRepository.UpdateAsync(user);
            _notyf.Success("Kullanıcı güncellendi.");

            return RedirectToAction("Index");
        }

        public async Task<ActionResult> Delete(int id)
        {
            var user = await _userRepository.GetByIdAsync(id);

            if (user == null)
            {
                return NotFound();
            }

            var userModel = _mapper.Map<UserModel>(user);
            return View(userModel);
        }

        [HttpPost]
        public async Task<ActionResult> Delete(UserModel model)
        {
            var user = await _userRepository.GetByIdAsync(model.Id);

            if (user == null)
            {
                return NotFound();
            }

            if (user.Role == "Admin")
            {
                var adminCount = await _userRepository.Where(u => u.Role == "Admin").CountAsync();

                if (adminCount < 2)
                {
                    _notyf.Error("Sistemde en az bir adet yönetici üye olması gerekir!");
                    return RedirectToAction("Index");
                }
            }

            var hasFiles = await _fileRepository.Where(f => f.AppUserId == model.Id).AnyAsync();

            if (hasFiles)
            {
                _notyf.Error("Bu kullanıcının yüklediği dosyalar var, önce dosyaları silin!");
                return RedirectToAction("Index");
            }

            await _userRepository.DeleteAsync(model.Id);
            _notyf.Success("Kullanıcı silindi.");

            return RedirectToAction("Index");
        }
    }
}