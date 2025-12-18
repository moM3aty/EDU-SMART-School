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
    [Authorize(Roles = "Admin,Accountant")] 
    public class FinanceController : Controller
    {
        private readonly SchoolContext _context;

        public FinanceController(SchoolContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var fees = _context.StudentFees.Include(f => f.Student);
            return View(await fees.ToListAsync());
        }

        public IActionResult Create()
        {
            ViewData["StudentId"] = new SelectList(_context.Students, "Id", "NationalId"); 
            var students = _context.Students.Select(s => new { Id = s.Id, FullName = s.FirstName + " " + s.LastName }).ToList();
            ViewData["StudentList"] = new SelectList(students, "Id", "FullName");

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(StudentFee studentFee)
        {
            if (ModelState.IsValid)
            {
                _context.Add(studentFee);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            // إعادة تحميل القائمة عند الخطأ
            var students = _context.Students.Select(s => new { Id = s.Id, FullName = s.FirstName + " " + s.LastName }).ToList();
            ViewData["StudentList"] = new SelectList(students, "Id", "FullName", studentFee.StudentId);
            return View(studentFee);
        }
    }
}