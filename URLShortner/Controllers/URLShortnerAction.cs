using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System.Collections.Concurrent;
using System.ComponentModel.Design;
using System.Diagnostics.Metrics;
using URLShortner.Models;
using URLShortner.Utilities;

namespace URLShortner.Controllers
{
  [ApiController]
  [Route("[controller]")]
  public class URLShortnerAction : Controller
  {
    URLStore urlstore;

    // INJECT the url store class here 
    public URLShortnerAction(URLStore urlstore)
    {
      this.urlstore = urlstore;
    }

    [HttpPost(Name = "GeShortURL")]
    public IActionResult DesignURLShortner([FromBody] URLShortnerRequest request)
    {
      // validate the incoming url 

      // we wont create the new short url just now and store them .
      // storing the new url will take more data than just storing short codes .Plus if the service doimain address 
      // changes then short url from DB is of no use .
      if (!ValidateURL(request))
      {
        return BadRequest("Invalid URL");
      }
      else
      {
        string code = urlstore.GetorCreateCode(request.Url); ;

        if (!string.IsNullOrEmpty(code))
        {
          string shorturl = CreateNewShortURL(code);

          // Logic to shorten URL would go here
          var response = new URLShortnerResponse
          {
            Code = code,
            ShortUrl = shorturl
          };
          return Ok(response);
        }
        else
        {
          return BadRequest("Short code generation failed");
        }
       
      }

    }

    //[HttpGet]
    //public IActionResult GetShortURL()
    //{
    //  CreateNewShortURL();
    //}
    private string CreateNewShortURL(string shortcode)
    {
      string shorturl = string.Empty;
      if (string.IsNullOrEmpty(urlstore.Baseurl))
      {
        shorturl = $"{Request.Scheme}://{Request.Host}/{shortcode}";
      }
      else
      {
        shorturl = $"{urlstore.Baseurl.TrimEnd('/')}/{shortcode}";
      }
      return shorturl;
    }

    private bool ValidateURL(URLShortnerRequest req)
    {
      if (req == null || string.IsNullOrWhiteSpace(req.Url))
      {
        return false;
      }

      if (Uri.TryCreate(req.Url, UriKind.Absolute, out Uri uriResult))
      {
        return uriResult.Scheme == Uri.UriSchemeHttp || uriResult.Scheme == Uri.UriSchemeHttps;
      }

      return false;
    }
  }
}
