using System.Collections.Generic;
namespace MockApi.EndpointGenerator.Models.FromJson;
internal sealed class Request
{
    public string Type { get; set; } = "object";
    public Dictionary<string, PropertyDefinition> Properties { get; set; } = [];
}
