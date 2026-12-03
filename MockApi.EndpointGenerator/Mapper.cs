using MockApi.EndpointGenerator.Models;
using MockApi.EndpointGenerator.Models.FromJson;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
namespace MockApi.EndpointGenerator;
internal static class Mapper
{
    internal static PropertyModel MapRequestProperty(string name, PropertyDefinition property)
    {
        return new PropertyModel
        {

            Name = name,
            Type = NormalizeType(property.Type),
            Nullable = property.Nullable,
            Required = property.Required
        };
    }
    internal static List<PropertyModel> MapResponseProperties(JsonElement body)
    {
        return body.EnumerateObject()
            .Select(property => MapResponseProperty(property))
            .ToList();
    }
    internal static PropertyModel MapResponseProperty(JsonProperty property)
    {
        var value = property.Value;
        return new PropertyModel
        {
            Name = property.Name,
            Type = NormalizeType(value),
            Nullable = value.ValueKind == JsonValueKind.Null,
            Required = true
        };
    }
    internal static string NormalizeType(JsonElement type)
    {
        return type.ValueKind switch
        {
            JsonValueKind.String => "string",
            JsonValueKind.Number => type.TryGetInt32(out _) ? "int" : "double",
            JsonValueKind.True or JsonValueKind.False => "bool",
            JsonValueKind.Object => "object",
            JsonValueKind.Array => "object[]",
            _ => "object"
        };        
    }
    internal static string NormalizeType(string type)
    {
        return type.ToLowerInvariant() switch
        {
            "string" => "string",
            "integer" => "int",
            "number" => "double",
            "boolean" => "bool",
            "object" => "object",
            "array" => "object[]",
            _ => "object"
        };
    }
}