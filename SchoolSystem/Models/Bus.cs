using System.ComponentModel.DataAnnotations;

namespace SchoolSystem.Models
{
    public class Bus
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [Display(Name = "رقم اللوحة")]
        public string PlateNumber { get; set; }

        [Required]
        [Display(Name = "اسم السائق")]
        public string DriverName { get; set; }

        [Required]
        [Display(Name = "رقم هاتف السائق")]
        public string DriverPhone { get; set; }

        [Display(Name = "اسم المسار / المنطقة")]
        public string RouteName { get; set; } 

        [Display(Name = "سعة الحافلة")]
        public int Capacity { get; set; } = 25;

        [Display(Name = "الحالة")]
        public string Status { get; set; } = "Active"; 
    }
}