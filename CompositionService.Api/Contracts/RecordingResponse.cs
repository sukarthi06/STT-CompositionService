namespace CompositionService.Api.Contracts;

public sealed record RecordingListResponse(
    IReadOnlyList<RecordingListItemResponse> Items, bool IsTruncated, bool PatientDataUnavailable);

public sealed record RecordingListItemResponse(RecordingResponse Recording, PatientResponse? Patient);

public sealed record RecordingResponse(
    Guid RecordingId, DateTime StartedAt, DateTime? StoppedAt,
    string? StoragePath, string? WavPath, string? TranscriptPath, string? DiarizationPath);

public sealed record PatientResponse(string Name, string Mrn, string? Phone, string? Email);