using System.Text.Json;

using StevanFreeborn.Atproto.IdentityResolver.Exceptions;
using StevanFreeborn.Atproto.IdentityResolver.Identity;
using StevanFreeborn.Atproto.IdentityResolver.Json;

using StevanFreeborn.Results;

namespace StevanFreeborn.Atproto.IdentityResolver.Retrieval;

/// <summary>
/// Retrieves a DID document for a DID using the PLC directory or the did:web well-known endpoint.
/// </summary>
public class DefaultDidDocumentRetriever(HttpClient httpClient) : IDidDocumentRetriever
{
  /// <inheritdoc />
  public async Task<Result<DidDocument, Error>> GetByPlcAsync(Did did, CancellationToken ct)
  {
    try
    {
      return await GetByPlcOrThrowAsync(did, ct).ConfigureAwait(false);
    }
    catch (OperationCanceledException)
    {
      throw;
    }
    catch (DidDocumentNotFoundException ex)
    {
      return new Error("DidDocumentNotFound", ex.Message);
    }
  }

  /// <inheritdoc />
  public async Task<Result<DidDocument, Error>> GetByWebAsync(Did did, CancellationToken ct)
  {
    try
    {
      return await GetByWebOrThrowAsync(did, ct).ConfigureAwait(false);
    }
    catch (OperationCanceledException)
    {
      throw;
    }
    catch (DidDocumentNotFoundException ex)
    {
      return new Error("DidDocumentNotFound", ex.Message);
    }
  }

  /// <inheritdoc />
  public Task<DidDocument> GetByPlcOrThrowAsync(Did did, CancellationToken ct)
  {
#if NET6_0_OR_GREATER
    ArgumentNullException.ThrowIfNull(did);
#else
    if (did is null)
    {
      throw new ArgumentNullException(nameof(did));
    }
#endif

    var requestUri = new Uri($"https://plc.directory/{did.Value}", UriKind.Absolute);
    return GetOrThrowAsync(requestUri, ct);
  }

  /// <inheritdoc />
  public Task<DidDocument> GetByWebOrThrowAsync(Did did, CancellationToken ct)
  {
#if NET6_0_OR_GREATER
    ArgumentNullException.ThrowIfNull(did);
#else
    if (did is null)
    {
      throw new ArgumentNullException(nameof(did));
    }
#endif

    var requestUri = BuildWebDocumentUri(did);
    return GetOrThrowAsync(requestUri, ct);
  }

  private async Task<DidDocument> GetOrThrowAsync(Uri requestUri, CancellationToken ct)
  {
    try
    {
      using var response = await httpClient.GetAsync(requestUri, ct).ConfigureAwait(false);
      response.EnsureSuccessStatusCode();

#if NET6_0_OR_GREATER
      using var body = await response.Content.ReadAsStreamAsync(ct).ConfigureAwait(false);
#else
      using var body = await response.Content.ReadAsStreamAsync().ConfigureAwait(false);
#endif

      var didDocument = await JsonSerializer
          .DeserializeAsync(body, JsonContext.Default.DidDocument, ct)
          .ConfigureAwait(false);

      return didDocument ?? throw new InvalidOperationException("Deserializing response body resulted in null value.");
    }
    catch (OperationCanceledException)
    {
      throw;
    }
    catch (Exception ex)
    {
      throw new DidDocumentNotFoundException("Unable to retrieve did document. See inner exception", ex);
    }
  }

  private static Uri BuildWebDocumentUri(Did did)
  {
    // did:web:example.com          -> https://example.com/.well-known/did.json
    // did:web:example.com:path:to  -> https://example.com/path/to/did.json
    var segments = did.MethodSpecificId.Split(':');
    var domain = segments[0].Replace("%3A", ":", StringComparison.OrdinalIgnoreCase);
    var path = string.Join('/', segments.Skip(1));

    var url = path.Length == 0
        ? $"https://{domain}/.well-known/did.json"
        : $"https://{domain}/{path}/did.json";

    return new Uri(url, UriKind.Absolute);
  }
}