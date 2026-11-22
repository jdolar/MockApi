using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System;
using System.Linq;
namespace MockApi.EndpointGenerator;

[Generator]
public class EndpointGenerator : IIncrementalGenerator
{
    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        context.RegisterPostInitializationOutput(ctx =>
        {
            ctx.AddSource("GeneratorTest.g.cs", """
            namespace MockApi.Core.Generated
            {
                public static class GeneratorTest
                {
                    public const string Message = "Generator is running!";
                }
            }
            """);
        });

        var jsonDefinitions = context.AdditionalTextsProvider
            .Where(static file =>
                file.Path.EndsWith(".json", StringComparison.OrdinalIgnoreCase))
            .Select(static (file, cancellationToken) =>
            {
                var text = file.GetText(cancellationToken);

                return new
                {
                    FilePath = file.Path,
                    Content = text?.ToString()
                };
            })
            .Where(static file => file.Content is not null)
            .Select(static (file, _) =>
                new
                {
                    file.FilePath,
                    Definition = Parser.Parse(file.Content!)
                });

        context.RegisterSourceOutput(jsonDefinitions, static (spc, definition) =>
        {
            if (definition.Definition is null)
                return;

            var source = $$"""
                namespace MockApi.Core.Generated
                {
                    internal static class JsonDefinition_{{definition.Definition.Name}}
                    {
                        public const string Name = "{{definition.Definition.Name}}";
                        public const string Route = "{{definition.Definition.Route}}";
                    }
                }
                """;

            spc.AddSource($"JsonDefinition_{definition.Definition.Name}.g.cs", source);
        });

        // Find all class declarations
        var classDeclarations = context.SyntaxProvider.CreateSyntaxProvider(
            predicate: static (node, _) => node is ClassDeclarationSyntax,
            transform: static (ctx, _) =>
            {
                var symbol = ctx.SemanticModel.GetDeclaredSymbol((ClassDeclarationSyntax)ctx.Node);

                if (symbol is INamedTypeSymbol namedSymbol &&
                    namedSymbol.AllInterfaces.Any(i => i.Name == "IEndPoint"))
                {
                    return namedSymbol.ToDisplayString();
                }

                return null;
            })
            .Where(static s => s is not null);

        // Collect all discovered endpoint types
        var endpointTypes = classDeclarations.Collect();

        context.RegisterSourceOutput(endpointTypes, static (spc, endpoints) =>
        {
            var types = endpoints.Where(t => t is not null).Select(t => t!).ToArray();
            if (types.Length == 0) return;

            // Generate the MapAll static class
            var source = $$"""
                using Microsoft.AspNetCore.Routing;

                namespace MockApi.Core.EndPoints
                {
                    public static class Generated
                    {
                        public static void MapAll(IEndpointRouteBuilder app)
                        {
                            {{string.Join("\n", types.Select(t => t + ".Map(app);"))}}
                        }
                    }
                }
                """;

            spc.AddSource("GeneratedEndpoints.g.cs", source);
        });
    }
}

