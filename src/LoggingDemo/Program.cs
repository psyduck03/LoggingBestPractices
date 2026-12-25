using System.Text.Json;
using LoggingDemo;
using Microsoft.Extensions.Compliance.Redaction;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

var builder = Host.CreateApplicationBuilder(new HostApplicationBuilderSettings
{
    Args = args,
    ContentRootPath = AppContext.BaseDirectory
});

// JSON output makes the difference between plain text and structured logs visible.
builder.Logging.ClearProviders();
builder.Logging.AddJsonConsole(options =>
{
    options.IncludeScopes = true;
    options.JsonWriterOptions = new JsonWriterOptions { Indented = true };
});

// Redaction masks classified parameters before any provider sees them.
// Payment has no redactor on purpose: unmapped classifications are erased by default.
builder.Logging.EnableRedaction();
builder.Services.AddRedaction(redaction =>
    redaction.SetRedactor<StarRedactor>(AppData.Personal));

builder.Services.AddSingleton<PaymentGateway>();
builder.Services.AddSingleton<OrderProcessor>();

// Disposing the host flushes the console logger before the app exits.
using (var host = builder.Build())
{
    host.Services.GetRequiredService<OrderProcessor>().Run();
}
