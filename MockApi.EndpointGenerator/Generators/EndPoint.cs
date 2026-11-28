using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System;
using System.Collections.Generic;
using static Microsoft.CodeAnalysis.CSharp.SyntaxFactory;
using System.Linq;
namespace MockApi.EndpointGenerator.Generators;
internal static class EndPoint
{
    public static string Generate(string name, string method, string route, string description)
    {
        var classDeclaration = ClassDeclaration($"{Constants.Generation.EndpointFilePostFix}_{name}:{Constants.Generation.Interface}")
            .AddModifiers(
                Token(SyntaxKind.PublicKeyword),
                Token(SyntaxKind.SealedKeyword));

        classDeclaration = classDeclaration.AddMembers(
            CreateProperty("Name", name),
            CreateProperty("GroupName", name),
            CreateProperty("Method", method),
            CreateProperty("Route", route),
            CreateProperty("Description", description),
            CreateMethod(method, route, name));

        return CompilationUnit()
            .AddUsings(
                    UsingDirective(ParseName("Microsoft.AspNetCore.Builder")),
                    UsingDirective(ParseName("Microsoft.AspNetCore.Http")),
                    UsingDirective(ParseName("Microsoft.AspNetCore.Routing")),
                    UsingDirective(ParseName("Microsoft.Extensions.DependencyInjection")),
                    UsingDirective(ParseName("Microsoft.Extensions.Logging")))
            .AddMembers(
                NamespaceDeclaration(
                    ParseName(Constants.Generation.NameSpace))
            .AddMembers(classDeclaration))
            .NormalizeWhitespace()
            .ToFullString();
    }
    private static PropertyDeclarationSyntax CreateProperty(string name, string value)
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
    private static FieldDeclarationSyntax CreateVariable(
        string name,
        string value)
    {
        return FieldDeclaration(
                VariableDeclaration(
                        PredefinedType(
                            Token(SyntaxKind.StringKeyword)))
                    .AddVariables(
                        VariableDeclarator(name)
                            .WithInitializer(
                                EqualsValueClause(
                                    LiteralExpression(
                                        SyntaxKind.StringLiteralExpression,
                                        Literal(value))))))
            .AddModifiers(
                Token(SyntaxKind.PublicKeyword),
                Token(SyntaxKind.StaticKeyword));
    }
    public static string GenerateMapAll(IEnumerable<string> endpointTypes)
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

        var classDeclaration = ClassDeclaration("Generated")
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

        return compilationUnit.ToFullString();
    }

    private static StatementSyntax CreateMapInvocation(string endpointType)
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
    private static MethodDeclarationSyntax CreateMethod(string method, string route,string requestType)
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
}