using System.Collections.Generic;
namespace MockApi.EndpointGenerator.Models;
internal sealed class Response
{
    internal int StatusCode { get; set; }
    internal string? Description { get; set; } = string.Empty;
    internal List<PropertyModel> Body { get; set; } = [];
}
