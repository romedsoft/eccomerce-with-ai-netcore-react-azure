namespace NexaStore.Application.AI;

public sealed record AssistanceMessageDto(string Role, string Content);
public sealed record AssitanceChatRequest(IReadOnlyList<AssistanceMessageDto> Messages);
public sealed record AssistantStatusDto(
    bool Enabled,
    string Provider,
    string Model,
    string Phase);

public interface INexaAssistantService
{
    IAsyncEnumerable<string> StreamResponse(IReadOnlyList<AssistanceMessageDto> messages,
        CancellationToken cancellationToken = default);
}
