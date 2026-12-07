using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using MockApi.EndpointGenerator.Models;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using static Microsoft.CodeAnalysis.CSharp.SyntaxFactory;
namespace MockApi.EndpointGenerator.Generators;

internal static class EndPoint
{
    internal static GeneratedSource Generate(Models.FromJson.EndPoint endPoint)
    {
        // Generate DTO
        ObjectModel requestModel = new($"{endPoint.Name}_{Constants.Generation.Files.RequestPostfix}", Constants.Generation.NameSpace);
        var requestProperties = endPoint.Request?.Properties;
        foreach (var property in requestProperties ?? Enumerable.Empty<KeyValuePair<string, PropertyModel>>())
        {
            //property.Value.
            var propertyModel = Mapper.MapRequestProperty(property.Key, property.Value);
            requestModel.Properties.Add(propertyModel);
        }
        var requestSource = Helper.CreateRequest(requestModel);

        // Generate Responses
        List<ClassDeclarationSyntax> responseSources = new();
        var responses = endPoint.Responses;      
        foreach (var response in responses)
        {
            if (response.Body is not JsonElement body)
                continue;

            Models.Response res = new()
            {
                StatusCode = response.StatusCode,
                Description = response.Description,
                Body = Mapper.MapResponseProperties(body)
            };
            ObjectModel responseObject = new($"{endPoint.Name}_{Constants.Generation.Files.ResponsePostfix}_{res.StatusCode}", Constants.Generation.NameSpace, res.Body);
            var responseSource = Helper.CreateResponse(responseObject);
            responseSources.Add(responseSource);
        }

        var classDeclaration = ClassDeclaration($"{endPoint.Name} : {Constants.Generation.Interface}")
            .AddModifiers(
                Token(SyntaxKind.PublicKeyword),
                Token(SyntaxKind.SealedKeyword));

        classDeclaration = classDeclaration.AddMembers(
            Helper.CreateProperty("Name", endPoint.Name),
            Helper.CreateProperty("Group", Path.GetFileName(endPoint.Path)),
            Helper.CreateProperty("Method", endPoint.Method),
            Helper.CreateProperty("Path", endPoint.Path),
            Helper.CreateProperty("Description", endPoint.Description!),
            Helper.CreateMethod(endPoint.Method, endPoint.Path, endPoint.Name));

        var compilationUnit = CompilationUnit()
            .AddUsings(
                UsingDirective(ParseName("Microsoft.AspNetCore.Builder")),
                UsingDirective(ParseName("Microsoft.AspNetCore.Http")),
                UsingDirective(ParseName("Microsoft.AspNetCore.Routing")),
                UsingDirective(ParseName("Microsoft.Extensions.DependencyInjection")),
                UsingDirective(ParseName("Microsoft.Extensions.Logging")))
            .AddMembers(
                NamespaceDeclaration(
                    ParseName($"{Constants.Generation.NameSpace}.Generated"))
            .AddMembers(classDeclaration)
            .AddMembers(requestSource)
            .AddMembers(responseSources.ToArray()))
            .NormalizeWhitespace();

        return new GeneratedSource()
        {
            HintName = endPoint.Name,
            Source = compilationUnit.ToFullString()
        };
    }
    internal static GeneratedSource GenerateMapAll(IEnumerable<string> endpointTypes) => Helper.GenerateMapAll("ToMap", endpointTypes);
}