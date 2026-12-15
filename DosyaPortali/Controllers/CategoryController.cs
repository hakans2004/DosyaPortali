using AspNetCoreHero.ToastNotification.Abstractions;
using AutoMapper;
using DosyaPortali.Hubs;
using DosyaPortali.Models;
using DosyaPortali.Services;
using DosyaPortali.Repositories;
using DosyaPortali.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace DosyaPortali.Controllers
{
    [Authorize(Roles = "Admin")]
    public class CategoryController : Controller
    {
        private readonly CategoryRepository _categoryRepository;
        private readonly FileRepository _fileRepository;
        private readonly IMapper _mapper;
        private readonly INotyfService _notify;

        private readonly IHubContext<GeneralHub> _hub;

        private readonly ActivityService _activity;

        public CategoryController(CategoryRepository categoryRepository, FileRepository fileRepository, IMapper mapper, INotyfService notify, IHubContext<GeneralHub> hub, ActivityService activity)
        {
            _activity = activity;
            _hub = hub;
            _categoryRepository = categoryRepository;
            _fileRepository = fileRepository;
            _mapper = mapper;
            _notify = notify;
        }

        public async Task<ActionResult> Index()
        {
            var categories = await _categoryRepository.GetAllAsync();
            var categoryModels = _mapper.Map<List<CategoryModel>>(categories);
            return View(categoryModels);
        }

        public ActionResult Add()
        {
            return View(new CategoryModel { IsActive = true });
        }

        [HttpPost]
        public async Task<ActionResult> Add(CategoryModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var exists = await _categoryRepository.Where(c => c.Name == model.Name).AnyAsync();

            if (exists)
            {
                _notify.Error("Girilen kategori adı kayıtlıdır!");
                return View(model);
            }

            var category = _mapper.Map<Category>(model);
            category.Created = DateTime.Now;
            category.Updated = DateTime.Now;
            await _categoryRepository.AddAsync(category);
            await _hub.Clients.All.SendAsync("onChange", "Kategori eklendi.");
            await _activity.LogAsync(User.Identity?.Name ?? "-", "Kategori ekledi.");
            _notify.Success("Kategori eklendi.");

            return RedirectToAction("Index");
        }

        public async Task<ActionResult> Update(int id)
        {
            var category = await _categoryRepository.GetByIdAsync(id);

            if (category == null)
            {
                return NotFound();
            }

            var categoryModel = _mapper.Map<CategoryModel>(category);
            return View(categoryModel);
        }

        [HttpPost]
        public async Task<ActionResult> Update(CategoryModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var category = await _categoryRepository.GetByIdAsync(model.Id);

            if (category == null)
            {
                return NotFound();
            }

            var exists = await _categoryRepository.Where(c => c.Name == model.Name && c.Id != model.Id).AnyAsync();

            if (exists)
            {
                _notify.Error("Girilen kategori adı kayıtlıdır!");
                return View(model);
            }

            category.Name = model.Name;
            category.IsActive = model.IsActive;
            category.Updated = DateTime.Now;
            await _categoryRepository.UpdateAsync(category);
            _notify.Success("Kategori güncellendi.");

            return RedirectToAction("Index");
        }

        public async Task<ActionResult> Delete(int id)
        {
            var category = await _categoryRepository.GetByIdAsync(id);

            if (category == null)
            {
                return NotFound();
            }

            var categoryModel = _mapper.Map<CategoryModel>(category);
            return View(categoryModel);
        }

        [HttpPost]
        public async Task<ActionResult> Delete(CategoryModel model)
        {
            var hasFiles = await _fileRepository.Where(f => f.CategoryId == model.Id).AnyAsync();

            if (hasFiles)
            {
                _notify.Error("Bu kategoride dosya var, önce dosyaları silin!");
                return RedirectToAction("Index");
            }

            await _categoryRepository.DeleteAsync(model.Id);
            await _hub.Clients.All.SendAsync("onChange", "Kategori silindi.");
            await _activity.LogAsync(User.Identity?.Name ?? "-", "Kategori sildi.");
            _notify.Success("Kategori silindi.");

            return RedirectToAction("Index");
        }
    }
}