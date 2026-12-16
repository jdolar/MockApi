using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using MockApi.EndpointGenerator.Models;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics;
using System.Linq;
namespace MockApi.EndpointGenerator.Generators;

[Generator]
internal sealed class Generate : IIncrementalGenerator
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
            Meta meta = new();
            foreach (var endpoint in endpoints)
            {
                if (endpoint.Definition is null)
                    continue;

                // Generate EndPoint
                GeneratedSource endPointSource = Generate.EndPoint(endpoint.FilePath, endpoint.Definition!);
                spc.AddSource($"{endPointSource.HintName}{Constants.Generation.Files.Postfix}", endPointSource.Source);

                //Add MetaData
                meta.Data.Add(endPointSource.Meta);
            }

            // Generate Meta information
            GeneratedSource metaSource = Generate.Meta(meta);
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
             results.Select(result =>
                     $"global::{Constants.Generation.GeneratedNameSpace}.{result.Definition!.Name}")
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

            GeneratedSource endPoint = Generate.MapAll(endpoints);
            spc.AddSource($"{endPoint.HintName}{Constants.Generation.Files.Postfix}", endPoint.Source);
        });
    }
    internal static GeneratedSource EndPoint(string fileName, Models.FromJson.EndPoint endPoint)
    {
        // Generate Request
        List<PropertyModel> properties = Mapper.MapRequestProperties(endPoint.Request!.Properties);
        ClassDeclarationSyntax request = Syntax.CreateRequest(endPoint.Name, properties);

        // Generate Responses    
        List<Models.Response> responseBodies = Mapper.MapResponses(endPoint);
        List<ClassDeclarationSyntax> responses = Syntax.CreateResponses(endPoint.Name, responseBodies);
        Models.Response returnResponse = Mapper.ResolveResponse(responseBodies, Constants.Generation.DefaultResponseStatusCode);

        // Generate EndPoint
        CompilationUnitSyntax source = Syntax.CreateEndPoint(endPoint, returnResponse, request, responses);
        return Mapper.MapGeneratedSource(endPoint, fileName, source.ToFullString());
    }
    internal static GeneratedSource MapAll(IEnumerable<string> endpointTypes)
    {
        CompilationUnitSyntax source = Syntax.CreateMapAll(endpointTypes);
        return Mapper.MapGeneratedSource("ToMap", source.ToFullString());
    }
    internal static GeneratedSource Meta(Meta meta)
    {
        CompilationUnitSyntax source = Syntax.CreateMeta(meta);
        return Mapper.MapGeneratedSource(nameof(Models.Meta), source.ToFullString());
    }
}