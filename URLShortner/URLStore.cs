using Microsoft.Extensions.Options;
using System.Collections.Concurrent;
using URLShortner.Utilities;

namespace URLShortner
{
  public class URLStore
  {
    private ConcurrentDictionary<string, string> StoreURLCode { get; set; }
    private long counter;
    private const ulong Multiplier = 0x9E3779B97F4A7C15UL; // Golden Ratio Multiplier
    private const long MaxSevenCharValue = 3521614606208L;

    public string Baseurl;

    public URLStore(IOptions<URLSettings> options)
    {
      Baseurl = options.Value.Baseurl;
      StoreURLCode = new ConcurrentDictionary<string, string>();
      counter = new Random().Next(1000000, 9999999);// distributed style ID generation
    }

    public string GetorCreateCode(string url)
    {
      try
      {
        string code = string.Empty;
        //if (!StoreURLCode.TryGetValue(url, out code))
        //{
        //  // code not present , so create one and add them in dictionary 
        //  code = EncodeUsing62.Encode(counter);
        //  StoreURLCode.TryAdd(url, code);
        //  return code;
        //}
        //return code;

        // using this way to avoid thread accessing the same block . This maintain atomicity
        // GetorAdd removes the TryAdd method 
        return StoreURLCode.GetOrAdd(url, (key) =>
        {
          long currentCount = Interlocked.Increment(ref counter);

          // got the counter ,now we we will shuffle the digits and padd while encoding 
          // Bit mask - flip the first bit to zero if the number is tooo big foir a signed long .
          return EncodeUsing62.Encode((long)((ulong)currentCount * Multiplier % (ulong)MaxSevenCharValue));
          // HIGH ENTROPY SHUFFLING ,//Modulo
        });

      }
      catch (Exception ex)
      {
        // catch the execption and then log it
        return null;
      }
     

    }

  }
}
