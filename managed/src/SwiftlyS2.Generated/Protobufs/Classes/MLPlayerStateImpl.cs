using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class MLPlayerStateImpl : TypedProtobuf<MLPlayerState>, MLPlayerState
{
    public MLPlayerStateImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public int AccountId
    { get => Accessor.GetInt32(1 /* account_id */); set => Accessor.SetInt32(1 /* account_id */, value); }
    public int PlayerSlot
    { get => Accessor.GetInt32(2 /* player_slot */); set => Accessor.SetInt32(2 /* player_slot */, value); }
    public int Entindex
    { get => Accessor.GetInt32(3 /* entindex */); set => Accessor.SetInt32(3 /* entindex */, value); }
    public string Name
    { get => Accessor.GetString(4 /* name */); set => Accessor.SetString(4 /* name */, value); }
    public string Clan
    { get => Accessor.GetString(5 /* clan */); set => Accessor.SetString(5 /* clan */, value); }
    public ETeam Team
    { get => (ETeam)Accessor.GetInt32(6 /* team */); set => Accessor.SetInt32(6 /* team */, (int)value); }
    public Vector Abspos
    { get => Accessor.GetVector(7 /* abspos */); set => Accessor.SetVector(7 /* abspos */, value); }
    public QAngle Eyeangle
    { get => Accessor.GetQAngle(8 /* eyeangle */); set => Accessor.SetQAngle(8 /* eyeangle */, value); }
    public Vector EyeangleFwd
    { get => Accessor.GetVector(9 /* eyeangle_fwd */); set => Accessor.SetVector(9 /* eyeangle_fwd */, value); }
    public int Health
    { get => Accessor.GetInt32(10 /* health */); set => Accessor.SetInt32(10 /* health */, value); }
    public int Armor
    { get => Accessor.GetInt32(11 /* armor */); set => Accessor.SetInt32(11 /* armor */, value); }
    public float Flashed
    { get => Accessor.GetFloat(12 /* flashed */); set => Accessor.SetFloat(12 /* flashed */, value); }
    public float Smoked
    { get => Accessor.GetFloat(13 /* smoked */); set => Accessor.SetFloat(13 /* smoked */, value); }
    public int Money
    { get => Accessor.GetInt32(14 /* money */); set => Accessor.SetInt32(14 /* money */, value); }
    public int RoundKills
    { get => Accessor.GetInt32(15 /* round_kills */); set => Accessor.SetInt32(15 /* round_kills */, value); }
    public int RoundKillhs
    { get => Accessor.GetInt32(16 /* round_killhs */); set => Accessor.SetInt32(16 /* round_killhs */, value); }
    public float Burning
    { get => Accessor.GetFloat(17 /* burning */); set => Accessor.SetFloat(17 /* burning */, value); }
    public bool Helmet
    { get => Accessor.GetBool(18 /* helmet */); set => Accessor.SetBool(18 /* helmet */, value); }
    public bool DefuseKit
    { get => Accessor.GetBool(19 /* defuse_kit */); set => Accessor.SetBool(19 /* defuse_kit */, value); }
    private IProtobufRepeatedFieldSubMessageType<MLWeaponState>? _Weapons;
    public IProtobufRepeatedFieldSubMessageType<MLWeaponState> Weapons
    { get => _Weapons ??= new ProtobufRepeatedFieldSubMessageType<MLWeaponState>(Accessor, 20 /* weapons */); }
}