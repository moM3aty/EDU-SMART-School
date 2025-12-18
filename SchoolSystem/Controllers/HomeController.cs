using Microsoft.AspNetCore.Authorization; 
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SchoolSystem.Data;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace SchoolSystem.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly SchoolContext _context;

        public HomeController(SchoolContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.TotalStudents = await _context.Students.CountAsync();
            ViewBag.TotalTeachers = await _context.Teachers.CountAsync();

            var totalRevenue = await _context.StudentFees.SumAsync(f => f.PaidAmount);
            ViewBag.TotalRevenue = totalRevenue.ToString("N0");

            var today = DateTime.Today;
            var attendanceCount = await _context.Attendances.CountAsync(a => a.Date == today);
            var presentCount = await _context.Attendances.CountAsync(a => a.Date == today && a.IsPresent);
            ViewBag.AttendanceRate = attendanceCount > 0 ? (int)((double)presentCount / attendanceCount * 100) : 0;

            var recentActivities = await _context.Students
                .OrderByDescending(s => s.RegistrationDate)
                .Take(5)
                .Select(s => new
                {
                    Title = "تم تسجيل طالب جديد",
                    Desc = $"تم تسجيل الطالب {s.FirstName} {s.LastName} في {s.GradeLevel}",
                    Time = s.RegistrationDate,
                    Type = "Student"
                })
                .ToListAsync();

            ViewBag.RecentActivities = recentActivities;

            var sixMonthsAgo = DateTime.Today.AddMonths(-6);
            var monthlyData = await _context.StudentFees
                .Where(f => f.DueDate >= sixMonthsAgo)
                .GroupBy(f => new { f.DueDate.Month, f.DueDate.Year })
                .Select(g => new
                {
                    Month = g.Key.Month,
                    Income = g.Sum(x => x.PaidAmount),
                    Expense = g.Sum(x => x.TotalAmount - x.PaidAmount)
                })
                .ToListAsync();

            var labels = monthlyData.Select(d => System.Globalization.CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(d.Month)).ToArray();
            var incomeData = monthlyData.Select(d => d.Income).ToArray();
            var expenseData = monthlyData.Select(d => d.Expense).ToArray();

            ViewBag.ChartLabels = System.Text.Json.JsonSerializer.Serialize(labels);
            ViewBag.ChartIncome = System.Text.Json.JsonSerializer.Serialize(incomeData);
            ViewBag.ChartExpense = System.Text.Json.JsonSerializer.Serialize(expenseData);

            return View();
        }
    }
}