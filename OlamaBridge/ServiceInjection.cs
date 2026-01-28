using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace OlamaBridge;

public static class ServiceInjection
{
    public static IServiceCollection AddOlamaBridge(
        this IServiceCollection services,
        IConfiguration configuration,
        ServiceLifetime lifetime = ServiceLifetime.Scoped)
    {
        var section = configuration.GetSection(OllamaOptions.SectionName);

        if (!section.Exists())
        {
            throw new InvalidOperationException(
                $"OlamaBridge configuration section '{OllamaOptions.SectionName}' is missing from configuration.");
        }

        services.Configure<OllamaOptions>(section);

        services.AddHttpClient<Connector>((sp, client) =>
        {
            var options = sp.GetRequiredService<IOptions<OllamaOptions>>().Value;
            client.BaseAddress = new Uri(options.ApiBaseUrl);
        });

        services.Add(new ServiceDescriptor(typeof(IOlamaBridge), typeof(Client), lifetime));

        return services;
    }
}
