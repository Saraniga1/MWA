using Api;
using Api.Configurations;

using Application;

using Infrastructure;

using Serilog;

try
{
    var builder = WebApplication.CreateBuilder(args);

    builder.Services
        .AddApi(builder.Configuration, builder.Environment)
        .AddApplication()
        .AddInfrastructure();

    var app = builder.Build();

    app.UseApi();

    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application terminated unexpectedly");
    throw;
}
finally
{
    Log.CloseAndFlush();
}
