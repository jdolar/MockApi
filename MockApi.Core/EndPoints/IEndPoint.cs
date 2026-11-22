using Microsoft.AspNetCore.Routing;
namespace MockApi.Core.EndPoints;
public interface IEndPoint
{
    static abstract string GroupName { get; }
    static abstract string Name { get; }
    static abstract void Map(IEndpointRouteBuilder app);
}
