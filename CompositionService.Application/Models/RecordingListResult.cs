namespace CompositionService.Application.Models;
// The composer's output
public sealed record RecordingListResult(
    IReadOnlyList<RecordingListItem> Items, bool IsTruncated, bool PatientDataUnavailable);