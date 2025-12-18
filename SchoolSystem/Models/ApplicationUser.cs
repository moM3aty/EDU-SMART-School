using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace SchoolSystem.Models
{
    // يرث من IdentityUser لإضافة خصائص الأمان الأساسية
    public class ApplicationUser : IdentityUser
    {
        [Display(Name = "الاسم الكامل")]
        public string FullName { get; set; }

        public string UserType { get; set; } // "Employee", "Student", "Parent"

        // يمكن ربط المستخدم بجدول آخر
        public int? RelatedEntityId { get; set; } // StudentId or TeacherId
    }

    // تعريف أسماء الأدوار كثوابت لمنع الأخطاء الإملائية
    public static class Roles
    {
        public const string Admin = "Admin";
        public const string Teacher = "Teacher";
        public const string Student = "Student";
        public const string Parent = "Parent";
    }
}