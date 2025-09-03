namespace Brud_Application.Server.Models.DTOs
{
    public class OrderItemsDto
    {
        public int ProductId { get; set; }
        public string? ProductName { get; set; }
        public string? size { get; set; }
        public decimal price { get; set; }
        public int quantity { get; set; }
    }
}
