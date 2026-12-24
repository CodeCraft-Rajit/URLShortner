using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using URLShortner.Core;
using URLShortner.Core.Services;

namespace URLShortner.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class BulkURLController : ControllerBase
    {
        private readonly IBlobService _blobService;
        private readonly IMessageQueueService _queueService;
        private readonly ILogger<BulkURLController> _logger;

        public BulkURLController(
            IBlobService blobService,
            IMessageQueueService queueService,
            ILogger<BulkURLController> logger)
        {
            _blobService = blobService;
            _queueService = queueService;
            _logger = logger;
        }

        [HttpPost("upload")]
        public async Task<IActionResult> UploadBulkURLs(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                _logger.LogWarning("UploadBulkURLs called with null or empty file.");
                return BadRequest("No file uploaded.");
            }

            _logger.LogInformation("Starting bulk upload process for file: {FileName}, Size: {Size} bytes", file.FileName, file.Length);

            try
            {
                // 1. Upload file using the Blob Service
                _logger.LogInformation("Uploading {FileName} to storage...", file.FileName);

        // Claim Check Pattern.
        using (var stream = file.OpenReadStream())
                {
                    string fileName = await _blobService.UploadFileAsync(file.FileName, stream);
                    _logger.LogInformation("Successfully uploaded file to storage as: {BlobName}", fileName);

                    // 2. Send message using the Queue Service
                    _logger.LogInformation("Sending processing message to queue for file: {BlobName}...", fileName);

                    var messagePayload = new BulkUploadMessage
                    {
                        FileName = fileName,
                        UploadedAt = DateTime.UtcNow,
                        ContentType = file.ContentType
                    };

                    await _queueService.SendMessageAsync(messagePayload);
                    _logger.LogInformation("Successfully queued message for file: {BlobName}", fileName);

                    return Accepted(new { Message = "File uploaded and queued for processing.", FileName = fileName });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while processing bulk upload for file: {FileName}", file.FileName);
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    }
}
