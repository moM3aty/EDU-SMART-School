using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SchoolSystem.Models
{
    public class LeaveRequest
    {
        public int Id { get; set; }
        [Required]
        public int TeacherId { get; set; } // أو الموظف
        public Teacher Teacher { get; set; }
        [Required, Display(Name = "نوع الإجازة")]
        public string LeaveType { get; set; } // مرضي، سنوي، طارئ
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Reason { get; set; }
        public string Status { get; set; } = "Pending"; // Pending, Approved, Rejected
        [Display(Name = "ملاحظات المدير")]
        public string AdminComments { get; set; }
    }
}