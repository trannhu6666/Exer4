using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Exer4.Models // Đổi tên Namespace theo Project của bạn nhé
{
    public class Agent
    {
        [Key]
        public int AgentId { get; set; }

        [Required]
        [StringLength(100)]
        public string AgentName { get; set; } = default!;

        [Required]
        public string? Address { get; set; }

        // Mối quan hệ: 1 Đại lý có nhiều Đơn hàng
        public ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}