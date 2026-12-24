using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Hosting;
using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using URLShortner.Core;
using URLShortner.Core.Services;

namespace URLShortner.Worker
{
    public class URLCreateWorker : BackgroundService
    {
        private readonly ILogger<URLCreateWorker> _logger;
        private readonly IMessageQueueService _queueService;
        private readonly IBlobService _blobService;
        private readonly IServiceScopeFactory _scopeFactory;

        public URLCreateWorker(
            ILogger<URLCreateWorker> logger,
            IMessageQueueService queueService,
            IBlobService blobService,
            IServiceScopeFactory scopeFactory)
        {
            _logger = logger;
            _queueService = queueService;
            _blobService = blobService;
            _scopeFactory = scopeFactory;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("URL Shortener Worker started. Listening for bulk upload messages...");

            try
            {
                // Subscribe to BulkUploadMessage payloads
                await _queueService.SubscribeAsync<BulkUploadMessage>(async (message) =>
                {
                    _logger.LogInformation("Received bulk upload request for file: {FileName}", message.FileName);
                    await ProcessBulkFileAsync(message.FileName, stoppingToken);
                }, stoppingToken);
            }
            catch (OperationCanceledException)
            {
                _logger.LogInformation("Worker service is shutting down.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "A fatal error occurred in the Worker service.");
            }
        }

        private async Task ProcessBulkFileAsync(string fileName, CancellationToken ct)
        {
            try
            {
                _logger.LogInformation("Downloading file {FileName} from storage...", fileName);

                // 1. Download file as a stream to keep memory usage low
                using (var stream = await _blobService.DownloadFileAsync(fileName))
                using (var reader = new StreamReader(stream))
                {
                    int count = 0;
                    string? line;

                    // 2. Read line by line (streaming)
                    while ((line = await reader.ReadLineAsync(ct)) != null)
                    {
                        if (string.IsNullOrWhiteSpace(line)) continue;

                        // Use a scope to resolve the Scoped URLStore and DbContext
                        using (var scope = _scopeFactory.CreateScope())
                        {
                            var store = scope.ServiceProvider.GetRequiredService<URLStore>();
                            store.GetorCreateCode(line.Trim());
                            count++;
                        }
                    }
                    _logger.LogInformation("Successfully processed {Count} URLs from file {FileName}.", count, fileName);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing bulk file {FileName}", fileName);
            }
        }
    }
}