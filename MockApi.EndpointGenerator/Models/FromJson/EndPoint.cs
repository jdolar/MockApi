using System.Collections.Generic;
namespace MockApi.EndpointGenerator.Models.FromJson;
internal sealed class EndPoint : MetaData
{
    public Request? Request { get; set; }
    public List<Response> Responses { get; set; } = [];
}
