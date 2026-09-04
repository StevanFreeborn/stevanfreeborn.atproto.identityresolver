using System.Net.Http.Headers;
using System.Text.Json;
using System.Text.Json.Serialization;

using StevanFreeborn.Atproto.IdentityResolver.Exceptions;
using StevanFreeborn.Atproto.IdentityResolver.Json;

namespace StevanFreeborn.Atproto.IdentityResolver.Retrieval;

/// <summary>
///
/// </summary>
public class DefaultDidRetriever(HttpClient httpClient) : IDidRetriever
{
  private static readonly MediaTypeWithQualityHeaderValue DnsJsonHeader = new("application/dns-json");

  /// <summary>
  ///
  /// </summary>
  public async Task<Did> GetByDnsOrThrowAsync(Handle handle, CancellationToken ct)
  {
    if (handle is null)
    {
      throw new ArgumentNullException(nameof(handle));
    }

    try
    {
      var requestUri = new Uri($"https://cloudflare-dns.com/dns-query?name=_atproto.{handle.Value}&type=TXT");

      using var request = new HttpRequestMessage(HttpMethod.Get, requestUri);
      request.Headers.Accept.Add(DnsJsonHeader);

      using var response = await httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, ct).ConfigureAwait(false);
      response.EnsureSuccessStatusCode();

      using var body = await response.Content.ReadAsStreamAsync().ConfigureAwait(false);
      var dnsResponse = await JsonSerializer.DeserializeAsync(body, JsonContext.Default.DnsQueryResponse, ct).ConfigureAwait(false);

      var didString = ExtractDidFromDnsResponse(dnsResponse);

      if (string.IsNullOrWhiteSpace(didString))
      {
        throw new InvalidOperationException($"No valid atproto DID TXT record found for handle '{handle.Value}'.");
      }

      return Did.From(didString);
    }
    catch (OperationCanceledException)
    {
      throw;
    }
    catch (Exception ex)
    {
      throw new DidNotFoundException("Unable to get did. See inner exception", ex);
    }
  }

  /// <summary>
  ///
  /// </summary>
  public async Task<Did> GetByWellKnownOrThrowAsync(Handle handle, CancellationToken ct)
  {
    if (handle is null)
    {
      throw new ArgumentNullException(nameof(handle));
    }

    try
    {
      var requestUri = new Uri($"https://{handle.Value}/.well-known/atproto-did");

      using var response = await httpClient.GetAsync(requestUri, HttpCompletionOption.ResponseHeadersRead, ct).ConfigureAwait(false);
      response.EnsureSuccessStatusCode();

      var rawDid = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
      var trimmedDid = rawDid?.Trim();

      if (string.IsNullOrWhiteSpace(trimmedDid))
      {
        throw new InvalidOperationException($"Endpoint '{requestUri}' returned an empty DID response.");
      }

      return Did.From(trimmedDid);
    }
    catch (OperationCanceledException)
    {
      throw;
    }
    catch (Exception ex)
    {
      throw new DidNotFoundException("Unable to retrieve did. See inner exception", ex);
    }
  }

  private static string? ExtractDidFromDnsResponse(DnsQueryResponse? response)
  {
    if (response?.Answer is null)
    {
      return null;
    }

    foreach (var answer in response.Answer)
    {
      if (string.IsNullOrWhiteSpace(answer.Data))
      {
        continue;
      }

      // Cloudflare wraps TXT records in quotes (e.g., "\"did=did:plc:...\"")
      var text = answer.Data.Trim('\"');

      if (text.StartsWith("did=", StringComparison.OrdinalIgnoreCase))
      {
        return text.Substring(4).Trim();
      }
    }

    return null;
  }
}

internal class DnsQueryResponse
{
  [JsonPropertyName("Answer")]
  public List<Answer> Answer { get; set; } = [];
}

internal class Answer
{
  [JsonPropertyName("data")]
  public string Data { get; set; } = string.Empty;
}