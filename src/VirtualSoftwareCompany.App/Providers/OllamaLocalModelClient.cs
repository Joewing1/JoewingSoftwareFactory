using System.Text.Json;
using System.Text.Json.Serialization;

namespace VirtualSoftwareCompany.App.Providers;

/// <summary>
/// Passive HTTP client for checking a local Ollama instance without requiring it at startup.
/// </summary>
public sealed class OllamaLocalModelClient(HttpClient httpClient, IConfiguration configuration) : ILocalModelClient
{
    private const string DefaultEndpoint = "http://localhost:11434";

    public async Task<LocalModelProviderStatus> CheckStatusAsync(CancellationToken cancellationToken = default)
    {
        var endpoint = configuration["LocalModels:OllamaEndpoint"]?.TrimEnd('/') ?? DefaultEndpoint;
        var url = $"{endpoint}/api/tags";

        try
        {
            using var cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            cts.CancelAfter(TimeSpan.FromSeconds(2));

            using var response = await httpClient.GetAsync(url, cts.Token);
            if (!response.IsSuccessStatusCode)
            {
                return new LocalModelProviderStatus(
                    "Ollama",
                    endpoint,
                    false,
                    [],
                    $"HTTP {(int)response.StatusCode}");
            }

            await using var stream = await response.Content.ReadAsStreamAsync(cts.Token);
            var payload = await JsonSerializer.DeserializeAsync<OllamaTagsResponse>(stream, cancellationToken: cts.Token);
            var models = payload?.Models?
                .Select(m => m.Name)
                .Where(n => !string.IsNullOrWhiteSpace(n))
                .ToList() ?? [];

            return new LocalModelProviderStatus("Ollama", endpoint, true, models);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
        {
            return new LocalModelProviderStatus(
                "Ollama",
                endpoint,
                false,
                [],
                "No s'ha detectat cap instància d'Ollama activa.");
        }
    }

    private sealed class OllamaTagsResponse
    {
        [JsonPropertyName("models")]
        public List<OllamaModelItem>? Models { get; set; }
    }

    private sealed class OllamaModelItem
    {
        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;
    }
}
