namespace CompositionService.Application.Interfaces;

public interface IRecordingListComposer
{
    Task<RecordingListResult> GetForUserAsync(Guid userId, CancellationToken ct);
}