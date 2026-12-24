using StevanFreeborn.Atproto.IdentityResolver.Exceptions;
using StevanFreeborn.Atproto.IdentityResolver.Identity;
using StevanFreeborn.Atproto.IdentityResolver.Retrieval;

using StevanFreeborn.Options;
using StevanFreeborn.Results;

namespace StevanFreeborn.Atproto.IdentityResolver;

/// <summary>
/// Resolves AT Protocol identifiers to a verified identity.
/// </summary>
/// <remarks>
/// Initializes a new instance of the <see cref="Resolver"/> class.
/// </remarks>
/// <param name="didRetriever">The retriever used to resolve handles to DIDs.</param>
/// <param name="didDocumentRetriever">The retriever used to resolve DIDs to documents.</param>
public class Resolver(IDidRetriever didRetriever, IDidDocumentRetriever didDocumentRetriever) : IResolver
{
  private readonly IDidRetriever _didRetriever = didRetriever;
  private readonly IDidDocumentRetriever _didDocumentRetriever = didDocumentRetriever;

  /// <inheritdoc />
  public async Task<ResolvedIdentity> ResolveOrThrowAsync(AtprotoId id, CancellationToken ct = default)
  {
    var result = await ResolveAsync(id, ct).ConfigureAwait(false);

    if (result.IsSuccess)
    {
      return result.Value;
    }

    throw result.Error.Code switch
    {
      "DidNotFound" => new DidNotFoundException(result.Error.Message),
      "DidDocumentNotFound" => new DidDocumentNotFoundException(result.Error.Message),
      _ => new IdentityResolutionException(result.Error.Code, result.Error.Message),
    };
  }

  /// <inheritdoc />
  public async Task<Result<ResolvedIdentity, Error>> ResolveAsync(AtprotoId id, CancellationToken ct = default)
  {
    return id switch
    {
      Handle handle => await ResolveFromHandleAsync(handle, ct).ConfigureAwait(false),
      Did did => await ResolveFromDidAsync(did, ct).ConfigureAwait(false),
      _ => new Error("UnsupportedIdentifier", $"Identifier type '{id.GetType().Name}' is not supported."),
    };
  }

  private async Task<Result<ResolvedIdentity, Error>> ResolveFromHandleAsync(Handle handle, CancellationToken ct)
  {
    var did = await ResolveDidFromHandleAsync(handle, ct).ConfigureAwait(false);

    if (did.IsFailure)
    {
      return did.Error;
    }

    var document = await ResolveDocumentFromDidAsync(did.Value, ct).ConfigureAwait(false);

    if (document.IsFailure)
    {
      return document.Error;
    }

    return new ResolvedIdentity(did.Value, Option.Some(handle), document.Value);
  }

  private async Task<Result<ResolvedIdentity, Error>> ResolveFromDidAsync(Did did, CancellationToken ct)
  {
    var document = await ResolveDocumentFromDidAsync(did, ct).ConfigureAwait(false);

    if (document.IsFailure)
    {
      return document.Error;
    }

    var handle = await ResolveVerifiedHandleAsync(did, document.Value, ct).ConfigureAwait(false);

    return new ResolvedIdentity(did, handle, document.Value);
  }

  private async Task<Result<Did, Error>> ResolveDidFromHandleAsync(Handle handle, CancellationToken ct)
  {
    var wellKnown = await _didRetriever.GetByWellKnownAsync(handle, ct).ConfigureAwait(false);

    if (wellKnown.IsSuccess)
    {
      return wellKnown.Value;
    }

    return await _didRetriever.GetByDnsAsync(handle, ct).ConfigureAwait(false);
  }

  private Task<Result<DidDocument, Error>> ResolveDocumentFromDidAsync(Did did, CancellationToken ct)
  {
    return did.Method switch
    {
      "plc" => _didDocumentRetriever.GetByPlcAsync(did, ct),
      "web" => _didDocumentRetriever.GetByWebAsync(did, ct),
      _ => Task.FromResult<Result<DidDocument, Error>>(new Error("UnsupportedDidMethod", $"DID method '{did.Method}' is not supported.")),
    };
  }

  private async Task<Option<Handle>> ResolveVerifiedHandleAsync(Did did, DidDocument document, CancellationToken ct)
  {
    foreach (var alsoKnownAs in document.AlsoKnownAs)
    {
      if (TryParseHandle(alsoKnownAs, out var handle) is false)
      {
        continue;
      }

      var resolvedDid = await ResolveDidFromHandleAsync(handle, ct).ConfigureAwait(false);

      if (resolvedDid.IsSuccess && resolvedDid.Value.Value == did.Value)
      {
        return Option.Some(handle);
      }
    }

    return Option.None<Handle>();
  }

  private static bool TryParseHandle(string alsoKnownAs, out Handle handle)
  {
    var value = alsoKnownAs;

    if (value.StartsWith("at://", StringComparison.OrdinalIgnoreCase))
    {
      value = value["at://".Length..];
    }

    if (string.IsNullOrWhiteSpace(value))
    {
      handle = null!;
      return false;
    }

    try
    {
      handle = Handle.From(value);
      return true;
    }
    catch (ArgumentException)
    {
      handle = null!;
      return false;
    }
  }
}