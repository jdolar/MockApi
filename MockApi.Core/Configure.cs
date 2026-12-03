using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Swashbuckle.AspNetCore.Swagger;
namespace MockApi.Core;
public static class Configure
{/*
   return Host.CreateDefaultBuilder(args)
                   .ConfigureAppConfiguration((context, config) =>
                   {
                       config.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
                   })
                   .ConfigureLogging(logging =>
                   {
                       logging.ClearProviders();
                       logging.AddConsole();
                       logging.AddSimpleConsole(options =>
                       {
                           options.SingleLine = true;
                           options.TimestampFormat = "[HH:mm:ss] ";
                       });

                   })

  */
    private static bool _swaggerEnabled;
    public static void AddConsoleLogging(WebApplicationBuilder builder)
    {
        if (!builder.Environment.IsDevelopment()) return;

        builder.Services.AddLogging(builder =>
        {
            builder.ClearProviders();
            builder.AddConsole();
            //builder.SetMinimumLevel(LogLevel.Debug);
            builder.AddSimpleConsole(options =>
            {
                options.SingleLine = true;
                options.TimestampFormat = "[HH:mm:ss] ";
            });
        });
    }
    #region Swagger
    public static void ConfigureSwagger(WebApplicationBuilder builder)
    {
        if (!builder.Environment.IsDevelopment()) return;

        try
        {
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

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
    #endregion
}
