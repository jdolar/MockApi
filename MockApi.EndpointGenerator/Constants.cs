namespace MockApi.EndpointGenerator;
internal sealed class Constants
{
    internal sealed class Generation          
    {
        internal sealed class Files
        {  
            internal const string Postfix = ".g.cs";
        }
        internal const string NameSpace = "MockApi.Core.EndPoints";
        internal const string GeneratedNameSpace = "MockApi.Core.EndPoints.Generated";
        internal const string Interface = "IEndPoint";
        internal const string MetaClass = "Meta";
        internal const string RequestClass = "Request";
        internal const string ResponseClass = "Response";
        internal const string ResponseBodyClass = "ResponseBody";
        internal const int DefaultResponseStatusCode = 400;
    }
}