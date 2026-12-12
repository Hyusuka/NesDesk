using NexDesk.Application;
using NexDesk.Infrastructure;
using Serilog;

var builder = Host.CreateDefaultBuilder(args);

// Configure Serilog
builder.UseSerilog((context, loggerConfiguration) =>
{
    loggerConfiguration
        .ReadFrom.Configuration(context.Configuration)
        .Enrich.FromLogContext()
        .WriteTo.Console();
});

builder.ConfigureServices((context, services) =>
{
    services.AddApplicationServices();
    services.AddInfrastructureServices(context.Configuration);
    
    // Background services will be registered here later (e.g., consumers, cron jobs)
});

var host = builder.Build();
host.Run();
