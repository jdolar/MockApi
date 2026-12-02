using System.Collections.Generic;
using System.Text.Json;
namespace MockApi.EndpointGenerator.Models;
internal sealed class ResponseCondition
{
    public JsonElement? Body { get; set; }
    public Dictionary<string, JsonElement>? Path { get; set; }
    public Dictionary<string, JsonElement>? Query { get; set; }
    public Dictionary<string, JsonElement>? Headers { get; set; }
}

