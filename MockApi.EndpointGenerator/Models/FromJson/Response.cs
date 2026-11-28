using System.Text.Json;
namespace MockApi.EndpointGenerator.Models.FromJson;
internal sealed class Response
{
    public int StatusCode { get; set; } 
    public string? Description { get; set; } = string.Empty;
    public JsonElement? When { get; set; }
    public JsonElement? Body { get; set; }
}
