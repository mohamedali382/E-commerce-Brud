using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Brud_Application.Server.Models.Entities
{
    public class OrderItems
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public int OrderId { get; set; }
        public Orders Order { get; set; }
        public int productId { get; set; }
        public string? ProductName { get; set; }
        public string? size { get; set; }
        public decimal price { get; set; }
        public int quantity { get; set; }
    }
}
