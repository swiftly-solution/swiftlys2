using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class VacNetShotImpl : TypedProtobuf<VacNetShot>, VacNetShot
{
    public VacNetShotImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public ulong SteamidPlayer
    { get => Accessor.GetUInt64(1 /* steamid_player */); set => Accessor.SetUInt64(1 /* steamid_player */, value); }
    public int RoundNumber
    { get => Accessor.GetInt32(2 /* round_number */); set => Accessor.SetInt32(2 /* round_number */, value); }
    public int HitType
    { get => Accessor.GetInt32(3 /* hit_type */); set => Accessor.SetInt32(3 /* hit_type */, value); }
    public int WeaponType
    { get => Accessor.GetInt32(4 /* weapon_type */); set => Accessor.SetInt32(4 /* weapon_type */, value); }
    public float DistanceToHurtTarget
    { get => Accessor.GetFloat(5 /* distance_to_hurt_target */); set => Accessor.SetFloat(5 /* distance_to_hurt_target */, value); }
    private IProtobufRepeatedFieldValueType<float>? _DeltaYawWindow;
    public IProtobufRepeatedFieldValueType<float> DeltaYawWindow
    { get => _DeltaYawWindow ??= new ProtobufRepeatedFieldValueType<float>(Accessor, 6 /* delta_yaw_window */); }
    private IProtobufRepeatedFieldValueType<float>? _DeltaPitchWindow;
    public IProtobufRepeatedFieldValueType<float> DeltaPitchWindow
    { get => _DeltaPitchWindow ??= new ProtobufRepeatedFieldValueType<float>(Accessor, 7 /* delta_pitch_window */); }
}