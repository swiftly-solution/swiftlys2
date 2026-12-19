using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CSource2Metrics_FetchMapData_Response_MapDataImpl : TypedProtobuf<CSource2Metrics_FetchMapData_Response_MapData>, CSource2Metrics_FetchMapData_Response_MapData
{
    public CSource2Metrics_FetchMapData_Response_MapDataImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public string Name
    { get => Accessor.GetString(1 /* name */); set => Accessor.SetString(1 /* name */, value); }
    public string Type
    { get => Accessor.GetString(2 /* type */); set => Accessor.SetString(2 /* type */, value); }
    public string Data
    { get => Accessor.GetString(3 /* data */); set => Accessor.SetString(3 /* data */, value); }
}