using Microsoft.Extensions.Options;

namespace OlamaBridge;

public interface IOlamaBridge
{
    Task<bool> IsConnectedAsync(CancellationToken cancellationToken = default);
}

public class Client : IOlamaBridge
{
    private readonly Connector _connector;

    public Client(Connector connector, IOptions<OllamaOptions> options)
    {
        _connector = connector ?? throw new ArgumentNullException(nameof(connector));

        var config = options?.Value ?? throw new ArgumentNullException(nameof(options));

        if (string.IsNullOrWhiteSpace(config.ApiBaseUrl))
            throw new InvalidOperationException(
                $"OlamaBridge configuration is invalid. '{OllamaOptions.SectionName}:ApiBaseUrl' is required.");
    }

    public Task<bool> IsConnectedAsync(CancellationToken cancellationToken = default) =>
        _connector.IsConnectedAsync(cancellationToken);
}
