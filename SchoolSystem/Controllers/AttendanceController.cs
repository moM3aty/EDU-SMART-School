using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SchoolSystem.Data;
using SchoolSystem.Models;
using SchoolSystem.ViewModels;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace SchoolSystem.Controllers
{
    [Authorize(Roles = "Admin,Teacher")]
    public class AttendanceController : Controller
    {
        private readonly SchoolContext _context;

        public AttendanceController(SchoolContext context)
        {
            _context = context;
        }

        // 1. شاشة اختيار الفصل لتسجيل الحضور
        [HttpGet]
        public IActionResult Take(int? classroomId)
        {
            // تحميل قائمة الفصول للقائمة المنسدلة
            ViewBag.Classrooms = new SelectList(_context.Classrooms, "Id", "Name");

            var viewModel = new ClassAttendanceViewModel { Date = DateTime.Now };

            if (classroomId.HasValue)
            {
                // إذا تم اختيار فصل، جلب الطلاب المسجلين فيه (هنا سنفترض أن الطالب لديه حقل ClassName أو سنربطه لاحقاً)
                // للتسهيل في هذا المثال، سنجلب الطلاب الذين لديهم نفس اسم الفصل أو نستخدم الربط المباشر
                var classroom = _context.Classrooms.Find(classroomId);
                if (classroom != null)
                {
                    viewModel.ClassroomId = classroom.Id;
                    viewModel.ClassroomName = classroom.Name;

                    // ملاحظة: يجب أن يكون هناك تطابق بين Student.GradeLevel/ClassName والفصل
                    // هنا سنقوم بجلب الطلاب بناءً على شرط بسيط للمثال
                    var students = _context.Students
                                   .Where(s => s.GradeLevel == classroom.GradeLevel) // منطق الربط يمكن تحسينه
                                   .ToList();

                    viewModel.Students = students.Select(s => new StudentAttendanceItem
                    {
                        StudentId = s.Id,
                        StudentName = $"{s.FirstName} {s.LastName}",
                        IsPresent = true
                    }).ToList();
                }
            }

            return View(viewModel);
        }

        // 2. حفظ الحضور
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Take(ClassAttendanceViewModel model)
        {
            if (model.Students != null && model.Students.Any())
            {
                foreach (var item in model.Students)
                {
                    var attendance = new Attendance
                    {
                        Date = model.Date,
                        ClassroomId = model.ClassroomId,
                        StudentId = item.StudentId,
                        IsPresent = item.IsPresent,
                        Remarks = item.Remarks
                    };
                    _context.Add(attendance);
                }
                await _context.SaveChangesAsync();
                return RedirectToAction("Index", "Home"); // أو توجيه لصفحة نجاح
            }

            // في حالة الخطأ
            ViewBag.Classrooms = new SelectList(_context.Classrooms, "Id", "Name");
            return View(model);
        }
    }
}