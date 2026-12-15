using DosyaPortali.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DosyaPortali.Controllers
{
    [Authorize(Roles = "Admin")]
    public class LogController : Controller
    {
        private readonly AppDbContext _context;

        public LogController(AppDbContext context)
        {
            _context = context;
        }

        public ActionResult Index()
        {
            return View();
        }

        public async Task<ActionResult> List()
        {
            var logs = await _context.ActivityLogs
                .OrderByDescending(l => l.Created)
                .Take(100)
                .Select(l => new { l.UserName, l.Message, l.Created })
                .ToListAsync();

            return Json(logs);
        }
    }
}
