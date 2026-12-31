using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgGCCStrike15_v2_MatchmakingStartImpl : TypedProtobuf<CMsgGCCStrike15_v2_MatchmakingStart>, CMsgGCCStrike15_v2_MatchmakingStart
{
    public CMsgGCCStrike15_v2_MatchmakingStartImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    private IProtobufRepeatedFieldValueType<uint>? _AccountIds;
    public IProtobufRepeatedFieldValueType<uint> AccountIds
    { get => _AccountIds ??= new ProtobufRepeatedFieldValueType<uint>(Accessor, 1 /* account_ids */); }
    public uint GameType
    { get => Accessor.GetUInt32(2 /* game_type */); set => Accessor.SetUInt32(2 /* game_type */, value); }
    public string TicketData
    { get => Accessor.GetString(3 /* ticket_data */); set => Accessor.SetString(3 /* ticket_data */, value); }
    public uint ClientVersion
    { get => Accessor.GetUInt32(4 /* client_version */); set => Accessor.SetUInt32(4 /* client_version */, value); }
    private TournamentMatchSetupImpl? _TournamentMatch;
    public TournamentMatchSetup TournamentMatch
    { get { var instance = _TournamentMatch ??= new TournamentMatchSetupImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 5 /* tournament_match */)); return instance; } }
    public bool PrimeOnly
    { get => Accessor.GetBool(6 /* prime_only */); set => Accessor.SetBool(6 /* prime_only */, value); }
    public uint TvControl
    { get => Accessor.GetUInt32(7 /* tv_control */); set => Accessor.SetUInt32(7 /* tv_control */, value); }
    public ulong LobbyId
    { get => Accessor.GetUInt64(8 /* lobby_id */); set => Accessor.SetUInt64(8 /* lobby_id */, value); }
}