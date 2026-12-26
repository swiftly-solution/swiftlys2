using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgTEExplosionImpl : NetMessage<CMsgTEExplosion>, CMsgTEExplosion
{
    public CMsgTEExplosionImpl(nint handle, bool isManuallyAllocated) : base(handle, isManuallyAllocated)
    {
    }

    public Vector Origin
    { get => Accessor.GetVector(1 /* origin */); set => Accessor.SetVector(1 /* origin */, value); }
    public uint Flags
    { get => Accessor.GetUInt32(3 /* flags */); set => Accessor.SetUInt32(3 /* flags */, value); }
    public Vector Normal
    { get => Accessor.GetVector(4 /* normal */); set => Accessor.SetVector(4 /* normal */, value); }
    public uint Radius
    { get => Accessor.GetUInt32(6 /* radius */); set => Accessor.SetUInt32(6 /* radius */, value); }
    public uint Magnitude
    { get => Accessor.GetUInt32(7 /* magnitude */); set => Accessor.SetUInt32(7 /* magnitude */, value); }
    public bool AffectRagdolls
    { get => Accessor.GetBool(9 /* affect_ragdolls */); set => Accessor.SetBool(9 /* affect_ragdolls */, value); }
    public string SoundName
    { get => Accessor.GetString(10 /* sound_name */); set => Accessor.SetString(10 /* sound_name */, value); }
    public uint ExplosionType
    { get => Accessor.GetUInt32(11 /* explosion_type */); set => Accessor.SetUInt32(11 /* explosion_type */, value); }
    public uint ExplosionTypeName
    { get => Accessor.GetUInt32(15 /* explosion_type_name */); set => Accessor.SetUInt32(15 /* explosion_type_name */, value); }
    public bool CreateDebris
    { get => Accessor.GetBool(12 /* create_debris */); set => Accessor.SetBool(12 /* create_debris */, value); }
    public Vector DebrisOrigin
    { get => Accessor.GetVector(13 /* debris_origin */); set => Accessor.SetVector(13 /* debris_origin */, value); }
    public uint DebrisSurfaceprop
    { get => Accessor.GetUInt32(14 /* debris_surfaceprop */); set => Accessor.SetUInt32(14 /* debris_surfaceprop */, value); }
}