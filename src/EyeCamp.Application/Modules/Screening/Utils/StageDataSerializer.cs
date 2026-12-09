using System.Text.Json;
using System.Text.Json.Serialization;

namespace EyeCamp.Application.Modules.Screening.Utils;

internal static class StageDataSerializer
{
    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase) },
    };

    public static string Serialize(RegistrationStageData data) =>
        JsonSerializer.Serialize(data, Options);

    public static RegistrationStageData Deserialize(string? data) =>
        data is null
            ? new()
            : JsonSerializer.Deserialize<RegistrationStageData>(data, Options) ?? new();

    public static string Serialize<T>(T data) => JsonSerializer.Serialize(data, Options);

    public static T? Deserialize<T>(string? data) =>
        data is null ? default : JsonSerializer.Deserialize<T>(data, Options);
}
