using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.Reflection;
namespace MockApi.Core.EndPoints.Static;
public sealed class Info : IEndPoint
{ 
    public static string Group => string.Empty;
    public static string Name => nameof(Info);
    public static string Path => $"/{Name}";
    private static readonly Shared.Responses.Info _app = new();  
    private static readonly Assembly _assembly = typeof(Info).Assembly;
    private static int _requestCount = 0;
    public static void Map(IEndpointRouteBuilder app)
    {
        _app.Name = _assembly.GetName().Name ?? "unknown";
        _app.Version = _assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion ?? "unknown";
        _app.AssemblyVersion = _assembly.GetName().Version?.ToString() ?? "unknown";
        _app.FileVersion = _assembly.GetCustomAttribute<AssemblyFileVersionAttribute>()?.Version ?? "unknown";
        _app.Authors = _assembly.GetCustomAttributes<AssemblyMetadataAttribute>().FirstOrDefault(a => a.Key == "Authors")?.Value ?? "unknown";

        var group = app.MapEndpointGroup(Group);
        group.MapGet(Name, Handle)
            .WithName(Name)
            .Produces<Shared.Responses.Info>(StatusCodes.Status200OK);

        var logger = app.ServiceProvider.GetRequiredService<ILogger<Info>>();
        Loggers.Core.MapApiCall(logger, HttpMethods.Get, Path);
    }
    private static IResult Handle(ILogger<Info> logger)
    {
        _requestCount++;
        Loggers.Core.LogApiCall(logger, HttpMethods.Get, Path, _requestCount);   
        
        return Results.Json(_app);
    }
}   