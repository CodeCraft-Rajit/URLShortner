using System;

namespace URLShortner.Core
{
    public class QueueMessage
    {
        public int Id { get; set; }
        public string Payload { get; set; } = string.Empty;
        public string MessageType { get; set; } = string.Empty;
        public bool IsProcessed { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}