namespace CompositionService.Application.Interfaces;

public interface IPatientLookup
{
    Task<IReadOnlyList<RecordingPatient>> GetByRecordingIdsAsync(
        IReadOnlyCollection<Guid> recordingIds, CancellationToken ct);
}