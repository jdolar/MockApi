namespace MockApi.EndpointGenerator.Models;
public sealed class PropertyModel
{
    public string Name { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool Nullable { get; set; }
    public bool Required { get; set; }
}
