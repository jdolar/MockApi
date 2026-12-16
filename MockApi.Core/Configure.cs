using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Swashbuckle.AspNetCore.Swagger;
namespace MockApi.Core;
public static class Configure
{
    private static bool _swaggerEnabled;
    public static void AddConsoleLogging(WebApplicationBuilder builder)
    {
        if (!builder.Environment.IsDevelopment()) return;

        builder.Services.AddLogging(builder =>
        {
            builder.ClearProviders();
            builder.AddConsole();
            builder.AddSimpleConsole(options =>
            {
                options.SingleLine = true;
                options.TimestampFormat = "[HH:mm:ss] ";
            });
        });
    }
    public static void ConfigureSwagger(WebApplicationBuilder builder)
    {
        if (!builder.Environment.IsDevelopment()) return;

        try
        {
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(options =>
            {
                options.CustomSchemaIds(type => type.FullName!.Replace("+", "."));
            });

            ServiceDescriptor? swaggerService = builder.Services.FirstOrDefault(service => service.ServiceType == typeof(ISwaggerProvider));
            _swaggerEnabled = swaggerService != null;
        }
        catch (Exception ex)
        {
            var loggerFactory = builder.Services
                                .BuildServiceProvider()
                                .GetRequiredService<ILoggerFactory>();

            var logger = loggerFactory.CreateLogger("ConfigureSwagger");

            Loggers.Core.LogFailure(logger, ex);
        }
    }
    public static void StartSwagger(WebApplication app)
    {
        if (!app.Environment.IsDevelopment() || !_swaggerEnabled) return;

        try
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }
        catch (Exception ex)
        {
            Loggers.Core.LogFailure(app.Logger, ex);
        }
    }
}
