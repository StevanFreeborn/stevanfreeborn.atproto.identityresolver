using System.Collections.ObjectModel;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace StevanFreeborn.Atproto.IdentityResolver.Json;

internal sealed class StringToCollectionConverter : JsonConverter<Collection<string>>
{
  public override Collection<string>? Read(
    ref Utf8JsonReader reader,
    Type typeToConvert,
    JsonSerializerOptions options
  )
  {
    return reader.TokenType switch
    {
      JsonTokenType.Null => [],
      JsonTokenType.String => [reader.GetString()!],
      JsonTokenType.StartArray => JsonSerializer.Deserialize<Collection<string>>(ref reader, options),
      _ => throw new JsonException($"Unexpected token type '{reader.TokenType}' when deserializing {nameof(Collection<>)}.")
    };
  }

  public override void Write(
    Utf8JsonWriter writer,
    Collection<string> value,
    JsonSerializerOptions options
  )
  {
    JsonSerializer.Serialize(writer, value, options);
  }
}