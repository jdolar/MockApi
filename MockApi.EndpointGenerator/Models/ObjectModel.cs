using System.Collections.Generic;
namespace MockApi.EndpointGenerator.Models;
internal sealed class ObjectModel
{
    public string Name { get; set; } = string.Empty;
    public string Namespace { get; set; } = string.Empty;
    public List<PropertyModel> Properties { get; set; } = [];
}
