using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using MockApi.EndpointGenerator.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using static Microsoft.CodeAnalysis.CSharp.SyntaxFactory;
namespace MockApi.EndpointGenerator.Generators;

internal static class Syntax
{
    internal static CompilationUnitSyntax CreateEndPoint(Models.FromJson.EndPoint endPoint, Models.Response returnResponse, ClassDeclarationSyntax request, List<ClassDeclarationSyntax> responses)
    {
        var endPointClass = ClassDeclaration($"{endPoint.Name} : {Constants.Generation.Interface}")
             .AddModifiers(Token(SyntaxKind.PublicKeyword), Token(SyntaxKind.SealedKeyword))
             .AddMembers(
                 CreateEndPointField(new PropertyModel { Name = nameof(Models.FromJson.EndPoint.Name), Value = endPoint.Name, Type = "string" }),
                 CreateEndPointField(new PropertyModel { Name = nameof(Models.FromJson.EndPoint.Group), Value = endPoint.Group, Type = "string" }),
                 CreateEndPointField(new PropertyModel { Name = nameof(Models.FromJson.EndPoint.Path), Value = endPoint.Path, Type = "string" }),
                 CreateEndPointField(new PropertyModel { Name = nameof(Models.FromJson.EndPoint.Method), Value = endPoint.Method, Type = "string" }),
                 CreateEndPointField(new PropertyModel { Name = nameof(Models.FromJson.EndPoint.Description), Value = endPoint.Description ??= string.Empty, Type = "string" }),
                 CreateMethod(endPoint.Method, endPoint.Path, endPoint.Name, returnResponse.Name.Value, int.TryParse(returnResponse.StatusCode.Value, out var statusCode) ? statusCode : 0));

        return CompilationUnit()
            .AddUsings(
                UsingDirective(ParseName("Microsoft.AspNetCore.Builder")),
                UsingDirective(ParseName("Microsoft.AspNetCore.Http")),
                UsingDirective(ParseName("Microsoft.AspNetCore.Routing")),
                UsingDirective(ParseName("Microsoft.Extensions.DependencyInjection")),
                UsingDirective(ParseName("Microsoft.Extensions.Logging")))
            .AddMembers(NamespaceDeclaration(ParseName(Constants.Generation.GeneratedNameSpace))
            .AddMembers(endPointClass)
            .AddMembers(request)
            .AddMembers(responses.ToArray()))
            .NormalizeWhitespace();
    }
    internal static CompilationUnitSyntax CreateMeta(Meta meta)
    {
        var metaData = CreateMetaData(meta);
        var metaClass = ClassDeclaration(nameof(Meta))

                .AddModifiers(Token(SyntaxKind.PublicKeyword), Token(SyntaxKind.SealedKeyword))
                .AddMembers(CreateDateTimeProperty(meta.Generated))
                .AddMembers(metaData);

        return CompilationUnit()
            .AddUsings(
                UsingDirective(ParseName("System")),
                UsingDirective(ParseName("MockApi.Core.Data")),
                UsingDirective(ParseName("System.Collections.Generic")))
            .AddMembers(NamespaceDeclaration(ParseName($"{Constants.Generation.GeneratedNameSpace}"))
            .AddMembers(metaClass))
            .NormalizeWhitespace();
    }
    internal static CompilationUnitSyntax CreateMapAll(IEnumerable<string> endpointTypes)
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

        return CompilationUnit()
            .AddUsings(
                UsingDirective(ParseName("Microsoft.AspNetCore.Routing")))
            .AddMembers(namespaceDeclaration)
            .NormalizeWhitespace();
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
    internal static ExpressionSyntax CreateDateTimeExpression(DateTime value)
    {
        return ObjectCreationExpression(ParseTypeName("DateTime"))
            .WithArgumentList(
                ArgumentList(
                    SeparatedList<ArgumentSyntax>(
                    [
                        Argument(LiteralExpression(SyntaxKind.NumericLiteralExpression, Literal(value.Year))),
                        Argument(LiteralExpression(SyntaxKind.NumericLiteralExpression, Literal(value.Month))),
                        Argument(LiteralExpression(SyntaxKind.NumericLiteralExpression, Literal(value.Day))),
                        Argument(LiteralExpression(SyntaxKind.NumericLiteralExpression, Literal(value.Hour))),
                        Argument(LiteralExpression(SyntaxKind.NumericLiteralExpression, Literal(value.Minute))),
                        Argument(LiteralExpression(SyntaxKind.NumericLiteralExpression, Literal(value.Second)))
                    ])));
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

            Constants.Generation.ResponseBodyClass => ObjectCreationExpression(
                                ParseTypeName(Constants.Generation.ResponseBodyClass))
                                .WithArgumentList(ArgumentList()),

            "List<MetaData>" => ObjectCreationExpression(
                                ParseTypeName("List<MetaData>"))
                                .WithArgumentList(ArgumentList()),

            "DateTime" => ObjectCreationExpression(
                          ParseTypeName("DateTime"))
                          .WithArgumentList(
                            ArgumentList(
                                SingletonSeparatedList(
                                    Argument(
                                        LiteralExpression(
                                            SyntaxKind.StringLiteralExpression,
                                            Literal(property.Value)))))),

            _ => LiteralExpression(SyntaxKind.NullLiteralExpression)
        };
    }
    internal static List<ClassDeclarationSyntax> CreateResponses(string className, List<Models.Response> responseBodies)
    {
        List<ClassDeclarationSyntax> responseSources = new();

        Mapper.MapDefaultResponse(201, className, false, responseBodies);
        Mapper.MapDefaultResponse(200, className, false, responseBodies);
        Mapper.MapDefaultResponse(404, className, true, responseBodies);

        foreach (var response in responseBodies)
        {
            var responseSource = CreateResponse(response);
            responseSources.Add(responseSource);
        }

        return responseSources;
    }
    internal static ClassDeclarationSyntax CreateResponse(Models.Response response)
    {
        var responseBody = response.Body
            .Select(CreateResponseProperty)
            .ToArray();

        var bodyClass = ClassDeclaration(Constants.Generation.ResponseBodyClass)
          .AddModifiers(Token(SyntaxKind.PublicKeyword), Token(SyntaxKind.SealedKeyword))
          .AddMembers(responseBody);

        var responseClass = ClassDeclaration(response.Name.Value)
            .AddModifiers(Token(SyntaxKind.PublicKeyword), Token(SyntaxKind.SealedKeyword))
            .AddMembers(
                CreateResponseProperty(new PropertyModel { Name = nameof(Models.Response.Name), Value = response.Name.Value, Type = "string" }),
                CreateResponseProperty(new PropertyModel { Name = nameof(Models.Response.StatusCode), Value = response.StatusCode.Value.ToString() ?? string.Empty, Type = "int" }),
                CreateResponseProperty(new PropertyModel { Name = nameof(Models.Response.Description), Value = response.Description?.Value ?? string.Empty, Type = "string" }),
                CreateResponseProperty(new PropertyModel { Name = nameof(Models.Response.Body), Value = "", Type = Constants.Generation.ResponseBodyClass })
            )
            .AddMembers(bodyClass);

        return responseClass;
    }
    internal static ClassDeclarationSyntax CreateRequest(string name, List<PropertyModel> properties)
    {
        var requestProperties = properties
            .Select(CreateRequestProperty)
            .ToArray();

        return ClassDeclaration($"{name}_{Constants.Generation.RequestClass}")
            .AddModifiers(
                Token(SyntaxKind.PublicKeyword),
                Token(SyntaxKind.SealedKeyword))
            .AddMembers(requestProperties);
    }
    internal static MethodDeclarationSyntax CreateMethod(string method, string route, string requestType, string responseType, int responseStatusCode)
    {
        var responseDeclaration = LocalDeclarationStatement(
                VariableDeclaration(
                    IdentifierName("var"))
                .AddVariables(
                    VariableDeclarator("response")
                        .WithInitializer(
                            EqualsValueClause(
                                ObjectCreationExpression(
                                    ParseTypeName(responseType))
                                .WithArgumentList(
                                    ArgumentList())))));
        var returnStatement = ReturnStatement(
                InvocationExpression(
                    MemberAccessExpression(
                        SyntaxKind.SimpleMemberAccessExpression,
                        IdentifierName("Results"),
                        IdentifierName("Json")))
                .AddArgumentListArguments(
                    Argument(
                        MemberAccessExpression(
                            SyntaxKind.SimpleMemberAccessExpression,
                            IdentifierName("response"),
                            IdentifierName("Body"))),
                    Argument(
                        MemberAccessExpression(
                            SyntaxKind.SimpleMemberAccessExpression,
                            IdentifierName("response"),
                            IdentifierName("StatusCode")))
                    .WithNameColon(
                        NameColon(IdentifierName("statusCode")))));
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
                            .WithType(ParseTypeName($"{requestType}_{Constants.Generation.RequestClass}")))))
            .WithBlock(
                Block(responseDeclaration, returnStatement));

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

        var acceptsInvocation = InvocationExpression(
            MemberAccessExpression(
                SyntaxKind.SimpleMemberAccessExpression,
                mapInvocation,
                GenericName(Identifier("Accepts"))
                .AddTypeArgumentListArguments(ParseTypeName($"{requestType}_{Constants.Generation.RequestClass}"))))
                .AddArgumentListArguments(
                    Argument(
                        LiteralExpression(
                            SyntaxKind.StringLiteralExpression,
                            Literal("application/json"))))
                .WithLeadingTrivia(Whitespace("    "), EndOfLine("\r\n"));

        var producesInvocation = InvocationExpression(
            MemberAccessExpression(
                SyntaxKind.SimpleMemberAccessExpression,
                acceptsInvocation,
                GenericName(Identifier("Produces"))
                .AddTypeArgumentListArguments(ParseTypeName($"{responseType}.{Constants.Generation.ResponseBodyClass}"))))
                .AddArgumentListArguments(
                    Argument(
                        LiteralExpression(
                        SyntaxKind.NumericLiteralExpression,
                        Literal(responseStatusCode))),
                    Argument(
                        LiteralExpression(
                            SyntaxKind.StringLiteralExpression,
                            Literal("application/json"))));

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
                Block(ExpressionStatement(producesInvocation)));
    }
    internal static PropertyDeclarationSyntax CreateRequestProperty(PropertyModel property)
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
    internal static PropertyDeclarationSyntax CreateDateTimeProperty(DateTime generated)
    {
        return PropertyDeclaration(ParseTypeName("DateTime"), nameof(Meta.Generated))
                .AddModifiers(Token(SyntaxKind.PublicKeyword))
                .AddAccessorListAccessors(
                    AccessorDeclaration(SyntaxKind.GetAccessorDeclaration)
                        .WithSemicolonToken(Token(SyntaxKind.SemicolonToken)),
                    AccessorDeclaration(SyntaxKind.SetAccessorDeclaration)
                        .WithSemicolonToken(Token(SyntaxKind.SemicolonToken)))
                .WithInitializer(
                    EqualsValueClause(CreateDateTimeExpression(generated)))
                .WithSemicolonToken(Token(SyntaxKind.SemicolonToken));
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
            .WithInitializer(EqualsValueClause(CreatePropertyValueLiteral(property)))
            .WithSemicolonToken(Token(SyntaxKind.SemicolonToken))
            .AddModifiers(modifiers.ToArray()
            );
    }
    internal static PropertyDeclarationSyntax CreateEndPointField(PropertyModel model)
    {
        return PropertyDeclaration(
                PredefinedType(Token(SyntaxKind.StringKeyword)),
                Identifier(model.Name))
            .AddModifiers(
                Token(SyntaxKind.PublicKeyword),
                Token(SyntaxKind.StaticKeyword))
            .WithExpressionBody(
                ArrowExpressionClause(
                    LiteralExpression(
                        SyntaxKind.StringLiteralExpression,
                        Literal(model.Value ?? string.Empty))))
            .WithSemicolonToken(Token(SyntaxKind.SemicolonToken));
    }
    internal static PropertyDeclarationSyntax CreateMetaData(Meta data)
    {
        var dataInitializer = InitializerExpression(SyntaxKind.CollectionInitializerExpression);

        foreach (var metaData in data.Data)
        {
            var item = ObjectCreationExpression(
                    IdentifierName(nameof(MetaData)))
                .WithArgumentList(ArgumentList())
                .WithInitializer(
                    InitializerExpression(
                        SyntaxKind.ObjectInitializerExpression)
                    .AddExpressions(

                        AssignmentExpression(
                            SyntaxKind.SimpleAssignmentExpression,
                            IdentifierName(nameof(MetaData.Name)),
                            LiteralExpression(
                                SyntaxKind.StringLiteralExpression,
                                Literal(metaData.Name))),

                        AssignmentExpression(
                            SyntaxKind.SimpleAssignmentExpression,
                            IdentifierName(nameof(MetaData.Method)),
                            LiteralExpression(
                                SyntaxKind.StringLiteralExpression,
                                Literal(metaData.Method))),

                        AssignmentExpression(
                            SyntaxKind.SimpleAssignmentExpression,
                            IdentifierName(nameof(MetaData.Path)),
                            LiteralExpression(
                                SyntaxKind.StringLiteralExpression,
                                Literal(metaData.Path))),

                        AssignmentExpression(
                            SyntaxKind.SimpleAssignmentExpression,
                            IdentifierName(nameof(MetaData.Group)),
                            LiteralExpression(
                                SyntaxKind.StringLiteralExpression,
                                Literal(metaData.Group)))
                    ));

            dataInitializer = dataInitializer.AddExpressions(item);
        }

        return PropertyDeclaration(ParseTypeName("List<MetaData>"), nameof(Meta.Data))
                .AddModifiers(Token(SyntaxKind.PublicKeyword))
                .AddAccessorListAccessors(
                    AccessorDeclaration(SyntaxKind.GetAccessorDeclaration)
                        .WithSemicolonToken(Token(SyntaxKind.SemicolonToken)),
                    AccessorDeclaration(SyntaxKind.SetAccessorDeclaration)
                        .WithSemicolonToken(Token(SyntaxKind.SemicolonToken)))
                .WithInitializer(
                    EqualsValueClause(
                        ObjectCreationExpression(
                                ParseTypeName("List<MetaData>"))
                            .WithArgumentList(ArgumentList())
                            .WithInitializer(dataInitializer)))
                .WithSemicolonToken(Token(SyntaxKind.SemicolonToken));
    }
}