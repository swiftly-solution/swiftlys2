using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgGCCStrike15_v2_MatchListImpl : TypedProtobuf<CMsgGCCStrike15_v2_MatchList>, CMsgGCCStrike15_v2_MatchList
{
    public CMsgGCCStrike15_v2_MatchListImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public uint Msgrequestid
    { get => Accessor.GetUInt32(1 /* msgrequestid */); set => Accessor.SetUInt32(1 /* msgrequestid */, value); }
    public uint Accountid
    { get => Accessor.GetUInt32(2 /* accountid */); set => Accessor.SetUInt32(2 /* accountid */, value); }
    public uint Servertime
    { get => Accessor.GetUInt32(3 /* servertime */); set => Accessor.SetUInt32(3 /* servertime */, value); }
    private IProtobufRepeatedFieldSubMessageType<CDataGCCStrike15_v2_MatchInfo>? _Matches;
    public IProtobufRepeatedFieldSubMessageType<CDataGCCStrike15_v2_MatchInfo> Matches
    { get => _Matches ??= new ProtobufRepeatedFieldSubMessageType<CDataGCCStrike15_v2_MatchInfo>(Accessor, 4 /* matches */); }
    private IProtobufRepeatedFieldSubMessageType<TournamentTeam>? _Streams;
    public IProtobufRepeatedFieldSubMessageType<TournamentTeam> Streams
    { get => _Streams ??= new ProtobufRepeatedFieldSubMessageType<TournamentTeam>(Accessor, 5 /* streams */); }
    private CDataGCCStrike15_v2_TournamentInfoImpl? _Tournamentinfo;
    public CDataGCCStrike15_v2_TournamentInfo Tournamentinfo
    { get { var instance = _Tournamentinfo ??= new CDataGCCStrike15_v2_TournamentInfoImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 6 /* tournamentinfo */)); return instance; } }
}