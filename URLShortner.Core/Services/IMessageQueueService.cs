using System;
using System.Threading;
using System.Threading.Tasks;

namespace URLShortner.Core.Services
{
    public interface IMessageQueueService
    {
        /// <summary>
        /// Sends a generic payload to the message queue.
        /// </summary>
        Task SendMessageAsync<T>(T payload);

        /// <summary>
        /// Subscribes to messages of type T and invokes the handler for each message.
        /// </summary>
        Task SubscribeAsync<T>(Func<T, Task> handler, CancellationToken cancellationToken);
    }
}
