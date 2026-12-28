using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CDataGCCStrike15_v2_MatchInfoImpl : TypedProtobuf<CDataGCCStrike15_v2_MatchInfo>, CDataGCCStrike15_v2_MatchInfo
{
    public CDataGCCStrike15_v2_MatchInfoImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public ulong Matchid
    { get => Accessor.GetUInt64(1 /* matchid */); set => Accessor.SetUInt64(1 /* matchid */, value); }
    public uint Matchtime
    { get => Accessor.GetUInt32(2 /* matchtime */); set => Accessor.SetUInt32(2 /* matchtime */, value); }
    private WatchableMatchInfoImpl? _Watchablematchinfo;
    public WatchableMatchInfo Watchablematchinfo
    { get { var instance = _Watchablematchinfo ??= new WatchableMatchInfoImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 3 /* watchablematchinfo */)); return instance; } }
    private CMsgGCCStrike15_v2_MatchmakingServerRoundStatsImpl? _RoundstatsLegacy;
    public CMsgGCCStrike15_v2_MatchmakingServerRoundStats RoundstatsLegacy
    { get { var instance = _RoundstatsLegacy ??= new CMsgGCCStrike15_v2_MatchmakingServerRoundStatsImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 4 /* roundstats_legacy */)); return instance; } }
    private IProtobufRepeatedFieldSubMessageType<CMsgGCCStrike15_v2_MatchmakingServerRoundStats>? _Roundstatsall;
    public IProtobufRepeatedFieldSubMessageType<CMsgGCCStrike15_v2_MatchmakingServerRoundStats> Roundstatsall
    { get => _Roundstatsall ??= new ProtobufRepeatedFieldSubMessageType<CMsgGCCStrike15_v2_MatchmakingServerRoundStats>(Accessor, 5 /* roundstatsall */); }
}