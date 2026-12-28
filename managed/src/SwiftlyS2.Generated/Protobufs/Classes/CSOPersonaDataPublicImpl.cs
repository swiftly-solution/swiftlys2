using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CSOPersonaDataPublicImpl : TypedProtobuf<CSOPersonaDataPublic>, CSOPersonaDataPublic
{
    public CSOPersonaDataPublicImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public int PlayerLevel
    { get => Accessor.GetInt32(1 /* player_level */); set => Accessor.SetInt32(1 /* player_level */, value); }
    private PlayerCommendationInfoImpl? _Commendation;
    public PlayerCommendationInfo Commendation
    { get { var instance = _Commendation ??= new PlayerCommendationInfoImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 2 /* commendation */)); return instance; } }
    public bool ElevatedState
    { get => Accessor.GetBool(3 /* elevated_state */); set => Accessor.SetBool(3 /* elevated_state */, value); }
    public uint XpTrailTimestampRefresh
    { get => Accessor.GetUInt32(4 /* xp_trail_timestamp_refresh */); set => Accessor.SetUInt32(4 /* xp_trail_timestamp_refresh */, value); }
    public uint XpTrailLevel
    { get => Accessor.GetUInt32(5 /* xp_trail_level */); set => Accessor.SetUInt32(5 /* xp_trail_level */, value); }
    public uint ClanId
    { get => Accessor.GetUInt32(6 /* clan_id */); set => Accessor.SetUInt32(6 /* clan_id */, value); }
    public string ClanTag
    { get => Accessor.GetString(7 /* clan_tag */); set => Accessor.SetString(7 /* clan_tag */, value); }
}