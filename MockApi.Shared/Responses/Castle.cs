using System.Collections.Generic;

namespace MockApi.Shared.Responses;
public sealed class Castle
{
    public string Name { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public int Built { get; set; }
    public string ArchitecturalStyle { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public List<string> Features { get; set; } = [];
    public string Description { get; set; } = string.Empty;
    public string HistoricalSignificance { get; set; } = string.Empty;
    public bool IsOpenToVisitors { get; set; }
}
