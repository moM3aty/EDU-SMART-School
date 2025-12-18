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
    [Authorize(Roles = "Admin,Teacher,Student")]
    public class ExamsController : Controller
    {
        private readonly SchoolContext _context;

        public ExamsController(SchoolContext context)
        {
            _context = context;
        }

        // عرض جدول الاختبارات
        public async Task<IActionResult> Index()
        {
            var exams = await _context.Exams
                .Include(e => e.Classroom)
                .Include(e => e.Subject)
                .OrderBy(e => e.ExamDate)
                .ToListAsync();
            return View(exams);
        }

        // إنشاء اختبار جديد (Admin & Teacher Only)
        [Authorize(Roles = "Admin,Teacher")]
        public IActionResult Create()
        {
            ViewData["ClassroomId"] = new SelectList(_context.Classrooms, "Id", "Name");
            ViewData["SubjectId"] = new SelectList(_context.Subjects, "Id", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Teacher")]
        public async Task<IActionResult> Create(Exam exam)
        {
            if (ModelState.IsValid)
            {
                _context.Add(exam);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["ClassroomId"] = new SelectList(_context.Classrooms, "Id", "Name", exam.ClassroomId);
            ViewData["SubjectId"] = new SelectList(_context.Subjects, "Id", "Name", exam.SubjectId);
            return View(exam);
        }
    }
}