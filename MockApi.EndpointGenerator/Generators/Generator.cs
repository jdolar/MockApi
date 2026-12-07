using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using MockApi.EndpointGenerator.Models;
using System;
using System.Collections.Immutable;
using System.Diagnostics;
using System.Linq;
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

                // Generate EndPoint
                GeneratedSource endPointSource = EndPoint.Generate(endpoint.Definition!);
                spc.AddSource($"{endPointSource.HintName}{Constants.Generation.Files.Postfix}", endPointSource.Source);
                meta.Properties.Add(new PropertyModel()
                {
                    Name = endpoint.Definition!.Name,
                    Type = $"{Constants.Generation.NameSpace}.Generated.{endpoint.Definition!.Name}"
                });
            }

            // Generate Meta information
            var metaSource = Helper.Generate_old(meta);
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
}