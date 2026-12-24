using Microsoft.Extensions.Logging;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using URLShortner.Core;
//using URLShortner.Core.EntityLayer;

namespace URLShortner.Core.Services
{
    public class LocalMessageQueueService : IMessageQueueService
    {
        private readonly ILogger<LocalMessageQueueService> _logger;
        private readonly IServiceScopeFactory _scopeFactory;

        public LocalMessageQueueService(ILogger<LocalMessageQueueService> logger, IServiceScopeFactory scopeFactory)
        {
            _logger = logger;
            _scopeFactory = scopeFactory;
        }

        public async Task SendMessageAsync<T>(T payload)
        {
            var jsonPayload = JsonSerializer.Serialize(payload);
            var typeName = typeof(T).FullName;

            using (var scope = _scopeFactory.CreateScope())
            {
                var context = scope.ServiceProvider.GetRequiredService<UrlDbContext>();

                var msg = new QueueMessage
                {
                    Payload = jsonPayload,
                    MessageType = typeName,
                    IsProcessed = false,
                    CreatedAt = DateTime.UtcNow
                };

                context.QueueMessages.Add(msg);
                await context.SaveChangesAsync();
            }

            _logger.LogInformation("--- LOCAL SQLITE QUEUE ---");
            _logger.LogInformation("Message persisted to database successfully!");
            _logger.LogInformation("Payload: {Payload}", jsonPayload);
            _logger.LogInformation("----------------------------");
        }

        public async Task SubscribeAsync<T>(Func<T, Task> handler, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Local SQLite Queue Listener started...");

            try
            {
                while (!cancellationToken.IsCancellationRequested)
                {
                    using (var scope = _scopeFactory.CreateScope())
                    {
                        var context = scope.ServiceProvider.GetRequiredService<UrlDbContext>();

                        // Find the oldest unprocessed message of the requested type
                        var msg = context.QueueMessages
                            .Where(m => !m.IsProcessed && m.MessageType == typeof(T).FullName)
                            .OrderBy(m => m.CreatedAt)
                            .FirstOrDefault();

                        if (msg != null)
                        {
                            try
                            {
                                var payload = JsonSerializer.Deserialize<T>(msg.Payload);
                                if (payload != null)
                                {
                                    await handler(payload);
                                }

                                msg.IsProcessed = true;
                                await context.SaveChangesAsync();
                                _logger.LogInformation("Processed and marked message {Id} as complete.", msg.Id);
                            }
                            catch (Exception ex)
                            {
                                _logger.LogError(ex, "Error processing message {Id}", msg.Id);
                            }
                        }
                    }

                    // Poll every 1 second to avoid hammering the SQLite DB
                    await Task.Delay(1000, cancellationToken);
                }
            }
            catch (OperationCanceledException)
            {
                _logger.LogInformation("Local Queue Listener stopping due to cancellation.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred in Local Queue Listener");
                throw;
            }
        }
    }
}
