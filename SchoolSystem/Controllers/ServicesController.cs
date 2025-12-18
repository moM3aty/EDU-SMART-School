using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SchoolSystem.Data;
using SchoolSystem.Models;
using System.Linq;
using System.Threading.Tasks;

namespace SchoolSystem.Controllers
{
    [Authorize(Roles = "Admin,HR")]
    public class ServicesController : Controller
    {
        private readonly SchoolContext _context;

        public ServicesController(SchoolContext context)
        {
            _context = context;
        }

        // --- الصحة المدرسية ---
        public async Task<IActionResult> Health()
        {
            var records = await _context.HealthRecords
                .Include(h => h.Student)
                .OrderByDescending(h => h.Date)
                .ToListAsync();
            return View(records);
        }

        public IActionResult CreateHealthRecord()
        {
            ViewData["StudentId"] = new SelectList(_context.Students, "Id", "FirstName");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateHealthRecord(HealthRecord record)
        {
            if (ModelState.IsValid)
            {
                _context.Add(record);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Health));
            }
            ViewData["StudentId"] = new SelectList(_context.Students, "Id", "FirstName", record.StudentId);
            return View(record);
        }

        // --- النقل المدرسي ---
        public async Task<IActionResult> Transport()
        {
            return View(await _context.Buses.ToListAsync());
        }

        public IActionResult CreateBus()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateBus(Bus bus)
        {
            if (ModelState.IsValid)
            {
                _context.Add(bus);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Transport));
            }
            return View(bus);
        }
    }
}