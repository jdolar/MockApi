using System.Collections.Generic;
using System.Reflection.Metadata;
namespace MockApi.EndpointGenerator.Models;
internal sealed class Request
{
    public string Type { get; set; } = "object";
    public Dictionary<string, PropertyDefinition> Properties { get; set; } = new();
}
