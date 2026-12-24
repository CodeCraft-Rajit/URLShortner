using System;

namespace URLShortner.Core
{
    public class BulkUploadMessage
    {
        public string FileName { get; set; } = string.Empty;
        public DateTime UploadedAt { get; set; }
        public string ContentType { get; set; } = string.Empty;
    }
}