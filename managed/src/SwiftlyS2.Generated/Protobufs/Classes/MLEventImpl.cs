using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class MLEventImpl : TypedProtobuf<MLEvent>, MLEvent
{
    public MLEventImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public string EventName
    { get => Accessor.GetString(1 /* event_name */); set => Accessor.SetString(1 /* event_name */, value); }
    private IProtobufRepeatedFieldSubMessageType<MLDict>? _Data;
    public IProtobufRepeatedFieldSubMessageType<MLDict> Data
    { get => _Data ??= new ProtobufRepeatedFieldSubMessageType<MLDict>(Accessor, 2 /* data */); }
}