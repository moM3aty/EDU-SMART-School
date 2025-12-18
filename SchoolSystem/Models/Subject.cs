using System.ComponentModel.DataAnnotations;

namespace SchoolSystem.Models
{
    public class Subject
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "اسم المادة مطلوب")]
        [Display(Name = "اسم المادة")]
        public string Name { get; set; } 

        [Display(Name = "كود المادة")]
        public string Code { get; set; } 

        [Display(Name = "الوصف")]
        public string Description { get; set; }
    }
}