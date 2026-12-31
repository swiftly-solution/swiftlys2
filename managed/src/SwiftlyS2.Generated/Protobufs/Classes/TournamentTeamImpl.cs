using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class TournamentTeamImpl : TypedProtobuf<TournamentTeam>, TournamentTeam
{
    public TournamentTeamImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public int TeamId
    { get => Accessor.GetInt32(1 /* team_id */); set => Accessor.SetInt32(1 /* team_id */, value); }
    public string TeamTag
    { get => Accessor.GetString(2 /* team_tag */); set => Accessor.SetString(2 /* team_tag */, value); }
    public string TeamFlag
    { get => Accessor.GetString(3 /* team_flag */); set => Accessor.SetString(3 /* team_flag */, value); }
    public string TeamName
    { get => Accessor.GetString(4 /* team_name */); set => Accessor.SetString(4 /* team_name */, value); }
    private IProtobufRepeatedFieldSubMessageType<TournamentPlayer>? _Players;
    public IProtobufRepeatedFieldSubMessageType<TournamentPlayer> Players
    { get => _Players ??= new ProtobufRepeatedFieldSubMessageType<TournamentPlayer>(Accessor, 5 /* players */); }
}