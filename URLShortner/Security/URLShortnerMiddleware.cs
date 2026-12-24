using Microsoft.Extensions.Options;
using System.Collections.Concurrent;
using System.Diagnostics.Metrics;
using URLShortner.Core;

namespace URLShortner.Security
{
  public class URLShortnerMiddleware
  {
    private readonly RequestDelegate _next; // The "Pass" to the next middleware
    private ConcurrentDictionary<string, int> CountRequest { get; set; }
    // feature of redis called time to live . no need of counter 
    int maxRequestPerMinute { get; set; }

    private readonly System.Timers.Timer _timer;

    public URLShortnerMiddleware(RequestDelegate next,IOptions<URLSettings> options)
    {
      _next = next;
      CountRequest = new ConcurrentDictionary<string, int>();
      maxRequestPerMinute = options.Value.MaxRequestPerMinute;
      _timer = new System.Timers.Timer(60000);
      _timer.AutoReset = true;
      _timer.Elapsed += (sender, e) => CountRequest.Clear();// an event here and subscribing to it saying clear the dictionary when evenyt fires
     // we could also created a seperate method and then subscribe to it the same way .ie _timer.Elapsed += ResetCount
                                                            
      _timer.Start();
    }


    // THIS is the invoking method
    public async Task InvokeAsync(HttpContext context)
    {
      bool isAllowed = CheckRateLimit(context);

      if (isAllowed)
      {
        // If allowed, PASS the request to the Controller
        await _next(context);
      }
      else
      {
        // If NOT allowed, STOP here and return 429
        context.Response.StatusCode = 429;
        await context.Response.WriteAsync("Too many requests. Please try again later.");
      }
    }

    private bool CheckRateLimit(HttpContext context)
    {
      // Get Ip 
      string ipAddress = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
    
      int currentCounts = CountRequest.AddOrUpdate(ipAddress, 1, (key, oldval) => oldval + 1);
      return currentCounts <= maxRequestPerMinute;

    }

    // just a sample here 
    private void ResetCounts(object sender, System.Timers.ElapsedEventArgs e)
    {
      CountRequest.Clear();
    }
  }
}
