namespace StevanFreeborn.Atproto.IdentityResolver.Exceptions;

/// <summary>
///
/// </summary>
public class DidNotFoundException : Exception
{
  /// <summary>
  ///
  /// </summary>
  public DidNotFoundException()
  {
  }

  /// <summary>
  ///
  /// </summary>
  public DidNotFoundException(string message) : base(message)
  {
  }

  /// <summary>
  ///
  /// </summary>
  public DidNotFoundException(string message, Exception innerException) : base(message, innerException)
  {
  }
}