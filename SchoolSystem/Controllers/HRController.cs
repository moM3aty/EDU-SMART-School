using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SchoolSystem.Data;
using SchoolSystem.Models;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace SchoolSystem.Controllers
{
    [Authorize]
    public class HRController : Controller
    {
        private readonly SchoolContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public HRController(SchoolContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // للأدمن: عرض كل الطلبات
        // للمعلم: عرض طلباته فقط
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            var query = _context.LeaveRequests.Include(l => l.Teacher).AsQueryable();

            if (User.IsInRole("Admin") || User.IsInRole("HR"))
            {
                // المدير يرى كل الطلبات
                return View(await query.OrderByDescending(l => l.StartDate).ToListAsync());
            }
            else
            {
                // الموظف يرى طلباته فقط (سنبحث عن الموظف المرتبط بهذا المستخدم)
                // للتسهيل هنا سنبحث عن المعلم الذي لديه نفس الإيميل
                return View(await query.Where(l => l.Teacher.Email == user.Email).OrderByDescending(l => l.StartDate).ToListAsync());
            }
        }

        // تقديم طلب جديد (للمعلمين)
        [Authorize(Roles = "Teacher,Admin")]
        public IActionResult Apply()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Teacher,Admin")]
        public async Task<IActionResult> Apply(LeaveRequest request)
        {
            var user = await _userManager.GetUserAsync(User);
            // البحث عن المعلم المرتبط بالحساب
            var teacher = await _context.Teachers.FirstOrDefaultAsync(t => t.Email == user.Email);

            if (teacher == null && !User.IsInRole("Admin"))
            {
                ModelState.AddModelError("", "لم يتم العثور على ملف موظف مرتبط بحسابك.");
                return View(request);
            }

            // إذا كان الأدمن يقدم طلب، يجب أن يختار معلم (تجاوزنا هذه النقطة للتسهيل، سنفترض أن المعلم يقدم لنفسه)
            if (teacher != null)
            {
                request.TeacherId = teacher.Id;
                request.Status = "Pending"; // قيد الانتظار

                _context.Add(request);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(request);
        }

        // الموافقة والرفض (للمدير)
        [HttpPost]
        [Authorize(Roles = "Admin,HR")]
        public async Task<IActionResult> UpdateStatus(int id, string status, string comments)
        {
            var request = await _context.LeaveRequests.FindAsync(id);
            if (request != null)
            {
                request.Status = status;
                request.AdminComments = comments;
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}