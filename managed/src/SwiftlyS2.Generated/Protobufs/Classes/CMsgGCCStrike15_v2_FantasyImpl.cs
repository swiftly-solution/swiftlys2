using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgGCCStrike15_v2_FantasyImpl : TypedProtobuf<CMsgGCCStrike15_v2_Fantasy>, CMsgGCCStrike15_v2_Fantasy
{
    public CMsgGCCStrike15_v2_FantasyImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public uint EventId
    { get => Accessor.GetUInt32(1 /* event_id */); set => Accessor.SetUInt32(1 /* event_id */, value); }
    private IProtobufRepeatedFieldSubMessageType<CMsgGCCStrike15_v2_Fantasy_FantasyTeam>? _Teams;
    public IProtobufRepeatedFieldSubMessageType<CMsgGCCStrike15_v2_Fantasy_FantasyTeam> Teams
    { get => _Teams ??= new ProtobufRepeatedFieldSubMessageType<CMsgGCCStrike15_v2_Fantasy_FantasyTeam>(Accessor, 2 /* teams */); }
}