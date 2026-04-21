using Exer4.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Exer4.Models
{
    public class OrderDetail
    {
        [Key]
        public int OrderDetailId { get; set; } // Nên có 1 khóa chính độc lập cho dễ quản lý

        public int OrderId { get; set; }
        [ForeignKey("OrderId")]
        public Order Order { get; set; } = default!;

        public int ItemId { get; set; }
        [ForeignKey("ItemId")]
        public Item Item { get; set; } = default!;

        public int Quantity { get; set; }
        [Column(TypeName = "decimal(18, 2)")]
        public decimal UnitAmount { get; set; }
    }
}