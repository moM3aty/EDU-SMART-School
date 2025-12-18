using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SchoolSystem.Models
{
    public class Exam
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "عنوان الاختبار مطلوب")]
        [Display(Name = "عنوان الاختبار")]
        public string Title { get; set; } 

        [Required]
        [Display(Name = "تاريخ الاختبار")]
        public DateTime ExamDate { get; set; }

        [Required]
        [Display(Name = "الدرجة العظمى")]
        public int MaxScore { get; set; } = 100;

        [Required]
        public int SubjectId { get; set; }
        public Subject Subject { get; set; }

        [Required]
        public int ClassroomId { get; set; }
        public Classroom Classroom { get; set; }
    }
}