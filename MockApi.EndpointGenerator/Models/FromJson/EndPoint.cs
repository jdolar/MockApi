using System.Collections.Generic;
namespace MockApi.EndpointGenerator.Models.FromJson;
internal sealed class EndPoint : Meta
{
    public string? Description { get; set; } = null;
    public Request? Request { get; set; }
    public List<Response> Responses { get; set; } = [];
}
