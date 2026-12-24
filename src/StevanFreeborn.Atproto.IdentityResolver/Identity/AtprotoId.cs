namespace StevanFreeborn.Atproto.IdentityResolver;

/// <summary>
/// Represents an identifier for the atproto network.
/// </summary>
public abstract class AtprotoId
{
  /// <summary>
  /// Gets the string representation of the underlying id.
  /// </summary>
  public string Value { get; protected set; } = string.Empty;

  /// <summary>
  /// Constructs a strongly typed representation of the given id.
  /// </summary>
  /// <param name="atprotoId">The identifier to represent.</param>
  /// <returns>An <see cref="AtprotoId"/> representing the given identifier.</returns>
  /// <exception cref="ArgumentException">Thrown when <paramref name="atprotoId"/> is null or empty.</exception>
  public static AtprotoId From(string atprotoId)
  {
    if (string.IsNullOrEmpty(atprotoId))
    {
      throw new ArgumentException("Cannot be null or empty", nameof(atprotoId));
    }

    if (IsDomain(atprotoId))
    {
      return Handle.From(atprotoId);
    }

    return Did.From(atprotoId);
  }

  private static bool IsDomain(string did)
  {
    var hostType = Uri.CheckHostName(did);
    return hostType == UriHostNameType.Dns && did.Contains('.', StringComparison.OrdinalIgnoreCase);
  }
}

/// <summary>
/// Represents a did on the atproto network.
/// </summary>
public class Did : AtprotoId
{
  private static readonly string[] ValidPrefixes = ["did:web:", "did:plc:"];

  /// <summary>
  /// Gets the method associated with the did.
  /// </summary>
  public string Method { get; private set; }

  /// <summary>
  /// Gets the portion of the did that follows the method prefix.
  /// </summary>
  public string MethodSpecificId { get; private set; }

  private Did(string did)
  {
    if (string.IsNullOrEmpty(did))
    {
      throw new ArgumentException("Cannot be null or empty", nameof(did));
    }

    if (TryParseWithoutPrefix(did, out var prefix, out var didWithoutPrefix) is false)
    {
      throw new ArgumentException($"Must be did with one of these methods: {string.Join(',', ValidPrefixes)}", nameof(did));
    }

    if (string.IsNullOrEmpty(didWithoutPrefix))
    {
      throw new ArgumentException("Must not be null or empty without did method prefix", nameof(did));
    }

    Method = prefix.Contains("web", StringComparison.OrdinalIgnoreCase) ? "web" : "plc";
    MethodSpecificId = didWithoutPrefix;
    Value = did;
  }

  /// <summary>
  /// Constructs a strongly-typed representation of the did.
  /// </summary>
  /// <param name="did">The did to represent.</param>
  /// <returns>A <see cref="Did"/> representing the given did.</returns>
  /// <exception cref="ArgumentException">Thrown when <paramref name="did"/> is not a valid did:web or did:plc identifier.</exception>
  public static new Did From(string did)
  {
    return new(did);
  }

  private static bool TryParseWithoutPrefix(
    string did,
    out string prefix,
    out string didWithoutPrefix
  )
  {
    prefix = string.Empty;
    didWithoutPrefix = string.Empty;

    foreach (var validPrefix in ValidPrefixes)
    {
      if (did.StartsWith(validPrefix, StringComparison.OrdinalIgnoreCase))
      {
        prefix = did[..validPrefix.Length];
        didWithoutPrefix = did[validPrefix.Length..];
        return true;
      }
    }

    return false;
  }
}

/// <summary>
/// Represents a handle for an id on the atproto network.
/// </summary>
public class Handle : AtprotoId
{
  private Handle(string handle)
  {
    if (string.IsNullOrEmpty(handle))
    {
      throw new ArgumentException("Cannot be null or empty", nameof(handle));
    }

    if (handle.StartsWith('@'))
    {
      throw new ArgumentException("Cannot start with @", nameof(handle));
    }

    Value = handle;
  }

  /// <summary>
  /// Constructs a strongly-typed representation of the handle.
  /// </summary>
  /// <param name="handle">The handle for the id you'd like to represent</param>
  /// <returns>An instance of a <see cref="Handle"/></returns>
  /// <exception cref="ArgumentException">
  /// Thrown when <paramref name="handle"></paramref> is null or empty.
  /// Thrown when <paramref name="handle"></paramref> handle starts with '@'.
  /// </exception>
  public static new Handle From(string handle)
  {
    return new(handle);
  }
}