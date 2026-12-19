using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class MLWeaponStateImpl : TypedProtobuf<MLWeaponState>, MLWeaponState
{
    public MLWeaponStateImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public int Index
    { get => Accessor.GetInt32(1 /* index */); set => Accessor.SetInt32(1 /* index */, value); }
    public string Name
    { get => Accessor.GetString(2 /* name */); set => Accessor.SetString(2 /* name */, value); }
    public EWeaponType Type
    { get => (EWeaponType)Accessor.GetInt32(3 /* type */); set => Accessor.SetInt32(3 /* type */, (int)value); }
    public int AmmoClip
    { get => Accessor.GetInt32(4 /* ammo_clip */); set => Accessor.SetInt32(4 /* ammo_clip */, value); }
    public int AmmoClipMax
    { get => Accessor.GetInt32(5 /* ammo_clip_max */); set => Accessor.SetInt32(5 /* ammo_clip_max */, value); }
    public int AmmoReserve
    { get => Accessor.GetInt32(6 /* ammo_reserve */); set => Accessor.SetInt32(6 /* ammo_reserve */, value); }
    public string State
    { get => Accessor.GetString(7 /* state */); set => Accessor.SetString(7 /* state */, value); }
    public float RecoilIndex
    { get => Accessor.GetFloat(8 /* recoil_index */); set => Accessor.SetFloat(8 /* recoil_index */, value); }
}