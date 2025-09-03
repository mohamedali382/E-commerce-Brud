using Brud_Application.Server.Data;
using Brud_Application.Server.Models.DTOs;
using Brud_Application.Server.Models.Entities;
using Brud_Application.Server.Services.Interfaces;
using Brud_Application.Server.Utilities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Drawing;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Brud_Application.Server.Services
{
    public class OrderService : IOrdersService
    {
        private readonly ApplicationDbContext _context;
        public OrderService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<OrderResponseDto> ChangeOrderStatus(int OrderId, string newStatus)
        {
            var order = await _context.Orders.FindAsync(OrderId);

            if (order == null)
            {
                throw new KeyNotFoundException($"Order with ID {OrderId} not found");
            }
            order.OrderStatus = newStatus.ToLower();

            try
            {
                await _context.SaveChangesAsync();


                return new OrderResponseDto
                {
                    OrderId = order.OrderId,
                    UserId = order.UserId,
                    CreatedDate = order.CreatedDate,
                    TotalPrice = order.TotalPrice,
                    Status = order.OrderStatus,
                    Items = order.OrderItems?.Select(oi => new OrderItemsDto
                    {
                        ProductId = oi.productId,
                        ProductName = oi.ProductName,
                        size = oi.size,
                        price = oi.price,
                        quantity = oi.quantity
                    }).ToList() ?? new List<OrderItemsDto>()
                };
            }
            catch (Exception ex)
            {
                throw new Exception($"Error updating order status: {ex.Message}", ex);
            }

        }
        public async Task<OrderResponseDto> createOrderForGuest(GuestDto user, OrderResponseDto order)
        {
            try
            {
                var existedUser = await _context.Users.FindAsync(user.Email);
                if (existedUser == null)
                {
                    var newUser = new Users
                    {
                        Fname = user.Fname,
                        Lname = user.Lname,
                        Email = user.Email,
                        Phone_number = user.Phone_number,
                        Address = user.Address,
                        Role = "Guest"
                    };
                    _context.Users.Add(newUser);
                    await _context.SaveChangesAsync();
                }
                
            }
            catch(Exception ex)
            {
                throw new Exception("error occured while order created", ex);
            }

        }
        public async Task<OrderResponseDto> createOrder(OrderResponseDto order)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            if (order == null)
            {
                throw new ArgumentException("the order is empty");
            }

            var user = await _context.Users.FindAsync(order.UserId);
            if(user == null)
            {
                throw new ArgumentException("User is not found");
            }
            try
            {
                var newOrder = new Orders
                {
                    UserId = order.UserId,
                    TotalPrice = order.TotalPrice,
                    CreatedDate = order.CreatedDate == default ? DateTime.UtcNow : order.CreatedDate,
                    OrderStatus = string.IsNullOrEmpty(order.Status) ? "pending" : order.Status

                };

                _context.Orders.Add(newOrder);
                await _context.SaveChangesAsync();
                foreach(var Item in order.Items)
                {
                    if(Item.price == 0)
                    {
                        throw new ArgumentException("price can not be equal 0");
                    }
                    if(string.IsNullOrWhiteSpace(Item.size))
                    {
                        throw new ArgumentException("size can not be empty");
                    }
                    if(string.IsNullOrWhiteSpace(Item.ProductName))
                    {
                        throw new ArgumentException("Product name is empty");
                    }
                    if(Item.quantity == 0)
                    {
                        throw new ArgumentException("quantity is equal to zero");
                    }

                    var newOrderItems = new OrderItems
                    {
                        OrderId = newOrder.OrderId,
                        productId = Item.ProductId,
                        ProductName = Item.ProductName,
                        size = Item.size,
                        price = Item.price,
                        quantity = Item.quantity,
                       
                    };
                    _context.OrderItems.Add(newOrderItems);
                }
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return new OrderResponseDto
                {
                    OrderId = order.OrderId,
                    UserId = order.UserId,
                    CreatedDate = order.CreatedDate,
                    TotalPrice = order.TotalPrice,
                    Status = order.Status,
                    Items = order.Items?.Select(o => new OrderItemsDto
                    {
                        ProductId = o.ProductId,
                        ProductName = o.ProductName,
                        size = o.size,
                        price = o.price,
                        quantity = o.quantity
                    }).ToList() ?? new List<OrderItemsDto>()

                };

            }
            catch(Exception ex)
            {
                throw new Exception("error occured while order created", ex);
            }
        }

        public async Task<OrderResponseDto> GetOrderById(int Id)
        {
            var order = await _context.Orders
                .Include(I => I.OrderItems)
                .FirstOrDefaultAsync(I => I.OrderId == Id);

            if (order == null)
            {
                throw new ArgumentException("Order was not found");
            }
            try
            {
                var Ord = new OrderResponseDto
                {
                    OrderId = order.OrderId,
                    UserId = order.UserId,
                    CreatedDate = order.CreatedDate,
                    TotalPrice = order.TotalPrice,
                    Status = order.OrderStatus,
                    Items = order.OrderItems?.Select(o => new OrderItemsDto
                    {
                        ProductId = o.productId,
                        ProductName = o.ProductName,
                        size = o.size,
                        price = o.price,
                        quantity = o.quantity
                    }).ToList() ?? new List<OrderItemsDto>()

                };
                    return Ord;
                
            }
            catch(Exception ex)
            {
                throw new Exception("error occured while order returned", ex);
            }
        }

        public async Task<List<OrderResponseDto>> GetOrders()
        {
            var orders = await _context.Orders
                .Include(o => o.OrderItems)
                .OrderByDescending(o => o.CreatedDate)
                .ToListAsync();
            if (orders == null)
            {
                throw new ArgumentException("no orders found");
            }
            try
            {
                var OrdersDto = orders.Select(O => new OrderResponseDto
                {
                    OrderId = O.OrderId,
                    UserId = O.UserId,
                    TotalPrice = O.TotalPrice,
                    CreatedDate = O.CreatedDate,
                    Status = O.OrderStatus,
                    Items = O.OrderItems.Select(oi => new OrderItemsDto
                    {
                        ProductId = oi.productId,
                        ProductName = oi.ProductName,
                        size = oi.size,
                        price = oi.price,
                        quantity = oi.quantity
                    }).ToList()
                }).ToList();

                return OrdersDto;
            }
            catch(Exception ex)
            {
                throw new Exception("error occured while orders returned", ex);
            }
        }

        public async Task<List<OrderResponseDto>> GetOrdersByUserId(int Id)
        {
            try
            {
                var userExists = await _context.Users.AnyAsync(u => u.ID == Id);
                if (!userExists)
                {
                    throw new KeyNotFoundException($"User with ID {Id} not found");
                }

                var orders = await _context.Orders
                    .Include(o => o.OrderItems)
                    .Include(o => o.User)
                    .Where(o => o.UserId == Id)
                    .OrderByDescending(o => o.CreatedDate)
                    .ToListAsync();

                return orders.Select(order => new OrderResponseDto
                {
                    OrderId = order.OrderId,
                    UserId = order.UserId,
                    CreatedDate = order.CreatedDate,
                    TotalPrice = order.TotalPrice,
                    Status = order.OrderStatus,
                    Items = order.OrderItems?.Select(oi => new OrderItemsDto
                    {
                        ProductId = oi.productId,
                        ProductName = oi.ProductName,
                        size = oi.size,
                        price = oi.price,
                        quantity = oi.quantity
                    }).ToList() ?? new List<OrderItemsDto>(),
                }).ToList();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error occurred while retrieving orders for user {Id}", ex);
            }
        }
    }
}
