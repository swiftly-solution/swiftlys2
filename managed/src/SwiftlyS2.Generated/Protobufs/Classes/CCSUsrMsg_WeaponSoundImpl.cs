using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CCSUsrMsg_WeaponSoundImpl : NetMessage<CCSUsrMsg_WeaponSound>, CCSUsrMsg_WeaponSound
{
    public CCSUsrMsg_WeaponSoundImpl(nint handle, bool isManuallyAllocated) : base(handle, isManuallyAllocated)
    {
    }

    public int Entidx
    { get => Accessor.GetInt32(1 /* entidx */); set => Accessor.SetInt32(1 /* entidx */, value); }
    public float OriginX
    { get => Accessor.GetFloat(2 /* origin_x */); set => Accessor.SetFloat(2 /* origin_x */, value); }
    public float OriginY
    { get => Accessor.GetFloat(3 /* origin_y */); set => Accessor.SetFloat(3 /* origin_y */, value); }
    public float OriginZ
    { get => Accessor.GetFloat(4 /* origin_z */); set => Accessor.SetFloat(4 /* origin_z */, value); }
    public string Sound
    { get => Accessor.GetString(5 /* sound */); set => Accessor.SetString(5 /* sound */, value); }
    public float GameTimestamp
    { get => Accessor.GetFloat(6 /* game_timestamp */); set => Accessor.SetFloat(6 /* game_timestamp */, value); }
    public uint SourceSoundscapeid
    { get => Accessor.GetUInt32(7 /* source_soundscapeid */); set => Accessor.SetUInt32(7 /* source_soundscapeid */, value); }
}