using System;
using System.ComponentModel.DataAnnotations;

namespace SchoolSystem.Models
{
    public class SchoolEvent
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "عنوان الحدث مطلوب")]
        [Display(Name = "عنوان الحدث")]
        public string Title { get; set; }

        [Display(Name = "التفاصيل")]
        public string Description { get; set; }

        [Required]
        [Display(Name = "تاريخ البداية")]
        public DateTime StartDate { get; set; }

        [Required]
        [Display(Name = "تاريخ النهاية")]
        public DateTime EndDate { get; set; }

        [Display(Name = "حدث عام")]
        public bool IsPublic { get; set; } = true; 

        [Display(Name = "نوع الحدث")]
        public string Type { get; set; }
    }
}