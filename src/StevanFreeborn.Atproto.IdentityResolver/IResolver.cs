using StevanFreeborn.Atproto.IdentityResolver.Identity;

using StevanFreeborn.Results;

namespace StevanFreeborn.Atproto.IdentityResolver;

/// <summary>
/// Resolves an AT Protocol identifier to a verified identity.
/// </summary>
public interface IResolver
{
  /// <summary>
  /// Resolves an identifier to a verified identity, returning a failed result on error.
  /// </summary>
  /// <param name="id">The handle or DID to resolve.</param>
  /// <param name="ct">The cancellation token.</param>
  /// <returns>A result containing the resolved identity or an error.</returns>
  Task<Result<ResolvedIdentity, Error>> ResolveAsync(AtprotoId id, CancellationToken ct = default);

  /// <summary>
  /// Resolves an identifier to a verified identity, throwing on error.
  /// </summary>
  /// <param name="id">The handle or DID to resolve.</param>
  /// <param name="ct">The cancellation token.</param>
  /// <returns>The resolved identity.</returns>
  Task<ResolvedIdentity> ResolveOrThrowAsync(AtprotoId id, CancellationToken ct = default);
}