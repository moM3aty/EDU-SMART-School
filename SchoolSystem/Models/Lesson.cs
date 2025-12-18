using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SchoolSystem.Models
{
    public class Lesson
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "عنوان الدرس مطلوب")]
        [Display(Name = "عنوان الدرس")]
        public string Title { get; set; }

        [Display(Name = "المحتوى / الشرح")]
        [DataType(DataType.MultilineText)]
        public string Content { get; set; }

        [Display(Name = "رابط ملف مرفق")]
        public string FilePath { get; set; } 

        [Display(Name = "تاريخ الدرس")]
        [DataType(DataType.Date)]
        public DateTime Date { get; set; } = DateTime.Now;

        [Required]
        [Display(Name = "المادة")]
        public int SubjectId { get; set; }
        public Subject Subject { get; set; }

        [Required]
        [Display(Name = "الفصل الدراسي")]
        public int ClassroomId { get; set; }
        public Classroom Classroom { get; set; }
    }
}