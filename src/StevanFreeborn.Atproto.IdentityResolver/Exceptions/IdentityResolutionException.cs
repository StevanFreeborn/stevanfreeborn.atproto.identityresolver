namespace StevanFreeborn.Atproto.IdentityResolver.Exceptions;

/// <summary>
/// Represents an error that occurs while resolving an AT Protocol identity.
/// </summary>
public class IdentityResolutionException : Exception
{
  /// <summary>
  /// Gets the machine-readable error code.
  /// </summary>
  public string Code { get; }

  /// <summary>
  /// Initializes a new instance of the <see cref="IdentityResolutionException"/> class.
  /// </summary>
  public IdentityResolutionException()
  {
    Code = "Unknown";
  }

  /// <summary>
  /// Initializes a new instance of the <see cref="IdentityResolutionException"/> class.
  /// </summary>
  /// <param name="message">The error message.</param>
  public IdentityResolutionException(string message) : base(message)
  {
    Code = "Unknown";
  }

  /// <summary>
  /// Initializes a new instance of the <see cref="IdentityResolutionException"/> class.
  /// </summary>
  /// <param name="message">The error message.</param>
  /// <param name="innerException">The inner exception.</param>
  public IdentityResolutionException(string message, Exception innerException) : base(message, innerException)
  {
    Code = "Unknown";
  }

  /// <summary>
  /// Initializes a new instance of the <see cref="IdentityResolutionException"/> class.
  /// </summary>
  /// <param name="code">The machine-readable error code.</param>
  /// <param name="message">The error message.</param>
  public IdentityResolutionException(string code, string message) : base(message)
  {
    Code = code;
  }

  /// <summary>
  /// Initializes a new instance of the <see cref="IdentityResolutionException"/> class.
  /// </summary>
  /// <param name="code">The machine-readable error code.</param>
  /// <param name="message">The error message.</param>
  /// <param name="innerException">The inner exception.</param>
  public IdentityResolutionException(string code, string message, Exception innerException) : base(message, innerException)
  {
    Code = code;
  }
}