using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgClothEffectAnimEventImpl : NetMessage<CMsgClothEffectAnimEvent>, CMsgClothEffectAnimEvent
{
    public CMsgClothEffectAnimEventImpl(nint handle, bool isManuallyAllocated) : base(handle, isManuallyAllocated)
    {
    }

    public int SourceEntityIndex
    { get => Accessor.GetInt32(1 /* source_entity_index */); set => Accessor.SetInt32(1 /* source_entity_index */, value); }
    public int EffectNameHash
    { get => Accessor.GetInt32(2 /* effect_name_hash */); set => Accessor.SetInt32(2 /* effect_name_hash */, value); }
    public int Operation
    { get => Accessor.GetInt32(3 /* operation */); set => Accessor.SetInt32(3 /* operation */, value); }
    public int Flags
    { get => Accessor.GetInt32(4 /* flags */); set => Accessor.SetInt32(4 /* flags */, value); }
    public string Tags
    { get => Accessor.GetString(5 /* tags */); set => Accessor.SetString(5 /* tags */, value); }
    public Vector Pte
    { get => Accessor.GetVector(6 /* pte */); set => Accessor.SetVector(6 /* pte */, value); }
}