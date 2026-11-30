namespace CompositionService.Infra.Mappers;

[Mapper]
public partial class PatientMapper : MapperBase
{
    public partial RecordingPatient ToModel(RecordingPatientDto dto);
}