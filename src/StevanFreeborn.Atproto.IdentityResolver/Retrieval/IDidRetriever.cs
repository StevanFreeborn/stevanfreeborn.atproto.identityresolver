using StevanFreeborn.Results;

namespace StevanFreeborn.Atproto.IdentityResolver.Retrieval;

/// <summary>
/// Retrieves a DID from a handle.
/// </summary>
public interface IDidRetriever
{
  /// <summary>
  /// Resolves a handle to a DID using the handle's well-known endpoint, returning a failed result on error.
  /// </summary>
  /// <param name="handle">The handle to resolve.</param>
  /// <param name="ct">The cancellation token.</param>
  /// <returns>A result containing the resolved DID or an error.</returns>
  Task<Result<Did, Error>> GetByWellKnownAsync(Handle handle, CancellationToken ct);

  /// <summary>
  /// Resolves a handle to a DID using the handle's DNS TXT record, returning a failed result on error.
  /// </summary>
  /// <param name="handle">The handle to resolve.</param>
  /// <param name="ct">The cancellation token.</param>
  /// <returns>A result containing the resolved DID or an error.</returns>
  Task<Result<Did, Error>> GetByDnsAsync(Handle handle, CancellationToken ct);

  /// <summary>
  /// Resolves a handle to a DID using the handle's well-known endpoint, throwing on error.
  /// </summary>
  /// <param name="handle">The handle to resolve.</param>
  /// <param name="ct">The cancellation token.</param>
  /// <returns>The resolved DID.</returns>
  Task<Did> GetByWellKnownOrThrowAsync(Handle handle, CancellationToken ct);

  /// <summary>
  /// Resolves a handle to a DID using the handle's DNS TXT record, throwing on error.
  /// </summary>
  /// <param name="handle">The handle to resolve.</param>
  /// <param name="ct">The cancellation token.</param>
  /// <returns>The resolved DID.</returns>
  Task<Did> GetByDnsOrThrowAsync(Handle handle, CancellationToken ct);
}