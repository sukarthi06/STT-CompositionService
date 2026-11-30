namespace CompositionService.Infra.Clients;

public sealed class ClinicalGrpcPatientLookup(
    Patients.PatientsClient client,
    PatientMapper mapper) : IPatientLookup
{
    public async Task<IReadOnlyList<RecordingPatient>> GetByRecordingIdsAsync(
        IReadOnlyCollection<Guid> recordingIds, CancellationToken ct)
    {
        var request = new GetPatientsByRecordingIdsRequest();
        request.RecordingIds.AddRange(recordingIds.Select(id => id.ToString()));

        try
        {
            var response = await client.GetPatientsByRecordingIdsAsync(request, cancellationToken: ct);
            return response.Patients.Select(p => mapper.ToModel(p)).ToList();
        }
        catch (RpcException ex) when (ex.StatusCode is StatusCode.Unavailable
                                          or StatusCode.DeadlineExceeded
                                          or StatusCode.Internal)
        {
            throw new PatientLookupUnavailableException(ex);
        }
    }
}