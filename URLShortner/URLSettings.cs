namespace URLShortner
{
  public sealed class URLSettings
  {
    /// <summary>
    /// Gets or sets the base url
    /// </summary>
    public string Baseurl { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the maximum request per minute
    /// </summary>
    public int MaxRequestPerMinute { get; set; }
  }
}
