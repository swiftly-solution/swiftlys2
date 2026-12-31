using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CDataGCCStrike15_v2_TournamentInfoImpl : TypedProtobuf<CDataGCCStrike15_v2_TournamentInfo>, CDataGCCStrike15_v2_TournamentInfo
{
    public CDataGCCStrike15_v2_TournamentInfoImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    private IProtobufRepeatedFieldSubMessageType<CDataGCCStrike15_v2_TournamentSection>? _Sections;
    public IProtobufRepeatedFieldSubMessageType<CDataGCCStrike15_v2_TournamentSection> Sections
    { get => _Sections ??= new ProtobufRepeatedFieldSubMessageType<CDataGCCStrike15_v2_TournamentSection>(Accessor, 1 /* sections */); }
    private TournamentEventImpl? _TournamentEvent;
    public TournamentEvent TournamentEvent
    { get { var instance = _TournamentEvent ??= new TournamentEventImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 2 /* tournament_event */)); return instance; } }
    private IProtobufRepeatedFieldSubMessageType<TournamentTeam>? _TournamentTeams;
    public IProtobufRepeatedFieldSubMessageType<TournamentTeam> TournamentTeams
    { get => _TournamentTeams ??= new ProtobufRepeatedFieldSubMessageType<TournamentTeam>(Accessor, 3 /* tournament_teams */); }
}