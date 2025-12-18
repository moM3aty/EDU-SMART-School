using System;
using System.ComponentModel.DataAnnotations;

namespace SchoolSystem.Models
{
    public class HealthRecord
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int StudentId { get; set; }
        public Student Student { get; set; }

        [Required(ErrorMessage = "نوع السجل مطلوب")]
        [Display(Name = "النوع")]
        public string Type { get; set; } 

        [Required]
        [Display(Name = "التفاصيل / التشخيص")]
        public string Description { get; set; }

        [Display(Name = "الإجراء المتخذ / الدواء")]
        public string ActionTaken { get; set; }

        [Display(Name = "تاريخ التسجيل")]
        public DateTime Date { get; set; } = DateTime.Now;

        [Display(Name = "ملاحظات للطوارئ")]
        public bool IsEmergency { get; set; } = false;
    }
}