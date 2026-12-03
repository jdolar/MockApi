using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using MockApi.EndpointGenerator.Models;
using System.Collections.Generic;
using System.Linq;
using static Microsoft.CodeAnalysis.CSharp.SyntaxFactory;
namespace MockApi.EndpointGenerator.Generators;
internal static class Model
{
    internal static ClassDeclarationSyntax GenerateClass(ObjectModel model)
    {
        var properties = model.Properties
            .Select(GenerateProperty)
            .ToArray();

        return ClassDeclaration(model.Name)
            .AddModifiers(
                Token(SyntaxKind.InternalKeyword),
                Token(SyntaxKind.SealedKeyword))
            .AddMembers(properties); ;
    }
    internal static GeneratedSource Generate_old(ObjectModel model)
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
    internal static PropertyDeclarationSyntax GenerateProperty(PropertyModel property)
    {
        var propertyType = ParseTypeName(property.Type);

        if (property.Nullable && !property.Type.EndsWith("?"))
            propertyType = NullableType(propertyType);

        var modifiers = new List<SyntaxToken>
        {
            Token(SyntaxKind.PublicKeyword)
        };
        
        if (property.Required)
            modifiers.Add(Token(SyntaxKind.RequiredKeyword));
        
        return PropertyDeclaration(propertyType, property.Name)
            .AddModifiers(modifiers.ToArray())
            .AddAccessorListAccessors(
                AccessorDeclaration(SyntaxKind.GetAccessorDeclaration)
                    .WithSemicolonToken(Token(SyntaxKind.SemicolonToken)),
                AccessorDeclaration(SyntaxKind.SetAccessorDeclaration)
                    .WithSemicolonToken(Token(SyntaxKind.SemicolonToken)));
    }
}