
using Azure.Messaging.ServiceBus;
using E2E.Library.Events;
using E2E.Library.Models;
using E2E.ProductService.Data;

namespace E2E.ProductService.Services
{
    public class OrderMessageConsumer : BackgroundService
    {
        private readonly ServiceBusProcessor _processor;
        private readonly IServiceScopeFactory _scopeFactory;

        public OrderMessageConsumer(
            ServiceBusClient client,
            IConfiguration configuration,
            IServiceScopeFactory scopeFactory)
        {
            _scopeFactory = scopeFactory;

            var queueName = configuration["ServiceBus:QueueName"];

            _processor = client.CreateProcessor(queueName, new ServiceBusProcessorOptions
            {
                AutoCompleteMessages = false,
                MaxConcurrentCalls = 1
            });

            _processor.ProcessMessageAsync += ProcessMessageAsync;
            _processor.ProcessErrorAsync += ProcessErrorAsync;
        }

        protected override async Task ExecuteAsync(
            CancellationToken stoppingToken)
        {
            Console.WriteLine("ProductService Service Bus receiver starting...");

            await _processor.StartProcessingAsync(stoppingToken);

            Console.WriteLine("ProductService is listening for messages.");

            await Task.Delay(Timeout.Infinite, stoppingToken);
        }

        private async Task ProcessMessageAsync(
            ProcessMessageEventArgs args)
        {
            try
            {
                Console.WriteLine("Order message received from Service Bus.");
                Console.WriteLine($"Message ID: {args.Message.MessageId}");

                var order = args.Message.Body
                    .ToObjectFromJson<OrderCreatedMessage>();

                if (order == null)
                    throw new InvalidOperationException("Invalid order message");

                Console.WriteLine("Order message successfully deserialized.");
                Console.WriteLine($"Products in order: {order.ProductIds.Count}");

                using var scope = _scopeFactory.CreateScope();

                var dbContext = scope.ServiceProvider
                    .GetRequiredService<ProductDbContext>();

                foreach (var productId in order.ProductIds)
                {
                    var product = await dbContext.Products
                        .FindAsync(
                            new object[] { productId },
                            args.CancellationToken);

                    if (product == null)
                        throw new InvalidOperationException(
                            $"Product {productId} not found");

                    Console.WriteLine($"Product found: {productId}");

                    // Perform your product-related operation here.
                }

                await dbContext.SaveChangesAsync(args.CancellationToken);

                Console.WriteLine("Order successfully processed.");

                await args.CompleteMessageAsync(args.Message);

                Console.WriteLine("Service Bus message successfully completed.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error processing order message: {ex.Message}");

                await args.AbandonMessageAsync(args.Message);

                throw;
            }
        }

        private Task ProcessErrorAsync(ProcessErrorEventArgs args)
        {
            Console.WriteLine("Service Bus processing error occurred.");
            Console.WriteLine($"Error source: {args.ErrorSource}");
            Console.WriteLine($"Entity path: {args.EntityPath}");
            Console.WriteLine($"Namespace: {args.FullyQualifiedNamespace}");
            Console.WriteLine($"Exception: {args.Exception}");

            return Task.CompletedTask;
        }

        public override async Task StopAsync(
            CancellationToken cancellationToken)
        {
            Console.WriteLine("ProductService Service Bus receiver stopping...");

            await _processor.StopProcessingAsync(cancellationToken);

            Console.WriteLine("ProductService Service Bus receiver stopped.");

            await base.StopAsync(cancellationToken);
        }

        public override void Dispose()
        {
            _processor.DisposeAsync().AsTask().GetAwaiter().GetResult();

            base.Dispose();
        }
    }
}
