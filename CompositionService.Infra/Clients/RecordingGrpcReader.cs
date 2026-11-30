namespace CompositionService.Infra.Clients;

public sealed class RecordingGrpcReader(
    RecordingService.RecordingServiceClient client,
    RecordingMapper mapper) : IRecordingReader
{
    public async Task<(IReadOnlyList<RecordingSummary> Recordings, bool IsTruncated)> ListByUserAsync(
        Guid userId, CancellationToken ct)
    {
        var response = await client.ListRecordingsByUserAsync(
            new ListRecordingsByUserRequest { UserId = userId.ToString() }, cancellationToken: ct);

        return (response.Recordings.Select(r => mapper.ToModel(r)).ToList(), response.IsTruncated);
    }
}