using System.Collections.ObjectModel;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace StevanFreeborn.Atproto.IdentityResolver.Json;

/// <summary>
/// Converts a JSON value that is either a single string or an array of strings into a <see cref="Collection{T}"/> of strings.
/// </summary>
internal sealed class StringToCollectionConverter : JsonConverter<Collection<string>>
{
  /// <inheritdoc />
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
      JsonTokenType.StartArray => ReadArray(ref reader),
      _ => throw new JsonException($"Unexpected token type '{reader.TokenType}' when deserializing {nameof(Collection<>)}.")
    };
  }

  /// <inheritdoc />
  public override void Write(
    Utf8JsonWriter writer,
    Collection<string> value,
    JsonSerializerOptions options
  )
  {
    writer.WriteStartArray();

    foreach (var item in value)
    {
      writer.WriteStringValue(item);
    }

    writer.WriteEndArray();
  }

  private static Collection<string> ReadArray(ref Utf8JsonReader reader)
  {
    var collection = new Collection<string>();

    while (reader.Read())
    {
      if (reader.TokenType == JsonTokenType.EndArray)
      {
        return collection;
      }

      if (reader.TokenType == JsonTokenType.String)
      {
        collection.Add(reader.GetString()!);
      }
    }

    return collection;
  }
}