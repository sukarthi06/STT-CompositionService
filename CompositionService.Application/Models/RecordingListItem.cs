namespace CompositionService.Application.Models;
// One joined row. Patient is null when the recording isn't linked.
public sealed record RecordingListItem(RecordingSummary Recording, RecordingPatient? Patient);