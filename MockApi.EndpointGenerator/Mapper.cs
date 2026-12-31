using MockApi.EndpointGenerator.Models;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
namespace MockApi.EndpointGenerator;

internal static class Mapper
{
    internal static PropertyModel MapRequestProperty(string name, PropertyModel property)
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
            Value = value.ToString(),
            Nullable = value.ValueKind == JsonValueKind.Null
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
    internal static List<Models.Response> MapResponses(Models.FromJson.EndPoint endPoint)
    {
        List<Models.Response> responseBodies = new();
        var responses = endPoint.Responses;
        foreach (var response in responses)
        {
            if (response.Body is not JsonElement body)
                continue;

            Models.Response model = new()
            {
                StatusCode = new PropertyModel() { Name = nameof(Models.Response.StatusCode), Value = response.StatusCode.ToString(), Type = "int" },
                Description = new PropertyModel() { Name = nameof(Models.Response.Description), Value = response.Description ??= string.Empty, Type = "string" },
                Name = new PropertyModel() { Name = nameof(Models.Response.Name), Value = $"{endPoint.Name}_{Constants.Generation.Response.BodyClass}_{response.StatusCode}", Type = "string" },
                Body = Mapper.MapResponseProperties(body)
            };

            responseBodies.Add(model);
        }

        return responseBodies;
    }
    internal static List<PropertyModel> MapRequestProperties(Dictionary<string, PropertyModel> properties)
    {
        List<PropertyModel> responseProperties = new();
        foreach (var property in properties ?? Enumerable.Empty<KeyValuePair<string, PropertyModel>>())
        {
            PropertyModel propertyModel = Mapper.MapRequestProperty(property.Key, property.Value);
            responseProperties.Add(propertyModel);
        }
        return responseProperties;
    }
    internal static Models.Response ResolveResponse(IEnumerable<Models.Response> responses, int statusCode) => responses.FirstOrDefault(r => r.StatusCode.Value == statusCode.ToString());
    internal static GeneratedSource MapGeneratedSource(Models.FromJson.EndPoint endPoint, string fileName, string source)
    {
        return new GeneratedSource()
        {
            Meta = new()
            {
                Name = endPoint.Name,
                Method = endPoint.Method,
                Path = endPoint.Path,
                Group = endPoint.Group,
                Description = endPoint.Description ??= string.Empty,
                SourceFile = fileName ??= string.Empty
            },

            HintName = endPoint.Name,
            Source = source
        };
    }
    internal static GeneratedSource MapGeneratedSource(string name, string source)
    {
        return new GeneratedSource()
        {
            HintName = name,
            Source = source
        };
    }
    internal static void MapDefaultResponse(int statusCode, string className, bool isFailed, List<Models.Response> @responseBodies)
    {
        Models.Response? responseExists = responseBodies.FirstOrDefault(r => int.TryParse(r.StatusCode.Value, out var outStatusCode) && statusCode == outStatusCode);

        if (responseExists is null)
        {
            string result = isFailed ? "Failed" : "Successful";
            var body = new List<PropertyModel>()
            {
                new PropertyModel { Name = "message", Value = $"Default response for {result} {className}.", Type = "string" }
            };

            Models.Response response = new()
            {
                Name = new PropertyModel() { Name = nameof(Models.Response.Name), Value = $"{className}_{Constants.Generation.Response.BodyClass}_{statusCode}", Type = "string" },
                StatusCode = new PropertyModel() { Name = nameof(Models.Response.StatusCode), Value = statusCode.ToString(), Type = "int" },
                Description = new PropertyModel() { Name = nameof(Models.Response.Description), Value = $"{className}: {result} {Constants.Generation.Response.BodyClass}.", Type = "string" },
                Body = body
            };

            responseBodies.Add(response);
        }
    }
}