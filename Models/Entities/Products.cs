using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Brud_Application.Server.Models.Entities
{
    public class Products
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Pro_id { get; set; }

        public string Pro_name { get; set; }
        public string description { get; set; }
        public List<ProductSizes> Sizes { get; set; }
    }
}
