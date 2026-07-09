using System.Text.Json;
using System.Text.Json.Serialization;

namespace GoalTracker.Tests.Api;

/// <summary>
/// Mirrors the API's MVC JSON options (<see cref="JsonStringEnumConverter"/>
/// registered globally in Program.cs) so test-side deserialization via
/// <c>HttpContent.ReadFromJsonAsync</c> understands the same string enum contract.
/// </summary>
internal static class TestJsonOptions
{
    public static readonly JsonSerializerOptions Default = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() },
    };
}
