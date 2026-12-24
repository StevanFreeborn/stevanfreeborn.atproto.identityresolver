using StevanFreeborn.Atproto.IdentityResolver.Identity;

using StevanFreeborn.Results;

namespace StevanFreeborn.Atproto.IdentityResolver.Retrieval;

/// <summary>
/// Retrieves a DID document for a DID.
/// </summary>
public interface IDidDocumentRetriever
{
  /// <summary>
  /// Resolves a did:plc DID to its document, returning a failed result on error.
  /// </summary>
  /// <param name="did">The DID to resolve.</param>
  /// <param name="ct">The cancellation token.</param>
  /// <returns>A result containing the DID document or an error.</returns>
  Task<Result<DidDocument, Error>> GetByPlcAsync(Did did, CancellationToken ct);

  /// <summary>
  /// Resolves a did:web DID to its document, returning a failed result on error.
  /// </summary>
  /// <param name="did">The DID to resolve.</param>
  /// <param name="ct">The cancellation token.</param>
  /// <returns>A result containing the DID document or an error.</returns>
  Task<Result<DidDocument, Error>> GetByWebAsync(Did did, CancellationToken ct);

  /// <summary>
  /// Resolves a did:plc DID to its document, throwing on error.
  /// </summary>
  /// <param name="did">The DID to resolve.</param>
  /// <param name="ct">The cancellation token.</param>
  /// <returns>The DID document.</returns>
  Task<DidDocument> GetByPlcOrThrowAsync(Did did, CancellationToken ct);

  /// <summary>
  /// Resolves a did:web DID to its document, throwing on error.
  /// </summary>
  /// <param name="did">The DID to resolve.</param>
  /// <param name="ct">The cancellation token.</param>
  /// <returns>The DID document.</returns>
  Task<DidDocument> GetByWebOrThrowAsync(Did did, CancellationToken ct);
}