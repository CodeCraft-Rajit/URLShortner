namespace URLShortner.Core.Utilities
{
  public static class EncodeUsing62
  {
    private const string Alphabet = "0123456789abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ";
    public static string Encode(long n)
    {
      if (n == 0) return Alphabet[0].ToString().PadLeft(7, Alphabet[0]);
      var chars = new Stack<char>();
      while (n > 0) { chars.Push(Alphabet[(int)(n % 62)]); n /= 62; }
      return new string(chars.ToArray()).PadLeft(7, Alphabet[0]);
    }
  }
}
