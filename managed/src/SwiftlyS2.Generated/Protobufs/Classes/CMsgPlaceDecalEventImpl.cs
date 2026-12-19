using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgPlaceDecalEventImpl : NetMessage<CMsgPlaceDecalEvent>, CMsgPlaceDecalEvent
{
    public CMsgPlaceDecalEventImpl(nint handle, bool isManuallyAllocated) : base(handle, isManuallyAllocated)
    {
    }

    public Vector Position
    { get => Accessor.GetVector(1 /* position */); set => Accessor.SetVector(1 /* position */, value); }
    public Vector Normal
    { get => Accessor.GetVector(2 /* normal */); set => Accessor.SetVector(2 /* normal */, value); }
    public Vector Saxis
    { get => Accessor.GetVector(3 /* saxis */); set => Accessor.SetVector(3 /* saxis */, value); }
    public int Boneindex
    { get => Accessor.GetInt32(4 /* boneindex */); set => Accessor.SetInt32(4 /* boneindex */, value); }
    public int Triangleindex
    { get => Accessor.GetInt32(13 /* triangleindex */); set => Accessor.SetInt32(13 /* triangleindex */, value); }
    public uint Flags
    { get => Accessor.GetUInt32(5 /* flags */); set => Accessor.SetUInt32(5 /* flags */, value); }
    public uint Color
    { get => Accessor.GetUInt32(6 /* color */); set => Accessor.SetUInt32(6 /* color */, value); }
    public int RandomSeed
    { get => Accessor.GetInt32(7 /* random_seed */); set => Accessor.SetInt32(7 /* random_seed */, value); }
    public uint DecalGroupName
    { get => Accessor.GetUInt32(8 /* decal_group_name */); set => Accessor.SetUInt32(8 /* decal_group_name */, value); }
    public float SizeOverride
    { get => Accessor.GetFloat(9 /* size_override */); set => Accessor.SetFloat(9 /* size_override */, value); }
    public uint Entityhandle
    { get => Accessor.GetUInt32(10 /* entityhandle */); set => Accessor.SetUInt32(10 /* entityhandle */, value); }
    public ulong MaterialId
    { get => Accessor.GetUInt64(11 /* material_id */); set => Accessor.SetUInt64(11 /* material_id */, value); }
    public uint SequenceName
    { get => Accessor.GetUInt32(12 /* sequence_name */); set => Accessor.SetUInt32(12 /* sequence_name */, value); }
    public Vector PositionObjectspace
    { get => Accessor.GetVector(14 /* position_objectspace */); set => Accessor.SetVector(14 /* position_objectspace */, value); }
    public Vector NormalObjectspace
    { get => Accessor.GetVector(15 /* normal_objectspace */); set => Accessor.SetVector(15 /* normal_objectspace */, value); }
}