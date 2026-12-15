using System.Text.Json;
using System.Text.Json.Serialization;
using Soenneker.Validators.Yahoo.Exists.Responses;

namespace Soenneker.Validators.Yahoo.Exists;

[JsonSourceGenerationOptions(JsonSerializerDefaults.Web, GenerationMode = JsonSourceGenerationMode.Metadata,
    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull, ReadCommentHandling = JsonCommentHandling.Skip, UseStringEnumConverter = true)]
[JsonSerializable(typeof(YahooEmailExistsResponse))]
internal partial class YahooJsonContext : JsonSerializerContext
{
}
