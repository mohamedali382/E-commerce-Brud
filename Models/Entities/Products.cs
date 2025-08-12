using System.Collections;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Brud_Application.Server.Models.Entities
{
    public class Products
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Pro_id { get; set; }
        public string Pro_name { get; set; } = string.Empty;
        public string description { get; set; } = string.Empty;
        public bool deleted { get; set; } = false;
        public ICollection<ProductSizes> sizes { get; set; }
    }
}
