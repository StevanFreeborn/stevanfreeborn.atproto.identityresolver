namespace StevanFreeborn.Atproto.IdentityResolver.Retrieval;

/// <summary>
///
/// </summary>
public interface IDidRetriever
{
  /// <summary>
  ///
  /// </summary>
  Task<Did> GetByWellKnownOrThrowAsync(Handle handle, CancellationToken ct);

  /// <summary>
  ///
  /// </summary>
  Task<Did> GetByDnsOrThrowAsync(Handle handle, CancellationToken ct);
}