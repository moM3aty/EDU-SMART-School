using System;
using System.ComponentModel.DataAnnotations;

namespace SchoolSystem.Models
{
    public class Student
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "الاسم الأول مطلوب")]
        [Display(Name = "الاسم الأول")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "اسم العائلة مطلوب")]
        [Display(Name = "اسم العائلة")]
        public string LastName { get; set; }

        [Required(ErrorMessage = "رقم الهوية مطلوب")]
        [Display(Name = "رقم الهوية / الجواز")]
        public string NationalId { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "تاريخ الميلاد")]
        public DateTime DateOfBirth { get; set; }

        [Required(ErrorMessage = "المرحلة الدراسية مطلوبة")]
        [Display(Name = "المرحلة الدراسية")]
        public string GradeLevel { get; set; } // e.g., "Primary", "Secondary"

        [Display(Name = "الصف")]
        public string ClassName { get; set; } // e.g., "10-A"

        [Required(ErrorMessage = "اسم ولي الأمر مطلوب")]
        [Display(Name = "اسم ولي الأمر")]
        public string GuardianName { get; set; }

        [Phone]
        [Display(Name = "رقم الهاتف")]
        public string PhoneNumber { get; set; }

        public string Status { get; set; } = "Active"; // Active, Inactive, Suspended
        public DateTime RegistrationDate { get; set; } = DateTime.Now;
    }
}