using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Configuration;
using System;
using NamesFunctionApp.Functions.A.Services;

var builder = FunctionsApplication.CreateBuilder(args);

builder.ConfigureFunctionsWebApplication();

builder.Services
    .AddApplicationInsightsTelemetryWorkerService()
    .ConfigureFunctionsApplicationInsights()
    ;

// Register typed HTTP clients for backend services
builder.Services.AddHttpClient<ABackendClient>((sp, client) =>
{
    var config = sp.GetRequiredService<IConfiguration>();
    var url = config["Services:A:BackendURL"];
    if (!string.IsNullOrEmpty(url))
    {
        client.BaseAddress = new Uri(url);
    }
    client.Timeout = TimeSpan.FromSeconds(30);
});

builder.Build().Run();
