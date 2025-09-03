using Brud_Application.Server.Models.DTOs;
using System.Threading.Tasks;

namespace Brud_Application.Server.Services.Interfaces
{
    public interface IOrdersService
    {
        Task <OrderResponseDto> createOrder(OrderResponseDto order);
        Task<OrderResponseDto> createOrderForGuest(GuestDto user,OrderResponseDto order);
        Task<OrderResponseDto> GetOrderById(int Id);
        Task<List<OrderResponseDto>> GetOrdersByUserId(int Id);
        Task<List<OrderResponseDto>> GetOrders();
        Task<OrderResponseDto> ChangeOrderStatus(int OrderId,string newStatus);
    }
}
