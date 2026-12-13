using DosyaPortali.Models;
using DosyaPortali.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DosyaPortali.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly FileRepository _fileRepository;
        private readonly CategoryRepository _categoryRepository;
        private readonly UserManager<AppUser> _userManager;

        public AdminController(FileRepository fileRepository, CategoryRepository categoryRepository, UserManager<AppUser> userManager)
        {
            _fileRepository = fileRepository;
            _categoryRepository = categoryRepository;
            _userManager = userManager;
        }

        public ActionResult Index()
        {
            return View();
        }

        public async Task<ActionResult> Counts()
        {
            var files = await _fileRepository.Where(f => true).CountAsync();
            var categories = await _categoryRepository.Where(c => true).CountAsync();
            var users = await _userManager.Users.CountAsync();

            return Json(new { files, categories, users });
        }
    }
}
