using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CPredictionEvent_DiagnosticImpl : TypedProtobuf<CPredictionEvent_Diagnostic>, CPredictionEvent_Diagnostic
{
    public CPredictionEvent_DiagnosticImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public uint Id
    { get => Accessor.GetUInt32(1 /* id */); set => Accessor.SetUInt32(1 /* id */, value); }
    public uint RequestedSync
    { get => Accessor.GetUInt32(2 /* requested_sync */); set => Accessor.SetUInt32(2 /* requested_sync */, value); }
    public uint RequestedPlayerIndex
    { get => Accessor.GetUInt32(3 /* requested_player_index */); set => Accessor.SetUInt32(3 /* requested_player_index */, value); }
    private IProtobufRepeatedFieldValueType<uint>? _ExecutionSync;
    public IProtobufRepeatedFieldValueType<uint> ExecutionSync
    { get => _ExecutionSync ??= new ProtobufRepeatedFieldValueType<uint>(Accessor, 4 /* execution_sync */); }
}