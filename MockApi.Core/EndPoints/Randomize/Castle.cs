using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
namespace MockApi.Core.EndPoints.Randomize;
public sealed class Castle : IEndPoint
{   
    public static string Name => nameof(Castle);
    public static string Group => "Random";
    public static string Path => $"/{Group}/{Name}";
    private static int _requestCount = 0;
    private static List<Shared.Responses.Castle>? _castles = Data.Castle.GetCastlesFromFile(System.IO.Path.Combine(AppContext.BaseDirectory, "Data", "castles.json"));
    public static void Map(IEndpointRouteBuilder app)
    {
        var group = app.MapEndpointGroup(Group);
        group.MapGet(Name, Handle)
            .WithName(Name)
            .Produces<Shared.Responses.Castle>(StatusCodes.Status200OK);

        var logger = app.ServiceProvider.GetRequiredService<ILogger<Castle>>();
        Loggers.Core.MapApiCall(logger, HttpMethods.Get, Path);
    }
    private static IResult Handle(ILogger<Castle> logger)
    {
        _requestCount++;
        Loggers.Core.LogApiCall(logger, HttpMethods.Get, Path, _requestCount);
        return Results.Json(_castles?[Random.Shared.Next(_castles.Count)]);
    }
}