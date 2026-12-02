using Azure.Messaging.ServiceBus;
using E2E.Library.Events;
using E2E.Library.Models;
using System.Text.Json;

namespace E2E.OrderService.Services
{
    public class OrderMessageSender : IOrderMessageSender
    {
        private readonly ServiceBusSender _sender;

        public OrderMessageSender(ServiceBusClient client, IConfiguration configuration)
        {
            var queueName = configuration["ServiceBus:QueueName"];
            _sender = client.CreateSender(queueName);
        }

        public async Task SendAsync(OrderCreatedMessage order)
        {
            var json = JsonSerializer.Serialize(order);

            var message = new ServiceBusMessage(json)
            {
                MessageId = order.OrderId.ToString(),
                ContentType = "application/json"
            };

            await _sender.SendMessageAsync(message);
        }
    }
}
