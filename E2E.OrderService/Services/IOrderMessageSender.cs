using E2E.Library.Events;
using E2E.Library.Models;

namespace E2E.OrderService.Services
{
    public interface IOrderMessageSender
    {
        Task SendAsync(OrderCreatedMessage message);
    }
}
