namespace MockApi.EndpointGenerator;
internal sealed class Constants
{
    internal const string Interface = "IEndPoint";
    internal sealed class Generation          
    {
        internal sealed class Files
        {     
            internal const string Postfix = ".g.cs";
        }
        internal sealed class Request
        {
            internal const string Postfix = "Request";
        }
        internal sealed class Response
        {
            internal const string Postfix = "Response";
            internal const string BodyClass = "ResponseBody";
            internal const int DefaultStatusCode = 400;
        }        
        internal const string NameSpace = "MockApi.Core.EndPoints";       
    }
}