namespace Brud_Application.Server.Models.DTOs
{
    public class ProductDetailsDto
    {
        public string Pro_name { get; set; } = string.Empty;
        public string description { get; set; } = string.Empty;
        public List<ProductSizesDto> Sizes { get; set; } = new List<ProductSizesDto>();
    }
}
