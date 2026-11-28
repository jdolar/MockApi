using System.Collections.Generic;
namespace MockApi.EndpointGenerator.Models.FromJson;
internal sealed class PropertyDefinition
{
    public string Type { get; set; } = string.Empty;
    public bool Required { get; set; }
    public bool Nullable { get; set; }
    public string? Description { get; set; }
    public Dictionary<string, PropertyDefinition> Properties { get; set; } = [];
    public PropertyDefinition? Items { get; set; } 
}
