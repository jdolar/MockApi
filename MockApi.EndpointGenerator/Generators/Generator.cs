using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using MockApi.EndpointGenerator.Models;
using MockApi.EndpointGenerator.Models.FromJson;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
namespace MockApi.EndpointGenerator.Generators;

[Generator]
public sealed class Generator : IIncrementalGenerator
{
    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
//#if DEBUG
//        if (!Debugger.IsAttached)
//            Debugger.Launch();
//#endif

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
                Definition = Parser.Parse(file.Content!)
            })
            .Where(static result => result.Definition is not null);

        context.RegisterSourceOutput(definitions,
            static (spc, result) =>
            {
                if (result.Definition is null)
                    return;

                var definition = result.Definition;

                // Generate DTO
                ObjectModel requestModel = new()
                {
                    Name = definition.Name,
                    Namespace = Constants.Generation.NameSpace,
                    Properties = []
                };
                foreach (var property in definition.Request!.Properties!)
                {
                    var propertyModel = Mapper.MapProperty(property.Key, property.Value);
                    requestModel.Properties.Add(propertyModel);
                }

                var requestSource = Model.Generate(requestModel);
                spc.AddSource($"{requestSource.HintName}_{Constants.Generation.DtoFilePostfix}{Constants.Generation.FilePostfix}", requestSource.Source);

                // Generate Responses
                List<Response> res = definition.Responses;
                // To-Do Generate response models


                // Generate endpoint
                var endPointSource = EndPoint.Generate(definition.Name, definition.Method, definition.Route, definition.Description!);
                spc.AddSource($"{definition.Name}_{Constants.Generation.EndpointFilePostFix}{Constants.Generation.FilePostfix}", endPointSource);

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
            .Select(static (result, _) =>
                $"global::{Constants.Generation.NameSpace}.EndPoint_{result.Definition!.Name}")
            .Collect();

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

            var source = EndPoint.GenerateMapAll(endpoints);

            spc.AddSource($"EndPoints{Constants.Generation.FilePostfix}", source);
        });
    }
}