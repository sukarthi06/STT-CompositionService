using Google.Protobuf.WellKnownTypes;

namespace CompositionService.Infra.Mappers;

public abstract class MapperBase
{
    protected DateTime MapTimestamp(Timestamp ts) => ts.ToDateTime();
    protected DateTime? MapNullableTimestamp(Timestamp? ts) => ts?.ToDateTime();
    protected Guid ParseGuid(string id) => Guid.Parse(id);
}