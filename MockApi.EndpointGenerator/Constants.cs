namespace MockApi.EndpointGenerator;
internal sealed class Constants
{
    internal sealed class Generation          
    {
        internal sealed class Files
        {
            internal const string Meta= "Meta";
            internal const string RequestPostfix = "Request";
            internal const string ResponsePostfix = "Response";            
            internal const string Postfix = ".g.cs";
        }
        internal const string NameSpace = "MockApi.Core.EndPoints";
        internal const string Interface = "IEndPoint";
        internal const string ResponseBodyClass = "ResponseBody";
        internal const int DefaultResponseStatusCode = 400;
    }
}