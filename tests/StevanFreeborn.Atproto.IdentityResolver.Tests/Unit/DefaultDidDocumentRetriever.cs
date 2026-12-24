using System.Net;

using RichardSzalay.MockHttp;

using StevanFreeborn.Atproto.IdentityResolver.Exceptions;
using StevanFreeborn.Atproto.IdentityResolver.Retrieval;

namespace StevanFreeborn.Atproto.IdentityResolver.Tests.Unit;

public sealed class DefaultDidDocumentRetrieverTests : IDisposable
{
  private readonly MockHttpMessageHandler _mockHttpMessageHandler = new();
  private readonly DefaultDidDocumentRetriever _sut;

  public DefaultDidDocumentRetrieverTests()
  {
    _sut = new(_mockHttpMessageHandler.ToHttpClient());
  }

  public void Dispose()
  {
    _mockHttpMessageHandler.Dispose();
  }

  [Fact]
  public async Task GetByPlcOrThrowAsync_WhenResponseIsUnsuccessful_ItShouldThrowDidDocumentNotFoundException()
  {
    var did = Did.From("did:plc:abc123");

    _mockHttpMessageHandler
      .When(HttpMethod.Get, $"https://plc.directory/{did.Value}")
      .Respond(HttpStatusCode.InternalServerError);

    var act = async () => await _sut.GetByPlcOrThrowAsync(did, TestContext.Current.CancellationToken);

    await act.Should().ThrowAsync<DidDocumentNotFoundException>();
  }

  [Fact]
  public async Task GetByPlcOrThrowAsync_WhenResponseIsSuccessful_ItShouldReturnDidDocument()
  {
    var did = Did.From("did:plc:abc123");

    _mockHttpMessageHandler
      .When(HttpMethod.Get, $"https://plc.directory/{did.Value}")
      .Respond("application/json", """{"id":"did:plc:abc123"}""");

    var result = await _sut.GetByPlcOrThrowAsync(did, TestContext.Current.CancellationToken);

    result.Id.Should().Be(did.Value);
  }

  [Fact]
  public async Task GetByPlcOrThrowAsync_WhenResponseHasCollections_ItShouldPopulateThem()
  {
    var did = Did.From("did:plc:abc123");

    _mockHttpMessageHandler
      .When(HttpMethod.Get, $"https://plc.directory/{did.Value}")
      .Respond(
        "application/json",
        """{"@context":"https://www.w3.org/ns/did/v1","id":"did:plc:abc123","alsoKnownAs":["at://alice.example"],"verificationMethod":[{"id":"did:plc:abc123#key","type":"Multikey","controller":"did:plc:abc123","publicKeyMultibase":"zki1"}],"service":[{"id":"#atproto_pds","type":"AtprotoPersonalDataServer","serviceEndpoint":"https://pds.example"}]}"""
      );

    var result = await _sut.GetByPlcOrThrowAsync(did, TestContext.Current.CancellationToken);

    result.Context.Should().ContainSingle().Which.Should().Be("https://www.w3.org/ns/did/v1");
    result.AlsoKnownAs.Should().ContainSingle().Which.Should().Be("at://alice.example");
    result.VerificatonMethod.Should().ContainSingle().Which.Id.Should().Be("did:plc:abc123#key");
    result.Service.Should().ContainSingle().Which.ServiceEndpoint.Should().Be("https://pds.example");
  }

  [Fact]
  public async Task GetByWebOrThrowAsync_WhenDidHasNoPath_ItShouldRequestWellKnownEndpoint()
  {
    var did = Did.From("did:web:stevan.cc");

    _mockHttpMessageHandler
      .When(HttpMethod.Get, "https://stevan.cc/.well-known/did.json")
      .Respond("application/json", """{"id":"did:web:stevan.cc"}""");

    var result = await _sut.GetByWebOrThrowAsync(did, TestContext.Current.CancellationToken);

    result.Id.Should().Be(did.Value);
  }

  [Fact]
  public async Task GetByWebOrThrowAsync_WhenDidHasPath_ItShouldRequestPathEndpoint()
  {
    var did = Did.From("did:web:stevan.cc:user:alice");

    _mockHttpMessageHandler
      .When(HttpMethod.Get, "https://stevan.cc/user/alice/did.json")
      .Respond("application/json", """{"id":"did:web:stevan.cc:user:alice"}""");

    var result = await _sut.GetByWebOrThrowAsync(did, TestContext.Current.CancellationToken);

    result.Id.Should().Be(did.Value);
  }

  [Fact]
  public async Task GetByPlcAsync_WhenResponseIsUnsuccessful_ItShouldReturnFailedResult()
  {
    var did = Did.From("did:plc:abc123");

    _mockHttpMessageHandler
      .When(HttpMethod.Get, $"https://plc.directory/{did.Value}")
      .Respond(HttpStatusCode.InternalServerError);

    var result = await _sut.GetByPlcAsync(did, TestContext.Current.CancellationToken);

    result.IsSuccess.Should().BeFalse();
    result.Error.Code.Should().Be("DidDocumentNotFound");
  }

  [Fact]
  public async Task GetByWebAsync_WhenResponseIsSuccessful_ItShouldReturnSuccessfulResult()
  {
    var did = Did.From("did:web:stevan.cc");

    _mockHttpMessageHandler
      .When(HttpMethod.Get, "https://stevan.cc/.well-known/did.json")
      .Respond("application/json", """{"id":"did:web:stevan.cc"}""");

    var result = await _sut.GetByWebAsync(did, TestContext.Current.CancellationToken);

    result.IsSuccess.Should().BeTrue();
    result.Value.Id.Should().Be(did.Value);
  }
}