namespace CompositionService.Api.Mappers;

[Mapper]
public partial class RecordingListResponseMapper
{
    public partial RecordingListResponse ToResponse(RecordingListResult result);

    // RecordingId already sits on the recording; no need to repeat it under patient
    [MapperIgnoreSource(nameof(RecordingPatient.RecordingId))]
    private partial PatientResponse ToResponse(RecordingPatient patient);
}