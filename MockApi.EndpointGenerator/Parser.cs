using Microsoft.CodeAnalysis;
using MockApi.EndpointGenerator.Models.FromJson;
using System;
using System.Text.Json;
namespace MockApi.EndpointGenerator;
internal static class Parser
{
    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNameCaseInsensitive = true
    };

    internal static EndPoint? ParseFile(string content)
    {
        try
        {
            return JsonSerializer.Deserialize<EndPoint>(content, Options);
        }
        catch (JsonException)
        {
            return null;
        }
    }
}
