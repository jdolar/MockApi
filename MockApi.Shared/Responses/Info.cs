using System;

namespace MockApi.Shared.Responses;
public sealed class Info
{
    public  string? Name { get; set; }
    public  string? Version { get; set; }
    public  string? AssemblyVersion { get; set; }
    public  string? FileVersion { get; set; }
    public  string? Authors { get; set; }
    public DateTime RunningSince { get; } = DateTime.UtcNow;
}