using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Builder;
using MockApi.Core.Data;
namespace MockApi.Core.EndPoints.Randomize;
public sealed class Person : IEndPoint
{
    public static string Name => nameof(Person);
    public static string GroupName => "Random";
    private static readonly string _url = $"/{GroupName}/{Name}";
    private static int _requestCount = 0;
    private static readonly List<Shared.Responses.Person>? _people = PersonGenerator.Generate(10);
    public static void Map(IEndpointRouteBuilder app)
    {
        var group = app.MapEndpointGroup(GroupName);
        group.MapGet(Name, Handle)
            .WithName(Name)
            .Produces<Shared.Responses.Person>(StatusCodes.Status200OK);

        var logger = app.ServiceProvider.GetRequiredService<ILogger<Person>>();
        Loggers.Core.MapApiCall(logger, HttpMethods.Get, _url);
    }
    private static IResult Handle(ILogger<Person> logger)
    {
        _requestCount++;
        Loggers.Core.LogApiCall(logger, HttpMethods.Get, _url, _requestCount);
        return Results.Json(_people?[Random.Shared.Next(_people.Count)]);
    }
}
