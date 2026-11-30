namespace CompositionService.Application.Models;
// From Clinical (PHI, never log this record)
public sealed record RecordingPatient(
    Guid RecordingId, string Name, string Mrn, string? Phone, string? Email);