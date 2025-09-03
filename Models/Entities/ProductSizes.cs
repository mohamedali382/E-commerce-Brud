using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Brud_Application.Server.Models.Entities
{

    public class ProductSizes
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]

        public int SizeId { get; set; }

        [ForeignKey("Products")]
        public int ProductId { get; set; }
        public string size { get; set; } = string.Empty;
        public decimal price { get; set; }
        public int quantity { get; set; }
        public Products product { get; set; }
    }
}
