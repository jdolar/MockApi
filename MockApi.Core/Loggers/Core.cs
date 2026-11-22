using Microsoft.Extensions.Logging;
using System.Net;
namespace MockApi.Core.Loggers;
public static partial class Core
{ 
    [LoggerMessage(
    EventId = 1,
    Level = LogLevel.Error,
    Message = "MockApi.Core Failure"
    )]
    internal static partial void LogFailure(this ILogger logger, Exception ex);

    [LoggerMessage(
    EventId = 2,
    Level = LogLevel.Error,
    Message = "MockApi.Core Failure: {message}"
    )]
    internal static partial void LogError(this ILogger logger,string message, Exception ex);


    [LoggerMessage(
    EventId = 3,
    Level = LogLevel.Debug,
    Message = "=> [{method}] {url} => [RequestCount:{requestCount}]"
    )]
    public static partial void LogApiCall(this ILogger logger, string method, string url, int requestCount);

    [LoggerMessage(
    EventId = 4,
    Level = LogLevel.Information,
    Message = "=> [{method}] {url} => [Ip:{ipAddress}]"
    )]
    public static partial void LogApiCall(this ILogger logger, string method, string url, IPAddress ipAddress);

    [LoggerMessage(
    EventId = 5,
    Level = LogLevel.Information,
    Message = "Mapped: [{method}] {url}"
    )]
    internal static partial void MapApiCall(this ILogger logger, string method, string url);

}