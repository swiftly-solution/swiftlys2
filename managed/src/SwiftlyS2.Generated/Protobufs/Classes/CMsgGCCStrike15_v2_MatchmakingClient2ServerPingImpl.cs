using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgGCCStrike15_v2_MatchmakingClient2ServerPingImpl : TypedProtobuf<CMsgGCCStrike15_v2_MatchmakingClient2ServerPing>, CMsgGCCStrike15_v2_MatchmakingClient2ServerPing
{
    public CMsgGCCStrike15_v2_MatchmakingClient2ServerPingImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    private IProtobufRepeatedFieldSubMessageType<GameServerPing>? _Gameserverpings;
    public IProtobufRepeatedFieldSubMessageType<GameServerPing> Gameserverpings
    { get => _Gameserverpings ??= new ProtobufRepeatedFieldSubMessageType<GameServerPing>(Accessor, 1 /* gameserverpings */); }
    public int OffsetIndex
    { get => Accessor.GetInt32(2 /* offset_index */); set => Accessor.SetInt32(2 /* offset_index */, value); }
    public int FinalBatch
    { get => Accessor.GetInt32(3 /* final_batch */); set => Accessor.SetInt32(3 /* final_batch */, value); }
    private IProtobufRepeatedFieldSubMessageType<DataCenterPing>? _DataCenterPings;
    public IProtobufRepeatedFieldSubMessageType<DataCenterPing> DataCenterPings
    { get => _DataCenterPings ??= new ProtobufRepeatedFieldSubMessageType<DataCenterPing>(Accessor, 4 /* data_center_pings */); }
    public uint MaxPing
    { get => Accessor.GetUInt32(5 /* max_ping */); set => Accessor.SetUInt32(5 /* max_ping */, value); }
    public uint TestToken
    { get => Accessor.GetUInt32(6 /* test_token */); set => Accessor.SetUInt32(6 /* test_token */, value); }
    public byte[] SearchKey
    { get => Accessor.GetBytes(7 /* search_key */); set => Accessor.SetBytes(7 /* search_key */, value); }
    private IProtobufRepeatedFieldSubMessageType<CMsgGCCStrike15_v2_MatchmakingGC2ClientUpdate_Note>? _Notes;
    public IProtobufRepeatedFieldSubMessageType<CMsgGCCStrike15_v2_MatchmakingGC2ClientUpdate_Note> Notes
    { get => _Notes ??= new ProtobufRepeatedFieldSubMessageType<CMsgGCCStrike15_v2_MatchmakingGC2ClientUpdate_Note>(Accessor, 8 /* notes */); }
    public string DebugMessage
    { get => Accessor.GetString(9 /* debug_message */); set => Accessor.SetString(9 /* debug_message */, value); }
}