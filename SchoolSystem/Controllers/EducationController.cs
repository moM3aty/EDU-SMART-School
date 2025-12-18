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
    public class EducationController : Controller
    {
        private readonly SchoolContext _context;

        public EducationController(SchoolContext context)
        {
            _context = context;
        }

        // لوحة التحكم التعليمية: تعرض الدروس والواجبات الحديثة
        public async Task<IActionResult> Index()
        {
            var lessons = await _context.Lessons
                .Include(l => l.Classroom)
                .Include(l => l.Subject)
                .OrderByDescending(l => l.Date)
                .Take(5)
                .ToListAsync();

            ViewBag.Assignments = await _context.Assignments
                .Include(a => a.Classroom)
                .OrderBy(a => a.DueDate)
                .Take(5)
                .ToListAsync();

            return View(lessons);
        }

        [Authorize(Roles = "Admin,Teacher")]
        public IActionResult CreateLesson()
        {
            ViewData["ClassroomId"] = new SelectList(_context.Classrooms, "Id", "Name");
            ViewData["SubjectId"] = new SelectList(_context.Subjects, "Id", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Teacher")]
        public async Task<IActionResult> CreateLesson(Lesson lesson)
        {
            if (ModelState.IsValid)
            {
                _context.Add(lesson);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["ClassroomId"] = new SelectList(_context.Classrooms, "Id", "Name", lesson.ClassroomId);
            ViewData["SubjectId"] = new SelectList(_context.Subjects, "Id", "Name", lesson.SubjectId);
            return View(lesson);
        }
    }
}