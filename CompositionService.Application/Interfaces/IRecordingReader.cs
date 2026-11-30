namespace CompositionService.Application.Interfaces;

public interface IRecordingReader
{
    Task<(IReadOnlyList<RecordingSummary> Recordings, bool IsTruncated)> ListByUserAsync(
        Guid userId, CancellationToken ct);
}