using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CSVCMsg_BSPDecalImpl : NetMessage<CSVCMsg_BSPDecal>, CSVCMsg_BSPDecal
{
    public CSVCMsg_BSPDecalImpl(nint handle, bool isManuallyAllocated) : base(handle, isManuallyAllocated)
    {
    }

    public Vector Pos
    { get => Accessor.GetVector(1 /* pos */); set => Accessor.SetVector(1 /* pos */, value); }
    public int DecalTextureIndex
    { get => Accessor.GetInt32(2 /* decal_texture_index */); set => Accessor.SetInt32(2 /* decal_texture_index */, value); }
    public int EntityIndex
    { get => Accessor.GetInt32(3 /* entity_index */); set => Accessor.SetInt32(3 /* entity_index */, value); }
    public int ModelIndex
    { get => Accessor.GetInt32(4 /* model_index */); set => Accessor.SetInt32(4 /* model_index */, value); }
    public bool LowPriority
    { get => Accessor.GetBool(5 /* low_priority */); set => Accessor.SetBool(5 /* low_priority */, value); }
}