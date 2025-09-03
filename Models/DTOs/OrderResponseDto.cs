namespace Brud_Application.Server.Models.DTOs
{
    public class OrderResponseDto
    {
        public int OrderId { get; set; }
        public int? UserId { get; set; }
        public DateTime CreatedDate { get; set; }
        public decimal TotalPrice { get; set; }
        public string Status { get; set; }
        public List<OrderItemsDto> Items { get; set; } = new List<OrderItemsDto>();
    }
}
