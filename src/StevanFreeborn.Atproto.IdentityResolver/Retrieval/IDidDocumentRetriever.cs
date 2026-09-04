using StevanFreeborn.Atproto.IdentityResolver.Identity;

namespace StevanFreeborn.Atproto.IdentityResolver.Retrieval;

/// <summary>
///
/// </summary>
public interface IDidDocumentRetriever
{
  /// <summary>
  ///
  /// </summary>
  Task<DidDocument> GetByWellKnownOrThrowAsync(Handle handle, CancellationToken ct);

  /// <summary>
  ///
  /// </summary>
  Task<DidDocument> GetByPlcOrThrowAsync(Did did, CancellationToken ct);
}