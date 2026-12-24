using System.IO;
using System.Threading.Tasks;

namespace URLShortner.Core.Services
{
    public interface IBlobService
    {
        /// <summary>
        /// Uploads a file to blob storage and returns the unique filename.
        /// </summary>
        Task<string> UploadFileAsync(string originalFileName, Stream content);

        /// <summary>
        /// Downloads a file from blob storage as a stream.
        /// </summary>
        Task<Stream> DownloadFileAsync(string fileName);
    }
}
