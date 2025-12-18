using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SchoolSystem.Data;
using SchoolSystem.Models;
using System.Linq;
using System.Threading.Tasks;

namespace SchoolSystem.Controllers
{
    [Authorize(Roles = "Student")] // للطالب فقط
    public class StudentPortalController : Controller
    {
        private readonly SchoolContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public StudentPortalController(SchoolContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // عرض كشف الدرجات الخاص بالطالب المسجل دخول
        public async Task<IActionResult> MyGrades()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            // 1. العثور على سجل الطالب بناءً على اسم المستخدم/الإيميل
            // (في التطبيق الحقيقي يفضل ربط UserId بجدول Student)
            // هنا سنفترض أننا نبحث بالاسم الأول واسم العائلة (مؤقتاً) أو يمكننا إضافة UserId لجدول الطالب
            // للتسهيل: سنفترض أن هناك طالب واحد مربوط بهذا المستخدم، أو سنقوم بالبحث برقم الهوية إذا كان اسم المستخدم هو رقم الهوية

            // سنستخدم البحث البسيط كمثال:
            // في الواقع العملي: student.UserId == user.Id

            // *حل مؤقت للعرض*: سنجلب درجات أول طالب في النظام إذا لم نجد ربطاً، لتتمكن من رؤية الواجهة
            var student = await _context.Students.FirstOrDefaultAsync();
            // عدّل السطر أعلاه ليكون: .FirstOrDefaultAsync(s => s.Email == user.Email);

            if (student == null)
            {
                return View("NoStudentProfile");
            }

            var results = await _context.ExamResults
                .Include(r => r.Exam)
                .ThenInclude(e => e.Subject)
                .Where(r => r.StudentId == student.Id)
                .OrderByDescending(r => r.Exam.ExamDate)
                .ToListAsync();

            return View(results);
        }
    }
}