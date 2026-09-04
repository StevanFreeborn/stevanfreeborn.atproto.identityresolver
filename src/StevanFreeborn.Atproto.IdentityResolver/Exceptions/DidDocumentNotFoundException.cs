namespace StevanFreeborn.Atproto.IdentityResolver.Exceptions;

/// <summary>
///
/// </summary>
public class DidDocumentNotFoundException : Exception
{
  /// <summary>
  ///
  /// </summary>
  public DidDocumentNotFoundException()
  {
  }

  /// <summary>
  ///
  /// </summary>
  public DidDocumentNotFoundException(string message) : base(message)
  {
  }

  /// <summary>
  ///
  /// </summary>
  public DidDocumentNotFoundException(string message, Exception innerException) : base(message, innerException)
  {
  }
}