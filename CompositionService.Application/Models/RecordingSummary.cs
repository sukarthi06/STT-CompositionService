namespace CompositionService.Application.Models;
// From Recording
public sealed record RecordingSummary(
    Guid RecordingId, DateTime StartedAt, DateTime? StoppedAt,
    string? StoragePath, string? WavPath, string? TranscriptPath, string? DiarizationPath);
