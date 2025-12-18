using System.ComponentModel.DataAnnotations;

namespace SchoolSystem.Models
{
    public class Classroom
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "اسم الفصل مطلوب")]
        [Display(Name = "اسم الفصل")]
        public string Name { get; set; } 

        [Required]
        [Display(Name = "المرحلة")]
        public string GradeLevel { get; set; } 

        [Display(Name = "السعة القصوى")]
        public int Capacity { get; set; } = 30;

        [Display(Name = "ملاحظات")]
        public string Description { get; set; }
    }
}