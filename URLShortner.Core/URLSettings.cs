namespace URLShortner.Core
{
    public sealed class URLSettings
    {
        public string Baseurl { get; set; } = string.Empty;
        public int MaxRequestPerMinute { get; set; }
        public string BlobStorageConnectionString { get; set; } = string.Empty;
        public string BlobContainerName { get; set; } = string.Empty;
        public string ServiceBusConnectionString { get; set; } = string.Empty;
        public string ServiceBusQueueName { get; set; } = string.Empty;
    }
}
