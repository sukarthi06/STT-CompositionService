using CompositionService.Application.Exceptions;
using Microsoft.Extensions.Logging;

namespace CompositionService.Application.Services;

public sealed class RecordingListComposer(
    IRecordingReader recordingReader,
    IPatientLookup patientLookup,
    ILogger<RecordingListComposer> logger) : IRecordingListComposer
{
    public async Task<RecordingListResult> GetForUserAsync(Guid userId, CancellationToken ct)
    {
        var (recordings, isTruncated) = await recordingReader.ListByUserAsync(userId, ct);
        if (recordings.Count == 0)
            return new RecordingListResult([], false, false);

        var ids = recordings.Select(r => r.RecordingId).ToList();
        var patients = new Dictionary<Guid, RecordingPatient>();
        var patientDataUnavailable = false;

        try
        {
            patients = (await patientLookup.GetByRecordingIdsAsync(ids, ct))
                .ToDictionary(p => p.RecordingId);
        }
        catch (PatientLookupUnavailableException ex)
        {
            logger.LogWarning(ex, "Patient lookup unavailable for User:{UserId}, {Count} recordings",
                userId, ids.Count);
            patientDataUnavailable = true;
        }

        // Left join: every recording stays; Patient is null when not linked
        var items = recordings
            .Select(r => new RecordingListItem(r, patients.GetValueOrDefault(r.RecordingId)))
            .ToList();

        return new RecordingListResult(items, isTruncated, patientDataUnavailable);
    }
}