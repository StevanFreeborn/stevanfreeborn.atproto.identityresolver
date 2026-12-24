using System.Net;

using RichardSzalay.MockHttp;

using StevanFreeborn.Atproto.IdentityResolver.Retrieval;

namespace StevanFreeborn.Atproto.IdentityResolver.Tests.Unit;

public sealed class DefaultDidRetrieverRailwayTests : IDisposable
{
  private readonly MockHttpMessageHandler _mockHttpMessageHandler = new();
  private readonly DefaultDidRetriever _sut;

  public DefaultDidRetrieverRailwayTests()
  {
    _sut = new(_mockHttpMessageHandler.ToHttpClient());
  }

  public void Dispose()
  {
    _mockHttpMessageHandler.Dispose();
  }

  [Fact]
  public async Task GetByWellKnownAsync_WhenResponseContainsDid_ItShouldReturnSuccessfulResult()
  {
    var handle = "stevan.cc";
    var did = $"did:web:{handle}";

    _mockHttpMessageHandler
      .When(HttpMethod.Get, $"https://{handle}/.well-known/atproto-did")
      .Respond("text/plain", did);

    var result = await _sut.GetByWellKnownAsync(Handle.From(handle), TestContext.Current.CancellationToken);

    result.IsSuccess.Should().BeTrue();
    result.Value.Should().BeEquivalentTo(Did.From(did));
  }

  [Fact]
  public async Task GetByWellKnownAsync_WhenResponseIsUnsuccessful_ItShouldReturnFailedResult()
  {
    var handle = "stevan.cc";

    _mockHttpMessageHandler
      .When(HttpMethod.Get, $"https://{handle}/.well-known/atproto-did")
      .Respond(HttpStatusCode.InternalServerError);

    var result = await _sut.GetByWellKnownAsync(Handle.From(handle), TestContext.Current.CancellationToken);

    result.IsSuccess.Should().BeFalse();
    result.Error.Code.Should().Be("DidNotFound");
  }

  [Fact]
  public async Task GetByDnsAsync_WhenTxtRecordContainsDid_ItShouldReturnSuccessfulResult()
  {
    var handle = "stevan.cc";

    _mockHttpMessageHandler
      .When(HttpMethod.Get, $"https://cloudflare-dns.com/dns-query?name=_atproto.{handle}&type=TXT")
      .Respond("application/json", """{"Answer":[{"data":"did=did:web:stevan.cc"}]}""");

    var result = await _sut.GetByDnsAsync(Handle.From(handle), TestContext.Current.CancellationToken);

    result.IsSuccess.Should().BeTrue();
    result.Value.Should().BeEquivalentTo(Did.From($"did:web:{handle}"));
  }
}