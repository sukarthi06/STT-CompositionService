namespace CompositionService.Infra.Mappers;

[Mapper]
public partial class RecordingMapper : MapperBase
{
    public partial RecordingSummary ToModel(RecordingSummaryDto dto);
}