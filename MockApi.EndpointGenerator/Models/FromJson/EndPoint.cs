using System.Collections.Generic;
namespace MockApi.EndpointGenerator.Models.FromJson;
internal sealed class EndPoint
{
    public string Name { get; set; } = string.Empty;
    public string Method { get; set; } = string.Empty;
    public string Path { get; set; } = string.Empty;
    public string Group { get; set; } = string.Empty;
    public string? Description { get; set; } = null;
    public Request? Request { get; set; }
    public List<Response> Responses { get; set; } = [];
}
