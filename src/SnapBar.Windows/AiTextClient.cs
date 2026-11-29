using SnapBar.Core;

namespace SnapBar.Windows;

public sealed class AiTextClient : IAiTextClient, IDisposable
{
    private readonly AiHttpClient http = new();
    private readonly CodexCliTextClient codex = new();

    public Task<AiTextResult> ExecuteAsync(AiProviderProfile profile, string apiKey, string sourceText,
        string instruction, CancellationToken cancellationToken) => profile.Protocol == AiProtocol.CodexCli
        ? codex.ExecuteAsync(profile, sourceText, instruction, cancellationToken)
        : http.ExecuteAsync(profile, apiKey, sourceText, instruction, cancellationToken);

    public void Dispose() => http.Dispose();
}
