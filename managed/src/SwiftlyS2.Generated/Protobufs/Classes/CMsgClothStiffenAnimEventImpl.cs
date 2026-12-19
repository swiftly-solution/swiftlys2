using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgClothStiffenAnimEventImpl : NetMessage<CMsgClothStiffenAnimEvent>, CMsgClothStiffenAnimEvent
{
    public CMsgClothStiffenAnimEventImpl(nint handle, bool isManuallyAllocated) : base(handle, isManuallyAllocated)
    {
    }

    public int SourceEntityIndex
    { get => Accessor.GetInt32(1 /* source_entity_index */); set => Accessor.SetInt32(1 /* source_entity_index */, value); }
    public int VertexSetHash
    { get => Accessor.GetInt32(2 /* vertex_set_hash */); set => Accessor.SetInt32(2 /* vertex_set_hash */, value); }
    public float Intensity
    { get => Accessor.GetFloat(3 /* intensity */); set => Accessor.SetFloat(3 /* intensity */, value); }
    public float Length
    { get => Accessor.GetFloat(4 /* length */); set => Accessor.SetFloat(4 /* length */, value); }
    public float SpeedIn
    { get => Accessor.GetFloat(5 /* speed_in */); set => Accessor.SetFloat(5 /* speed_in */, value); }
    public float SpeedOut
    { get => Accessor.GetFloat(6 /* speed_out */); set => Accessor.SetFloat(6 /* speed_out */, value); }
}