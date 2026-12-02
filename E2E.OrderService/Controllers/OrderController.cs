using E2E.Library.Events;
using E2E.Library.Models;
using E2E.OrderService.Data;
using E2E.OrderService.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace E2E.OrderService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController(OrderDbContext DbContext, IOrderMessageSender messageSender) : Controller
    {
        [HttpGet]
        public async Task<List<OrderModel>> GetOrders()
        {
            return await DbContext.Orders.ToListAsync();
        }

        [HttpPost]
        public async Task<OrderModel> CreateOrder(OrderModel order)
        {
            order.OrderDate = DateTime.UtcNow;

            DbContext.Orders.Add(order);
            await DbContext.SaveChangesAsync();

            var message = new OrderCreatedMessage
            {
                OrderId = order.Id,
                ProductIds = order.Products.Select(p => p.Id).ToList()
            };

            await messageSender.SendAsync(message);

            return order;
        }
    }
}
