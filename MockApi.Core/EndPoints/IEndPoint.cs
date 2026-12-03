using Microsoft.AspNetCore.Routing;
namespace MockApi.Core.EndPoints;
public interface IEndPoint
{
    static abstract string Group { get; }
    static abstract string Name { get; }
    static abstract string Path { get; }
    static abstract void Map(IEndpointRouteBuilder app);
}
