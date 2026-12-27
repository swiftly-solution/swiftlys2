using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgTEDecalImpl : NetMessage<CMsgTEDecal>, CMsgTEDecal
{
    public CMsgTEDecalImpl(nint handle, bool isManuallyAllocated) : base(handle, isManuallyAllocated)
    {
    }

    public Vector Origin
    { get => Accessor.GetVector(1 /* origin */); set => Accessor.SetVector(1 /* origin */, value); }
    public Vector Start
    { get => Accessor.GetVector(2 /* start */); set => Accessor.SetVector(2 /* start */, value); }
    public int Entity
    { get => Accessor.GetInt32(3 /* entity */); set => Accessor.SetInt32(3 /* entity */, value); }
    public uint Hitbox
    { get => Accessor.GetUInt32(4 /* hitbox */); set => Accessor.SetUInt32(4 /* hitbox */, value); }
    public uint Index
    { get => Accessor.GetUInt32(5 /* index */); set => Accessor.SetUInt32(5 /* index */, value); }
}