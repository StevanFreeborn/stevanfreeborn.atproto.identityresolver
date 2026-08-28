namespace StevanFreeborn.Atproto.IdentityResolver;

/// <summary>
///
/// </summary>
public interface IResolver
{
  /// <summary>
  ///
  /// </summary>
  Task<DidDocument> ResolveOrThrowAsync(AtprotoId atprotoId, CancellationToken ct);
}