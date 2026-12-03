using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using MockApi.EndpointGenerator.Models;
using MockApi.EndpointGenerator.Models.FromJson;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics;
using System.Dynamic;
using System.Linq;
using System.Text.Json;
using System.Xml.Linq;
namespace MockApi.EndpointGenerator.Generators;

[Generator]
internal sealed class Generator : IIncrementalGenerator
{
    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
#if DEBUG
        if (!Debugger.IsAttached)
            Debugger.Launch();
#endif

        var definitions = context.AdditionalTextsProvider
            .Where(static file => file.Path.EndsWith(".json", StringComparison.OrdinalIgnoreCase))
            .Select(static (file, ct) => new
            {
                FilePath = file.Path,
                Content = file.GetText(ct)?.ToString()
            })
            .Where(static file => file.Content is not null)
            .Select(static (file, _) => new
            {
                file.FilePath,
                Definition = Parser.ParseFile(file.Content!)
            })
            .Where(static result => result.Definition is not null)
            .Collect();

        context.RegisterSourceOutput(definitions,
        static (spc, endpoints) =>
        {
            ObjectModel meta = new(Constants.Generation.Files.Meta, Constants.Generation.NameSpace);
            foreach (var endpoint in endpoints)
            {
                if (endpoint.Definition is null)
                    continue;

                // Generate DTO
                ObjectModel requestModel = new($"{endpoint.Definition.Name}_{Constants.Generation.Files.RequestPostfix}", Constants.Generation.NameSpace);
                foreach (var property in endpoint.Definition.Request!.Properties!)
                {
                    var propertyModel = Mapper.MapRequestProperty(property.Key, property.Value);
                    requestModel.Properties.Add(propertyModel);
                }
                var requestSource = Model.Generate(requestModel);
                spc.AddSource($"{requestSource.HintName}_{Constants.Generation.Files.RequestPostfix}{Constants.Generation.Files.Postfix}", requestSource.Source);
                
                // Generate Responses
                var responses = endpoint.Definition.Responses;
                foreach (var response in responses)
                {
                    if (response.Body is not JsonElement body)
                        continue;

                    var responseProperties = Mapper.MapResponseProperties(body);
                    ObjectModel responseObject = new($"{endpoint.Definition.Name}_{Constants.Generation.Files.ResponsePostfix}_{response.StatusCode}", Constants.Generation.NameSpace, responseProperties);
    
                    var responseSource = Model.Generate(responseObject);
                    spc.AddSource($"{responseSource.HintName}{Constants.Generation.Files.Postfix}", responseSource.Source);
                }

                //Attach Meta information
                meta.Properties.Add(new PropertyModel()
                {
                    Name = endpoint.Definition.Name,
                    Type = "string",
                    Nullable = false,
                    Required = true
                });

                // Generate EndPoint
                var endPointSource = EndPoint.Generate(endpoint.Definition.Name, endpoint.Definition.Method, endpoint.Definition.Path, endpoint.Definition.Description!);
                spc.AddSource($"{endPointSource.HintName}{Constants.Generation.Files.Postfix}", endPointSource.Source);
            }

            // Generate Meta information
            var metaSource = Model.Generate(meta);
            spc.AddSource($"{metaSource.HintName}{Constants.Generation.Files.Postfix}", metaSource.Source);
        });

        // Find manually written endpoint classes
        var manualEndpointTypes = context.SyntaxProvider.CreateSyntaxProvider(
            predicate: static (node, _) => node is ClassDeclarationSyntax,
            transform: static (ctx, _) =>
            {
                var symbol = ctx.SemanticModel.GetDeclaredSymbol(
                    (ClassDeclarationSyntax)ctx.Node);

                if (symbol is INamedTypeSymbol namedSymbol &&
                    namedSymbol.AllInterfaces.Any(
                        i => i.Name == Constants.Generation.Interface))
                {
                    return namedSymbol.ToDisplayString(
                        SymbolDisplayFormat.FullyQualifiedFormat);
                }

                return null;
            })
            .Where(static type => type is not null)
            .Select(static (type, _) => type!);

        // Generate endpoint type names from JSON definitions
        var generatedEndpointTypes = definitions
         .Select(static (results, _) =>
             results
                 .Select(result =>
                     $"global::{Constants.Generation.NameSpace}.Generated.{result.Definition!.Name}")
                 .ToImmutableArray());

        // Collect manually written endpoint types
        var collectedManualTypes = manualEndpointTypes.Collect();

        // Combine both collections
        var allEndpointTypes = collectedManualTypes
            .Combine(generatedEndpointTypes)
            .Select(static (combined, _) =>
                combined.Left
                    .Concat(combined.Right)
                    .Distinct(StringComparer.Ordinal)
                    .ToArray());

        // Generate MapAll
        context.RegisterSourceOutput(allEndpointTypes, static (spc, endpoints) =>
        {
            if (endpoints.Length == 0)
                return;

            var endPoint = EndPoint.GenerateMapAll(endpoints);
            spc.AddSource($"{endPoint.HintName}{Constants.Generation.Files.Postfix}", endPoint.Source);
        });
    }
    public void Initialize_old(IncrementalGeneratorInitializationContext context)
    {

//#if DEBUG
//        if (!Debugger.IsAttached)
//            Debugger.Launch();
//#endif

//        var definitions = context.AdditionalTextsProvider
//            .Where(static file => file.Path.EndsWith(".json", StringComparison.OrdinalIgnoreCase))
//            .Select(static (file, ct) => new
//            {
//                FilePath = file.Path,
//                Content = file.GetText(ct)?.ToString()
//            })
//            .Where(static file => file.Content is not null)
//            .Select(static (file, _) => new
//            {
//                file.FilePath,
//                Definition = Parser.ParseFile(file.Content!)
//            })
//            .Where(static result => result.Definition is not null);


//        context.RegisterSourceOutput(definitions,
//            static (spc, result) =>
//            {
//                var definition = result.Definition;
//                if (definition is null)
//                    return;

//                // Generate DTO
//                ObjectModel requestModel = new()
//                {
//                    Name = definition.Name,
//                    Namespace = Constants.Generation.NameSpace,
//                    Properties = []
//                };
//                foreach (var property in definition.Request!.Properties!)
//                {
//                    var propertyModel = Mapper.MapRequestProperty(property.Key, property.Value);
//                    requestModel.Properties.Add(propertyModel);
//                }
//                var requestSource = Model.Generate(requestModel);
//                spc.AddSource($"{requestSource.HintName}_{Constants.Generation.Files.RequestPostfix}{Constants.Generation.Files.Postfix}", requestSource.Source);

//                // Generate Responses
//                var responses = definition.Responses;
//                foreach (var response in responses)
//                {
//                    if (response.Body is not JsonElement body)
//                        continue;

//                    var responseProperties = Mapper.MapResponseProperties(body);
//                    ObjectModel responseObject = new()
//                    {
//                        Name = $"{definition.Name}_{Constants.Generation.Files.ResponsePostfix}_{response.StatusCode}",
//                        Namespace = Constants.Generation.NameSpace,
//                        Properties = responseProperties
//                    };
//                    var responseSource = Model.Generate(responseObject);
//                    spc.AddSource($"{responseObject.Name}{Constants.Generation.Files.Postfix}", responseSource.Source);
//                }
//                // Generate endpoint(s)
//                var endPointSource = EndPoint.Generate(definition.Name, definition.Method, definition.Path, definition.Description!);
//                spc.AddSource($"{definition.Name}_{Constants.Generation.Files.EndpointPostFix}{Constants.Generation.Files.Postfix}", endPointSource);

//            });

//        // Find manually written endpoint classes
//        var manualEndpointTypes = context.SyntaxProvider.CreateSyntaxProvider(
//            predicate: static (node, _) => node is ClassDeclarationSyntax,
//            transform: static (ctx, _) =>
//            {
//                var symbol = ctx.SemanticModel.GetDeclaredSymbol(
//                    (ClassDeclarationSyntax)ctx.Node);

//                if (symbol is INamedTypeSymbol namedSymbol &&
//                    namedSymbol.AllInterfaces.Any(
//                        i => i.Name == Constants.Generation.Interface))
//                {
//                    return namedSymbol.ToDisplayString(
//                        SymbolDisplayFormat.FullyQualifiedFormat);
//                }

//                return null;
//            })
//            .Where(static type => type is not null)
//            .Select(static (type, _) => type!);

//        // Generate endpoint type names from JSON definitions
//        var generatedEndpointTypes = definitions
//            .Select(static (result, _) =>
//                $"global::{Constants.Generation.NameSpace}.EndPoint_{result.Definition!.Name}")
//            .Collect();

//        // Collect manually written endpoint types
//        var collectedManualTypes = manualEndpointTypes.Collect();

//        // Combine both collections
//        var allEndpointTypes = collectedManualTypes
//            .Combine(generatedEndpointTypes)
//            .Select(static (combined, _) =>
//                combined.Left
//                    .Concat(combined.Right)
//                    .Distinct(StringComparer.Ordinal)
//                    .ToArray());

//        // Generate MapAll
//        context.RegisterSourceOutput(allEndpointTypes, static (spc, endpoints) =>
//        {
//            if (endpoints.Length == 0)
//                return;

//            var source = EndPoint.GenerateMapAll(endpoints);

//            spc.AddSource($"EndPoints{Constants.Generation.Files.Postfix}", source);
//        });
  }
}