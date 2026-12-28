using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class MLTickImpl : TypedProtobuf<MLTick>, MLTick
{
    public MLTickImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public int TickCount
    { get => Accessor.GetInt32(1 /* tick_count */); set => Accessor.SetInt32(1 /* tick_count */, value); }
    private MLGameStateImpl? _State;
    public MLGameState State
    { get { var instance = _State ??= new MLGameStateImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 2 /* state */)); return instance; } }
    private IProtobufRepeatedFieldSubMessageType<MLEvent>? _Events;
    public IProtobufRepeatedFieldSubMessageType<MLEvent> Events
    { get => _Events ??= new ProtobufRepeatedFieldSubMessageType<MLEvent>(Accessor, 3 /* events */); }
}