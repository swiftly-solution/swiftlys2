using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CUserMessageHapticsManagerEffectImpl : NetMessage<CUserMessageHapticsManagerEffect>, CUserMessageHapticsManagerEffect
{
    public CUserMessageHapticsManagerEffectImpl(nint handle, bool isManuallyAllocated) : base(handle, isManuallyAllocated)
    {
    }

    public int HandId
    { get => Accessor.GetInt32(1 /* hand_id */); set => Accessor.SetInt32(1 /* hand_id */, value); }
    public uint EffectNameHashCode
    { get => Accessor.GetUInt32(2 /* effect_name_hash_code */); set => Accessor.SetUInt32(2 /* effect_name_hash_code */, value); }
    public float EffectScale
    { get => Accessor.GetFloat(3 /* effect_scale */); set => Accessor.SetFloat(3 /* effect_scale */, value); }
}