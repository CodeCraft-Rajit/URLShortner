using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using URLShortner.Core;
using URLShortner.Core.Utilities;
using System;
using System.Linq;

namespace URLShortner.Core
{
    public class URLStore
    {
        private readonly UrlDbContext _context;
        public string Baseurl;

        private const ulong Multiplier = 0x9E3779B97F4A7C15UL;
        private const long MaxSevenCharValue = 3521614606208L;

        public URLStore(IOptions<URLSettings> options, UrlDbContext context)
        {
            Baseurl = options.Value.Baseurl;
            _context = context;
        }

        public string GetorCreateCode(string url)
        {
            try
            {
                var existing = _context.Urls.FirstOrDefault(u => u.LongUrl == url);
                if (existing != null)
                {
                    return existing.ShortCode;
                }

                var entry = new UrlEntry { LongUrl = url };
                _context.Urls.Add(entry);
                _context.SaveChanges();

                long currentCount = entry.Id;
                string code = EncodeUsing62.Encode((long)((ulong)currentCount * Multiplier % (ulong)MaxSevenCharValue));

                entry.ShortCode = code;
                _context.SaveChanges();

                return code;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public string GetLongUrl(string code)
        {
            var entry = _context.Urls.FirstOrDefault(u => u.ShortCode == code);
            return entry?.LongUrl;
        }
    }
}
