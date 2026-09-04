using System.Text.Json;

using StevanFreeborn.Atproto.IdentityResolver.Exceptions;
using StevanFreeborn.Atproto.IdentityResolver.Identity;
using StevanFreeborn.Atproto.IdentityResolver.Json;

namespace StevanFreeborn.Atproto.IdentityResolver.Retrieval;

/// <summary>
///
/// </summary>
public class DefaultDidDocumentRetriever(HttpClient httpClient) : IDidDocumentRetriever
{
  /// <summary>
  ///
  /// </summary>
  public Task<DidDocument> GetByPlcOrThrowAsync(Did did, CancellationToken ct)
  {
    if (did is null)
    {
      throw new ArgumentNullException(nameof(did));
    }

    var requestUri = new Uri($"https://plc.directory/{did.Value}", UriKind.Absolute);
    return GetOrThrowAsync(requestUri, ct);
  }

  /// <summary>
  ///
  /// </summary>
  public Task<DidDocument> GetByWellKnownOrThrowAsync(Handle handle, CancellationToken ct)
  {
    if (handle is null)
    {
      throw new ArgumentNullException(nameof(handle));
    }

    var requestUri = new Uri($"https://{handle.Value}/.well-known/did.json", UriKind.Absolute);
    return GetOrThrowAsync(requestUri, ct);
  }

  private async Task<DidDocument> GetOrThrowAsync(Uri requestUri, CancellationToken ct)
  {
    try
    {
      using var response = await httpClient.GetAsync(requestUri, ct).ConfigureAwait(false);
      response.EnsureSuccessStatusCode();

      using var body = await response.Content.ReadAsStreamAsync().ConfigureAwait(false);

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
}