using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CCSPredictionEvent_DamageTagImpl : TypedProtobuf<CCSPredictionEvent_DamageTag>, CCSPredictionEvent_DamageTag
{
    public CCSPredictionEvent_DamageTagImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public float FlinchModSmall
    { get => Accessor.GetFloat(1 /* flinch_mod_small */); set => Accessor.SetFloat(1 /* flinch_mod_small */, value); }
    public float FlinchModLarge
    { get => Accessor.GetFloat(2 /* flinch_mod_large */); set => Accessor.SetFloat(2 /* flinch_mod_large */, value); }
    public float FriendlyFireDamageReductionRatio
    { get => Accessor.GetFloat(3 /* friendly_fire_damage_reduction_ratio */); set => Accessor.SetFloat(3 /* friendly_fire_damage_reduction_ratio */, value); }
}