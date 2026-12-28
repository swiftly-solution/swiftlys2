using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgTEFireBulletsImpl : NetMessage<CMsgTEFireBullets>, CMsgTEFireBullets
{
    public CMsgTEFireBulletsImpl(nint handle, bool isManuallyAllocated) : base(handle, isManuallyAllocated)
    {
    }

    public Vector Origin
    { get => Accessor.GetVector(1 /* origin */); set => Accessor.SetVector(1 /* origin */, value); }
    public QAngle Angles
    { get => Accessor.GetQAngle(2 /* angles */); set => Accessor.SetQAngle(2 /* angles */, value); }
    public uint WeaponId
    { get => Accessor.GetUInt32(3 /* weapon_id */); set => Accessor.SetUInt32(3 /* weapon_id */, value); }
    public uint Mode
    { get => Accessor.GetUInt32(4 /* mode */); set => Accessor.SetUInt32(4 /* mode */, value); }
    public uint Seed
    { get => Accessor.GetUInt32(5 /* seed */); set => Accessor.SetUInt32(5 /* seed */, value); }
    public uint Player
    { get => Accessor.GetUInt32(6 /* player */); set => Accessor.SetUInt32(6 /* player */, value); }
    public float Inaccuracy
    { get => Accessor.GetFloat(7 /* inaccuracy */); set => Accessor.SetFloat(7 /* inaccuracy */, value); }
    public float RecoilIndex
    { get => Accessor.GetFloat(8 /* recoil_index */); set => Accessor.SetFloat(8 /* recoil_index */, value); }
    public float Spread
    { get => Accessor.GetFloat(9 /* spread */); set => Accessor.SetFloat(9 /* spread */, value); }
    public int SoundType
    { get => Accessor.GetInt32(10 /* sound_type */); set => Accessor.SetInt32(10 /* sound_type */, value); }
    public uint ItemDefIndex
    { get => Accessor.GetUInt32(11 /* item_def_index */); set => Accessor.SetUInt32(11 /* item_def_index */, value); }
    public uint SoundDspEffect
    { get => Accessor.GetUInt32(12 /* sound_dsp_effect */); set => Accessor.SetUInt32(12 /* sound_dsp_effect */, value); }
    public Vector EntOrigin
    { get => Accessor.GetVector(13 /* ent_origin */); set => Accessor.SetVector(13 /* ent_origin */, value); }
    public uint NumBulletsRemaining
    { get => Accessor.GetUInt32(14 /* num_bullets_remaining */); set => Accessor.SetUInt32(14 /* num_bullets_remaining */, value); }
    public uint AttackType
    { get => Accessor.GetUInt32(15 /* attack_type */); set => Accessor.SetUInt32(15 /* attack_type */, value); }
    public bool PlayerInair
    { get => Accessor.GetBool(17 /* player_inair */); set => Accessor.SetBool(17 /* player_inair */, value); }
    public bool PlayerScoped
    { get => Accessor.GetBool(18 /* player_scoped */); set => Accessor.SetBool(18 /* player_scoped */, value); }
    public int Tick
    { get => Accessor.GetInt32(19 /* tick */); set => Accessor.SetInt32(19 /* tick */, value); }
    private CMsgTEFireBullets_ExtraImpl? _Extra;
    public CMsgTEFireBullets_Extra Extra
    { get { var instance = _Extra ??= new CMsgTEFireBullets_ExtraImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 16 /* extra */)); return instance; } }
}