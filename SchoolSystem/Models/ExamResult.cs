using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SchoolSystem.Models
{
    public class ExamResult
    {
        [Key]
        public int Id { get; set; }

        public int ExamId { get; set; }
        public Exam Exam { get; set; }

        public int StudentId { get; set; }
        public Student Student { get; set; }

        [Required]
        [Display(Name = "الدرجة المستحقة")]
        public double Score { get; set; }

        [Display(Name = "ملاحظات المعلم")]
        public string TeacherFeedback { get; set; }
    }
}