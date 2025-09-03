using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Brud_Application.Server.Models.Entities
{
    public class Orders
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int OrderId { get; set; }
        public int UserId { get; set; }
        public Users User { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        public decimal TotalPrice { get; set; }
        public List<OrderItems> OrderItems { get; set; } = new List<OrderItems>();
        public string OrderStatus { get;set; }

    }
}
