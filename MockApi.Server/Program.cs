using MockApi.Core;

var builder = WebApplication.CreateBuilder(args);
builder.Configuration.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
Configure.AddConsoleLogging(builder);
Configure.ConfigureSwagger(builder);

builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
app.UseHttpsRedirection();
app.UseForwardedHeaders();
app.Use(async (context, next) =>
{   
    MockApi.Core.Loggers.Core.LogApiCall(app.Logger, context.Request.Method, context.Request.Path, context.Connection.RemoteIpAddress!);
    await next();
});


//MockApi.Core.EndPoints.Generated.MapAll(app);

Configure.StartSwagger(app);

app.Run();
