using System.Collections.Generic;
namespace MockApi.EndpointGenerator.Models;
public class Response
{
    public PropertyModel StatusCode { get; set; } = new PropertyModel();
    public PropertyModel Name { get; set; } = new PropertyModel();
    public PropertyModel? Description { get; set; } = new PropertyModel();
    public List<PropertyModel> Body { get; set; } = [];
}
