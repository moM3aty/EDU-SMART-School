using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SchoolSystem.Models
{
    public class StudentFee
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [Display(Name = "الطالب")]
        public int StudentId { get; set; }

        [ForeignKey("StudentId")]
        public Student Student { get; set; }

        [Required(ErrorMessage = "عنوان الرسم مطلوب")]
        [Display(Name = "البند المالي")]
        public string Title { get; set; } 

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "المبلغ الإجمالي")]
        public decimal TotalAmount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "المبلغ المدفوع")]
        public decimal PaidAmount { get; set; } = 0;

        [Required]
        [Display(Name = "تاريخ الاستحقاق")]
        [DataType(DataType.Date)]
        public DateTime DueDate { get; set; }

        [Display(Name = "حالة الدفع")]
        public string Status
        {
            get
            {
                if (PaidAmount >= TotalAmount) return "مدفوع بالكامل";
                if (PaidAmount > 0) return "مدفوع جزئياً";
                if (DateTime.Now > DueDate) return "متأخر";
                return "غير مدفوع";
            }
        }
    }
}