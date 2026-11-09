namespace KostFinder.Application.Common.Models;

public record ErrorResponse(
    string Message,
    IReadOnlyList<string>? Errors = null
)
{
    public IReadOnlyList<string> Errors { get; init; } = Errors ?? [];
}