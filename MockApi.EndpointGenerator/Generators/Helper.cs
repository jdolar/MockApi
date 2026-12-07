using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using MockApi.EndpointGenerator.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using static Microsoft.CodeAnalysis.CSharp.SyntaxFactory;
namespace MockApi.EndpointGenerator.Generators;

internal static class Helper
{
    internal static PropertyDeclarationSyntax CreateProperty(string name, string value)
    {
        return PropertyDeclaration(
                PredefinedType(Token(SyntaxKind.StringKeyword)),
                Identifier(name))
            .AddModifiers(
                Token(SyntaxKind.PublicKeyword),
                Token(SyntaxKind.StaticKeyword))
            .WithExpressionBody(
                ArrowExpressionClause(
                    LiteralExpression(
                        SyntaxKind.StringLiteralExpression,
                        Literal(value))))
            .WithSemicolonToken(Token(SyntaxKind.SemicolonToken));
    }
    internal static MethodDeclarationSyntax CreateMethod(string method, string route, string requestType)
    {

        var mapMethod = method.ToUpperInvariant() switch
        {
            "POST" => "Post",
            "GET" => "Get",
            "PUT" => "Put",
            "DELETE" => "Delete",
            "PATCH" => "Patch",
            _ => throw new ArgumentOutOfRangeException(nameof(method), method, "Unsupported HTTP method.")
        };

        var lambda = ParenthesizedLambdaExpression()
            .WithParameterList(
                ParameterList(
                    SingletonSeparatedList(
                        Parameter(Identifier("request"))
                            .WithType(ParseTypeName(requestType)))))
            .WithBlock(
                Block(
                    ReturnStatement(
                        InvocationExpression(
                            MemberAccessExpression(
                                SyntaxKind.SimpleMemberAccessExpression,
                                IdentifierName("Results"),
                                IdentifierName("Ok")))
                        .AddArgumentListArguments(
                            Argument(IdentifierName("request"))))));

        var mapInvocation = InvocationExpression(
                MemberAccessExpression(
                    SyntaxKind.SimpleMemberAccessExpression,
                    IdentifierName("app"),
                    IdentifierName($"Map{mapMethod}")))
            .AddArgumentListArguments(
                Argument(
                    LiteralExpression(
                        SyntaxKind.StringLiteralExpression,
                        Literal(route))),
                Argument(lambda));

        return MethodDeclaration(
                PredefinedType(Token(SyntaxKind.VoidKeyword)),
                Identifier("Map"))
            .AddModifiers(
                Token(SyntaxKind.PublicKeyword),
                Token(SyntaxKind.StaticKeyword))
            .AddParameterListParameters(
                Parameter(Identifier("app"))
                    .WithType(ParseTypeName("IEndpointRouteBuilder")))
            .WithBody(
                Block(
                    ExpressionStatement(mapInvocation)));
    }
    internal static ClassDeclarationSyntax CreateResponse(ObjectModel model)
    {
        var properties = model.Properties
            .Select(CreateResponseProperty)
            .ToArray();

        return ClassDeclaration(model.Name)
            .AddModifiers(
                Token(SyntaxKind.InternalKeyword),
                Token(SyntaxKind.SealedKeyword))
            .AddMembers(properties);
    }
    internal static ClassDeclarationSyntax CreateRequest(ObjectModel model)
    {
        var properties = model.Properties
            .Select(CreateRequestField)
            .ToArray();

        return ClassDeclaration(model.Name)
            .AddModifiers(
                Token(SyntaxKind.InternalKeyword),
                Token(SyntaxKind.SealedKeyword))
            .AddMembers(properties);
    }
    internal static GeneratedSource Generate_old(ObjectModel model)
    {
        var properties = model.Properties
            .Select(GeneratePropertyWithValue)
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
    internal static PropertyDeclarationSyntax GeneratePropertyWithValue(PropertyModel property)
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
            .WithExpressionBody(ArrowExpressionClause(CreatePropertyValueLiteral(property)))
            .WithSemicolonToken(Token(SyntaxKind.SemicolonToken));
    }
    internal static PropertyDeclarationSyntax CreateRequestField(PropertyModel property)
    {
        var accessorKind = property.Required ? SyntaxKind.InitAccessorDeclaration : SyntaxKind.SetAccessorDeclaration;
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
                .WithAccessorList(
                    AccessorList(
                        List(new[]
                        {
                            AccessorDeclaration(SyntaxKind.GetAccessorDeclaration)
                                .WithSemicolonToken(Token(SyntaxKind.SemicolonToken)),

                            AccessorDeclaration(accessorKind)
                                .WithSemicolonToken(Token(SyntaxKind.SemicolonToken)),
                        }
                    )
                )
             )
            .AddModifiers(modifiers.ToArray()
            );
    }
    internal static PropertyDeclarationSyntax CreateResponseProperty(PropertyModel property)
    {
        var accessorKind = property.Required ? SyntaxKind.InitAccessorDeclaration : SyntaxKind.SetAccessorDeclaration;
        var propertyType = ParseTypeName(property.Type);

        if (property.Nullable && !property.Type.EndsWith("?"))
            propertyType = NullableType(propertyType);

        var modifiers = new List<SyntaxToken>
        {
            Token(SyntaxKind.PublicKeyword)
        };

        return PropertyDeclaration(propertyType, property.Name)
                .WithAccessorList(
                    AccessorList(
                        List(new[]
                        {
                            AccessorDeclaration(SyntaxKind.GetAccessorDeclaration)
                                .WithSemicolonToken(Token(SyntaxKind.SemicolonToken)),

                            AccessorDeclaration(accessorKind)
                                .WithSemicolonToken(Token(SyntaxKind.SemicolonToken)),
                        }
                    )
                )         
             )
            .WithInitializer(EqualsValueClause(CreatePropertyValueLiteralV2(property)))
            .WithSemicolonToken(Token(SyntaxKind.SemicolonToken))
            .AddModifiers(modifiers.ToArray()         
            );
    }
    internal static GeneratedSource GenerateMapAll(string name, IEnumerable<string> endpointTypes)
    {
        var statements = endpointTypes
            .Select(CreateMapInvocation)
            .ToArray();

        var methodDeclaration = MethodDeclaration(
                PredefinedType(Token(SyntaxKind.VoidKeyword)),
                Identifier("MapAll"))
            .AddModifiers(
                Token(SyntaxKind.PublicKeyword),
                Token(SyntaxKind.StaticKeyword))
            .AddParameterListParameters(
                Parameter(Identifier("app"))
                    .WithType(ParseTypeName("IEndpointRouteBuilder")))
            .WithBody(Block(statements));

        var classDeclaration = ClassDeclaration("ToMap")
            .AddModifiers(
                Token(SyntaxKind.PublicKeyword),
                Token(SyntaxKind.StaticKeyword))
            .AddMembers(methodDeclaration);

        var namespaceDeclaration = NamespaceDeclaration(
                ParseName(Constants.Generation.NameSpace))
            .AddMembers(classDeclaration);

        var compilationUnit = CompilationUnit()
            .AddUsings(
                UsingDirective(ParseName("Microsoft.AspNetCore.Routing")))
            .AddMembers(namespaceDeclaration)
            .NormalizeWhitespace();

        return new GeneratedSource()
        {
            HintName = name,
            Source = compilationUnit.ToFullString()
        };
    }
    internal static StatementSyntax CreateMapInvocation(string endpointType)
    {
        return ExpressionStatement(
            InvocationExpression(
                MemberAccessExpression(
                    SyntaxKind.SimpleMemberAccessExpression,
                    ParseName(endpointType),
                    IdentifierName("Map")))
            .AddArgumentListArguments(
                Argument(IdentifierName("app"))));
    }
    internal static ExpressionSyntax CreatePropertyValueLiteral(PropertyModel property)
    {
        return property.Type switch
        {
            "int" => LiteralExpression(
                SyntaxKind.NumericLiteralExpression,
                Literal(int.Parse(property.Value))),

            "double" => LiteralExpression(
                SyntaxKind.NumericLiteralExpression,
                Literal(double.Parse(property.Value))),

            "bool" => LiteralExpression(
                property.Value == "true"
                    ? SyntaxKind.TrueLiteralExpression
                    : SyntaxKind.FalseLiteralExpression),

            "string" => LiteralExpression(
                SyntaxKind.StringLiteralExpression,
                Literal(property.Value)),

            _ => LiteralExpression(
                SyntaxKind.NullLiteralExpression)
        };
    }
    internal static ExpressionSyntax CreatePropertyValueLiteralV2(PropertyModel property)
    {
        return property.Type switch
        {
            "int" => LiteralExpression(
                SyntaxKind.NumericLiteralExpression,
                Literal(int.Parse(property.Value))),

            "double" => LiteralExpression(
                SyntaxKind.NumericLiteralExpression,
                Literal(double.Parse(property.Value))),

            "bool" => LiteralExpression(
                property.Value == "true"
                    ? SyntaxKind.TrueLiteralExpression
                    : SyntaxKind.FalseLiteralExpression),

            "string" => LiteralExpression(
                SyntaxKind.StringLiteralExpression,
                Literal(property.Value)),

            _ => LiteralExpression(
                SyntaxKind.NullLiteralExpression)
        };
    }
}
