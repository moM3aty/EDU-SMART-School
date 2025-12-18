using System;
using System.ComponentModel.DataAnnotations;

namespace SchoolSystem.Models
{
    public class Assignment
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [Display(Name = "عنوان الواجب")]
        public string Title { get; set; }

        [Display(Name = "الوصف")]
        public string Description { get; set; }

        [Required]
        [Display(Name = "تاريخ التسليم")]
        public DateTime DueDate { get; set; }

        [Display(Name = "الدرجة المستحقة")]
        public int MaxGrade { get; set; } = 10;

        public int ClassroomId { get; set; }
        public Classroom Classroom { get; set; }

        public int SubjectId { get; set; }
        public Subject Subject { get; set; }
    }
}