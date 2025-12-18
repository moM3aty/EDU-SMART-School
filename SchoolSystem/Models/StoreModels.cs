using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SchoolSystem.Models
{
    public class Product
    {
        public int Id { get; set; }
        [Required, Display(Name = "اسم المنتج")]
        public string Name { get; set; }
        [Display(Name = "الوصف")]
        public string Description { get; set; }
        [Display(Name = "السعر"), Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }
        [Display(Name = "الكمية في المستودع")]
        public int StockQuantity { get; set; }
        public string ImageUrl { get; set; }
    }

    public class Order
    {
        public int Id { get; set; }
        public DateTime OrderDate { get; set; } = DateTime.Now;
        public string UserId { get; set; } // الطالب أو ولي الأمر
        [ForeignKey("UserId")]
        public ApplicationUser User { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }
        public string Status { get; set; } = "Pending"; // Pending, Paid, Delivered
        public string PaymentTransactionId { get; set; } // API Reference
        public List<OrderItem> OrderItems { get; set; }
    }

    public class OrderItem
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public Order Order { get; set; }
        public int ProductId { get; set; }
        public Product Product { get; set; }
        public int Quantity { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public decimal UnitPrice { get; set; }
    }
}