using Azure.Messaging.ServiceBus;
using Microsoft.Extensions.Options;
using System;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using URLShortner.Core;

namespace URLShortner.Core.Services
{
    public class AzureServiceBusService : IMessageQueueService
    {
        private readonly ServiceBusClient _serviceBusClient;
        private readonly URLSettings _settings;

        public AzureServiceBusService(ServiceBusClient serviceBusClient, IOptions<URLSettings> settings)
        {
            _serviceBusClient = serviceBusClient;
            _settings = settings.Value;
        }

        public async Task SendMessageAsync<T>(T payload)
        {
            var sender = _serviceBusClient.CreateSender(_settings.ServiceBusQueueName);
            string messageBody = JsonSerializer.Serialize(payload);
            var message = new ServiceBusMessage(messageBody);

            await sender.SendMessageAsync(message);
        }

        public async Task SubscribeAsync<T>(Func<T, Task> handler, CancellationToken cancellationToken)
        {
            ServiceBusProcessor processor = _serviceBusClient.CreateProcessor(_settings.ServiceBusQueueName, new ServiceBusProcessorOptions());

            processor.ProcessMessageAsync += async args =>
            {
                string body = args.Message.Body.ToString();
                T payload = JsonSerializer.Deserialize<T>(body);

                if (payload != null)
                {
                    await handler(payload);
                }

                await args.CompleteMessageAsync(args.Message);
            };

            processor.ProcessErrorAsync += args =>
            {
                Console.WriteLine($"Message handler encountered an exception: {args.Exception}");
                return Task.CompletedTask;
            };

            await processor.StartProcessingAsync(cancellationToken);

            // Keep the task alive until cancellation is requested
            await Task.Delay(-1, cancellationToken);
        }
    }
}
