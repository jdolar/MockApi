using System.Collections.Generic;
namespace MockApi.EndpointGenerator.Models;
internal sealed class Response
{
    public int StatusCode { get; set; }
    public string? Description { get; set; }
    public Dictionary<string, object?>? When { get; set; }
    public Dictionary<string, object?> Body { get; set; } = new();
}
