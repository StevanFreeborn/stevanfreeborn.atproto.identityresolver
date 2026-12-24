using StevanFreeborn.Atproto.IdentityResolver.Exceptions;
using StevanFreeborn.Atproto.IdentityResolver.Identity;
using StevanFreeborn.Atproto.IdentityResolver.Retrieval;

using StevanFreeborn.Results;

namespace StevanFreeborn.Atproto.IdentityResolver.Tests;

public sealed class ResolverTests
{
  [Fact]
  public async Task ResolveAsync_WhenGivenHandleAndWellKnownSucceeds_ItShouldReturnResolvedIdentity()
  {
    var handle = Handle.From("stevanfreeborn.com");
    var did = Did.From("did:plc:abc123");
    var document = new DidDocument { Id = did.Value };

    var didRetriever = new StubDidRetriever { GetByWellKnown = _ => did };
    var documentRetriever = new StubDidDocumentRetriever { GetByPlc = _ => document };
    var sut = new Resolver(didRetriever, documentRetriever);

    var result = await sut.ResolveAsync(handle, TestContext.Current.CancellationToken);

    result.IsSuccess.Should().BeTrue();
    result.Value.Did.Should().BeEquivalentTo(did);
    result.Value.Handle.IsSome.Should().BeTrue();
    result.Value.Handle.Value.Should().BeEquivalentTo(handle);
    result.Value.Document.Should().BeSameAs(document);
  }

  [Fact]
  public async Task ResolveAsync_WhenWellKnownFailsButDnsSucceeds_ItShouldFallBackToDns()
  {
    var handle = Handle.From("stevanfreeborn.com");
    var did = Did.From("did:plc:abc123");
    var document = new DidDocument { Id = did.Value };

    var didRetriever = new StubDidRetriever
    {
      GetByWellKnown = _ => new Error("DidNotFound", "not found"),
      GetByDns = _ => did,
    };
    var documentRetriever = new StubDidDocumentRetriever { GetByPlc = _ => document };
    var sut = new Resolver(didRetriever, documentRetriever);

    var result = await sut.ResolveAsync(handle, TestContext.Current.CancellationToken);

    result.IsSuccess.Should().BeTrue();
    result.Value.Did.Should().BeEquivalentTo(did);
  }

  [Fact]
  public async Task ResolveAsync_WhenHandleCannotBeResolved_ItShouldReturnFailedResult()
  {
    var handle = Handle.From("stevanfreeborn.com");

    var didRetriever = new StubDidRetriever
    {
      GetByWellKnown = _ => new Error("DidNotFound", "not found"),
      GetByDns = _ => new Error("DidNotFound", "not found"),
    };
    var sut = new Resolver(didRetriever, new StubDidDocumentRetriever());

    var result = await sut.ResolveAsync(handle, TestContext.Current.CancellationToken);

    result.IsSuccess.Should().BeFalse();
    result.Error.Code.Should().Be("DidNotFound");
  }

  [Fact]
  public async Task ResolveAsync_WhenGivenDidAndHandleVerifies_ItShouldReturnVerifiedHandle()
  {
    var handle = Handle.From("stevanfreeborn.com");
    var did = Did.From("did:plc:abc123");
    var document = new DidDocument { Id = did.Value };
    document.AlsoKnownAs.Add($"at://{handle.Value}");

    var didRetriever = new StubDidRetriever { GetByWellKnown = _ => did };
    var documentRetriever = new StubDidDocumentRetriever { GetByPlc = _ => document };
    var sut = new Resolver(didRetriever, documentRetriever);

    var result = await sut.ResolveAsync(did, TestContext.Current.CancellationToken);

    result.IsSuccess.Should().BeTrue();
    result.Value.Handle.IsSome.Should().BeTrue();
    result.Value.Handle.Value.Should().BeEquivalentTo(handle);
  }

  [Fact]
  public async Task ResolveAsync_WhenDidHasNoVerifiableHandle_ItShouldReturnNoneHandle()
  {
    var did = Did.From("did:plc:abc123");
    var document = new DidDocument { Id = did.Value };

    var didRetriever = new StubDidRetriever
    {
      GetByWellKnown = _ => new Error("DidNotFound", "not found"),
      GetByDns = _ => new Error("DidNotFound", "not found"),
    };
    var documentRetriever = new StubDidDocumentRetriever { GetByPlc = _ => document };
    var sut = new Resolver(didRetriever, documentRetriever);

    var result = await sut.ResolveAsync(did, TestContext.Current.CancellationToken);

    result.IsSuccess.Should().BeTrue();
    result.Value.Handle.IsNone.Should().BeTrue();
  }

  [Fact]
  public async Task ResolveOrThrowAsync_WhenHandleCannotBeResolved_ItShouldThrowDidNotFoundException()
  {
    var handle = Handle.From("stevanfreeborn.com");

    var didRetriever = new StubDidRetriever
    {
      GetByWellKnown = _ => new Error("DidNotFound", "not found"),
      GetByDns = _ => new Error("DidNotFound", "not found"),
    };
    var sut = new Resolver(didRetriever, new StubDidDocumentRetriever());

    var act = async () => await sut.ResolveOrThrowAsync(handle, TestContext.Current.CancellationToken);

    await act.Should().ThrowAsync<DidNotFoundException>();
  }

  private sealed class StubDidRetriever : IDidRetriever
  {
    public Func<Handle, Result<Did, Error>> GetByWellKnown { get; init; } = _ => new Error("DidNotFound", "not found");

    public Func<Handle, Result<Did, Error>> GetByDns { get; init; } = _ => new Error("DidNotFound", "not found");

    public Task<Result<Did, Error>> GetByWellKnownAsync(Handle handle, CancellationToken ct) => Task.FromResult(GetByWellKnown(handle));

    public Task<Result<Did, Error>> GetByDnsAsync(Handle handle, CancellationToken ct) => Task.FromResult(GetByDns(handle));

    public Task<Did> GetByWellKnownOrThrowAsync(Handle handle, CancellationToken ct) => throw new NotImplementedException();

    public Task<Did> GetByDnsOrThrowAsync(Handle handle, CancellationToken ct) => throw new NotImplementedException();
  }

  private sealed class StubDidDocumentRetriever : IDidDocumentRetriever
  {
    public Func<Did, Result<DidDocument, Error>> GetByPlc { get; init; } = _ => new Error("DidDocumentNotFound", "not found");

    public Func<Did, Result<DidDocument, Error>> GetByWeb { get; init; } = _ => new Error("DidDocumentNotFound", "not found");

    public Task<Result<DidDocument, Error>> GetByPlcAsync(Did did, CancellationToken ct) => Task.FromResult(GetByPlc(did));

    public Task<Result<DidDocument, Error>> GetByWebAsync(Did did, CancellationToken ct) => Task.FromResult(GetByWeb(did));

    public Task<DidDocument> GetByPlcOrThrowAsync(Did did, CancellationToken ct) => throw new NotImplementedException();

    public Task<DidDocument> GetByWebOrThrowAsync(Did did, CancellationToken ct) => throw new NotImplementedException();
  }
}