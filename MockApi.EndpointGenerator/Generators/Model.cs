using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using MockApi.EndpointGenerator.Models;
using System.Linq;
using static Microsoft.CodeAnalysis.CSharp.SyntaxFactory;
namespace MockApi.EndpointGenerator.Generators;
internal static class Model
{
    public static GeneratedSource Generate(ObjectModel model)
    {
        var properties = model.Properties
            .Select(GenerateProperty)
            .ToArray();

        var classDeclaration = ClassDeclaration(model.Name)
            .AddModifiers(
                Token(SyntaxKind.InternalKeyword),
                Token(SyntaxKind.SealedKeyword))
            .AddMembers(properties);

        var namespaceDeclaration = NamespaceDeclaration(
                ParseName(model.Namespace))
            .AddMembers(classDeclaration);

        var compilationUnit = CompilationUnit()
            .AddMembers(namespaceDeclaration)
            .NormalizeWhitespace();

        return new GeneratedSource()
        {
            HintName = model.Name,
            Source = compilationUnit.ToFullString()
        };
    }

    private static PropertyDeclarationSyntax GenerateProperty(PropertyModel property)
    {
        var propertyType = ParseTypeName(property.Type);

        if (property.Nullable && !property.Type.EndsWith("?"))
        {
            propertyType = NullableType(propertyType);
        }

        return PropertyDeclaration(propertyType, property.Name)
            .AddModifiers(Token(SyntaxKind.PublicKeyword))
            .AddAccessorListAccessors(
                AccessorDeclaration(SyntaxKind.GetAccessorDeclaration)
                    .WithSemicolonToken(Token(SyntaxKind.SemicolonToken)),
                AccessorDeclaration(SyntaxKind.SetAccessorDeclaration)
                    .WithSemicolonToken(Token(SyntaxKind.SemicolonToken)));
    }
}