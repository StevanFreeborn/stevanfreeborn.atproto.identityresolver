using StevanFreeborn.Options;

namespace StevanFreeborn.Atproto.IdentityResolver.Identity;

/// <summary>
/// Represents a fully resolved AT Protocol identity.
/// </summary>
/// <remarks>
/// Initializes a new instance of the <see cref="ResolvedIdentity"/> class.
/// </remarks>
/// <param name="did">The resolved DID.</param>
/// <param name="handle">The verified handle, if one could be resolved.</param>
/// <param name="document">The DID document for the resolved DID.</param>
public sealed class ResolvedIdentity(Did did, Option<Handle> handle, DidDocument document)
{


  /// <summary>
  /// Gets the resolved DID.
  /// </summary>
  public Did Did { get; } = did;

  /// <summary>
  /// Gets the verified handle, if one could be resolved.
  /// </summary>
  public Option<Handle> Handle { get; } = handle;

  /// <summary>
  /// Gets the DID document for the resolved DID.
  /// </summary>
  public DidDocument Document { get; } = document;
}