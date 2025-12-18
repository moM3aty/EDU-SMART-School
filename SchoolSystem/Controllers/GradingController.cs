using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SchoolSystem.Data;
using SchoolSystem.Models;
using SchoolSystem.ViewModels;
using System.Linq;
using System.Threading.Tasks;

namespace SchoolSystem.Controllers
{
    [Authorize(Roles = "Admin,Teacher")]
    public class GradingController : Controller
    {
        private readonly SchoolContext _context;

        public GradingController(SchoolContext context)
        {
            _context = context;
        }

        // 1. عرض صفحة رصد الدرجات لامتحان معين
        [HttpGet]
        public async Task<IActionResult> Index(int examId)
        {
            var exam = await _context.Exams
                .Include(e => e.Classroom)
                .Include(e => e.Subject)
                .FirstOrDefaultAsync(e => e.Id == examId);

            if (exam == null) return NotFound();

            // جلب الطلاب في هذا الفصل
            var students = await _context.Students
                .Where(s => s.GradeLevel == exam.Classroom.GradeLevel) // أو شرط الربط بالفصل
                .ToListAsync();

            // جلب الدرجات المسجلة سابقاً إن وجدت
            var existingResults = await _context.ExamResults
                .Where(r => r.ExamId == examId)
                .ToListAsync();

            var viewModel = new ExamGradingViewModel
            {
                ExamId = exam.Id,
                ExamTitle = exam.Title,
                SubjectName = exam.Subject.Name,
                ClassroomName = exam.Classroom.Name,
                MaxScore = exam.MaxScore,
                StudentGrades = students.Select(s => {
                    var result = existingResults.FirstOrDefault(r => r.StudentId == s.Id);
                    return new StudentGradeItem
                    {
                        StudentId = s.Id,
                        StudentName = $"{s.FirstName} {s.LastName}",
                        Score = result?.Score ?? 0,
                        Feedback = result?.TeacherFeedback,
                        IsGradedBefore = result != null
                    };
                }).ToList()
            };

            return View(viewModel);
        }

        // 2. حفظ الدرجات
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(ExamGradingViewModel model)
        {
            if (ModelState.IsValid)
            {
                foreach (var item in model.StudentGrades)
                {
                    // البحث عن نتيجة سابقة لتحديثها
                    var existingResult = await _context.ExamResults
                        .FirstOrDefaultAsync(r => r.ExamId == model.ExamId && r.StudentId == item.StudentId);

                    if (existingResult != null)
                    {
                        existingResult.Score = item.Score;
                        existingResult.TeacherFeedback = item.Feedback;
                        _context.Update(existingResult);
                    }
                    else
                    {
                        // إضافة نتيجة جديدة
                        var newResult = new ExamResult
                        {
                            ExamId = model.ExamId,
                            StudentId = item.StudentId,
                            Score = item.Score,
                            TeacherFeedback = item.Feedback
                        };
                        _context.Add(newResult);
                    }
                }
                await _context.SaveChangesAsync();
                return RedirectToAction("Index", "Exams");
            }
            return View("Index", model);
        }
    }
}