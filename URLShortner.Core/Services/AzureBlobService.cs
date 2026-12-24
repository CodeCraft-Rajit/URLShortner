using Azure.Storage.Blobs;
using Microsoft.Extensions.Options;
using System;
using System.IO;
using System.Threading.Tasks;
using URLShortner.Core;

namespace URLShortner.Core.Services
{
    public class AzureBlobService : IBlobService
    {
        private readonly BlobServiceClient _blobServiceClient;
        private readonly URLSettings _settings;

        public AzureBlobService(BlobServiceClient blobServiceClient, IOptions<URLSettings> settings)
        {
            _blobServiceClient = blobServiceClient;
            _settings = settings.Value;
        }

        public async Task<string> UploadFileAsync(string originalFileName, Stream content)
        {
            var containerClient = _blobServiceClient.GetBlobContainerClient(_settings.BlobContainerName);
            await containerClient.CreateIfNotExistsAsync();

            string fileName = $"{Guid.NewGuid()}_{originalFileName}";
            var blobClient = containerClient.GetBlobClient(fileName);

            await blobClient.UploadAsync(content, true);

            return fileName;
        }

        public async Task<Stream> DownloadFileAsync(string fileName)
        {
            var containerClient = _blobServiceClient.GetBlobContainerClient(_settings.BlobContainerName);
            var blobClient = containerClient.GetBlobClient(fileName);

            var response = await blobClient.DownloadStreamingAsync();
            return response.Value.Content;
        }
    }
}
