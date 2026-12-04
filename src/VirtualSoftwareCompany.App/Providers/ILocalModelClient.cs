namespace VirtualSoftwareCompany.App.Providers;

public sealed record LocalModelProviderStatus(
    string ProviderName,
    string Endpoint,
    bool IsAvailable,
    IReadOnlyList<string> AvailableModels,
    string? ErrorMessage = null);

/// <summary>
/// Contract for inspecting and interacting with a local LLM provider (e.g., Ollama).
/// </summary>
public interface ILocalModelClient
{
    Task<LocalModelProviderStatus> CheckStatusAsync(CancellationToken cancellationToken = default);
}
