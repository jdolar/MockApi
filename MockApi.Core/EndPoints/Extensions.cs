using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
namespace MockApi.Core.EndPoints;
public static class Extensions
{
    public static RouteGroupBuilder MapEndpointGroup(this IEndpointRouteBuilder app, string groupName)
    {
        var group = string.IsNullOrWhiteSpace(groupName)
            ? app.MapGroup("/")
            : app.MapGroup($"/{groupName}").WithTags(groupName);

        return group;
    }
}
