using System.Collections.ObjectModel;
using System.Text.Json.Serialization;

using StevanFreeborn.Atproto.IdentityResolver.Json;

namespace StevanFreeborn.Atproto.IdentityResolver.Identity;

/// <summary>
///
/// </summary>
public sealed class DidDocument
{
  /// <summary>
  ///
  /// </summary>
  [JsonPropertyName("@context")]
  [JsonConverter(typeof(StringToCollectionConverter))]
  public Collection<string> Context { get; private set; } = [];

  /// <summary>
  ///
  /// </summary>
  [JsonPropertyName("id")]
  public string Id { get; set; } = string.Empty;

  /// <summary>
  ///
  /// </summary>
  [JsonPropertyName("alsoKnownAs")]
  public Collection<string> AlsoKnownAs { get; private set; } = [];

  /// <summary>
  ///
  /// </summary>
  [JsonPropertyName("verificationMethod")]
  public Collection<VerificationMethod> VerificatonMethod { get; private set; } = [];

  /// <summary>
  ///
  /// </summary>
  [JsonPropertyName("service")]
  public Collection<Service> Service { get; private set; } = [];
}

/// <summary>
///
/// </summary>
public class VerificationMethod
{
  /// <summary>
  ///
  /// </summary>
  [JsonPropertyName("id")]
  public string Id { get; set; } = string.Empty;

  /// <summary>
  ///
  /// </summary>
  [JsonPropertyName("type")]
  public string Type { get; set; } = string.Empty;

  /// <summary>
  ///
  /// </summary>
  [JsonPropertyName("controller")]
  public string Controller { get; set; } = string.Empty;

  /// <summary>
  ///
  /// </summary>
  [JsonPropertyName("publicKeyMultiBase")]
  public string PublicKeyMultiBase { get; set; } = string.Empty;
}

/// <summary>
///
/// </summary>
public class Service
{
  /// <summary>
  ///
  /// </summary>
  [JsonPropertyName("id")]
  public string Id { get; set; } = string.Empty;

  /// <summary>
  ///
  /// </summary>
  [JsonPropertyName("type")]
  public string Type { get; set; } = string.Empty;

  /// <summary>
  ///
  /// </summary>
  [JsonPropertyName("serviceEndpoint")]
  public string ServiceEndpoint { get; set; } = string.Empty;
}