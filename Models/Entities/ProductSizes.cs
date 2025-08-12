using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Brud_Application.Server.Models.Entities
{

    public class ProductSizes
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]

        public int Id { get; set; }
        public int Pro_id { get; set; }
        public string size { get; set; } = string.Empty;
        public float price { get; set; }
        public int quantity { get; set; }
        public Products product { get; set; }
    }
}
