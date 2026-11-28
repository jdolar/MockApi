using MockApi.EndpointGenerator.Models;
using MockApi.EndpointGenerator.Models.FromJson;
namespace MockApi.EndpointGenerator;
internal static class Mapper
{
    public static PropertyModel MapProperty(string name, PropertyDefinition property)
    {
        var type = property.Type switch
        {
            "string" => "string",
            "integer" => "int",
            "number" => "double",
            "boolean" => "bool",
            "object" => "object",
            "array" => "object[]",
            _ => "object"
        };

        return new PropertyModel
        {
           
            Name = name,
            Type = type,
            Nullable = property.Nullable,
            Required = property.Required
        };   
    }
}
