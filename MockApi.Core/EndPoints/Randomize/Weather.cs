using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
namespace MockApi.Core.EndPoints.Randomize;
public sealed class Weather : IEndPoint
{
    public static string Name => nameof(Weather);
    public static string GroupName => "Random";
    private static readonly string _url = $"/{GroupName}/{Name}";
    private static int _requestCount = 0;
    private static readonly List<Shared.Responses.Weather>? _weather = Data.Weather.GetWeatherFromFile(Path.Combine(AppContext.BaseDirectory, "Data", "weather.json"));
    public static void Map(IEndpointRouteBuilder app)
    {
        var group = app.MapEndpointGroup(GroupName);
        group.MapGet(Name, Handle)
            .WithName(Name)
            .Produces<Shared.Responses.Weather>(StatusCodes.Status200OK);

        var logger = app.ServiceProvider.GetRequiredService<ILogger<Weather>>();
        Loggers.Core.MapApiCall(logger, HttpMethods.Get, _url);
    }
    private static IResult Handle(ILogger<Weather> logger)
    {
        _requestCount++;
        Loggers.Core.LogApiCall(logger, HttpMethods.Get, _url, _requestCount);
        return Results.Json(_weather?[Random.Shared.Next(_weather.Count)]);
    }
}