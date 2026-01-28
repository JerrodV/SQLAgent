using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using OlamaBridge;

var builder = Host.CreateApplicationBuilder(args);

builder.Configuration.AddJsonFile("appsettings.json", optional: false, reloadOnChange: false);

builder.Services.AddOlamaBridge(builder.Configuration, ServiceLifetime.Singleton);

using var host = builder.Build();

var ollama = host.Services.GetRequiredService<IOlamaBridge>();

Console.WriteLine("Checking Ollama connection...");
var isConnected = await ollama.IsConnectedAsync();

Console.WriteLine(isConnected
    ? "✓ Connected to Ollama!"
    : "✗ Could not reach Ollama. Is it running?");