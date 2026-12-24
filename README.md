# StevanFreeborn.Atproto.IdentityResolver

A small library for resolving identities on the AT Protocol network. Give it a handle or a DID and it returns the other side, plus the DID document, after confirming the two belong together.

I reach for two styles of error handling depending on the project. The library offers both. Railway methods return a `Result`, while exception methods end in `OrThrowAsync` and throw.

## Install

```bash
dotnet add package StevanFreeborn.Atproto.IdentityResolver
```

## Use

```csharp
using StevanFreeborn.Atproto.IdentityResolver;
using StevanFreeborn.Atproto.IdentityResolver.Retrieval;

var resolver = new Resolver(
  new DefaultDidRetriever(httpClient),
  new DefaultDidDocumentRetriever(httpClient)
);

var result = await resolver.ResolveAsync(AtprotoId.From("stevanfreeborn.com"));

if (result.IsSuccess)
{
  result.Value.Did;      // the resolved DID
  result.Value.Handle;   // the verified handle, when there's one
  result.Value.Document; // the DID document
}
else
{
  result.Error.Code;     // "DidNotFound" or "DidDocumentNotFound"
}

var identity = await resolver.ResolveOrThrowAsync(AtprotoId.From("did:plc:abc123"));
```

The `Result` type is StevanFreeborn.Results. The handle is an `Option` from StevanFreeborn.Options, because a document doesn't always list a handle you can verify.

## How it works

The `Resolver` sits on top of two retrievers. `IDidRetriever` resolves a handle to a DID using the well-known endpoint, then falls back to a DNS TXT record. `IDidDocumentRetriever` resolves a DID to its document, querying the PLC directory for `did:plc` and the well-known endpoint for `did:web`.

Resolving a handle returns the handle you started with, after looking up the DID and its document. Resolving a DID reads the handles from the document's `alsoKnownAs` and keeps the one that resolves back to the same DID.

## Identifiers

- `did:plc:*` resolves through `https://plc.directory/{did}`.
- `did:web:*` resolves through `https://{domain}/.well-known/did.json`.
- Handles resolve through `/.well-known/atproto-did` with a DNS fallback.

Path-based `did:web` values resolve through `https://{domain}/{path}/did.json`.

## AOT compatibility

The library targets `netstandard2.1` and `net10.0`. It's AOT-compatible on modern targets and deserializes with source-generated contexts.
