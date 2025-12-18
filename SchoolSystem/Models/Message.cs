using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SchoolSystem.Models
{
    public class Message
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "عنوان الرسالة مطلوب")]
        [Display(Name = "العنوان")]
        public string Subject { get; set; }

        [Required(ErrorMessage = "نص الرسالة مطلوب")]
        [Display(Name = "الرسالة")]
        public string Body { get; set; }

        [Display(Name = "تاريخ الإرسال")]
        public DateTime SentDate { get; set; } = DateTime.Now;

        public bool IsRead { get; set; } = false;

        [Required]
        public string SenderId { get; set; }
        [ForeignKey("SenderId")]
        public ApplicationUser Sender { get; set; }

        [Required(ErrorMessage = "يجب تحديد المستلم")]
        [Display(Name = "إلى")]
        public string ReceiverId { get; set; }
        [ForeignKey("ReceiverId")]
        public ApplicationUser Receiver { get; set; }
    }
}