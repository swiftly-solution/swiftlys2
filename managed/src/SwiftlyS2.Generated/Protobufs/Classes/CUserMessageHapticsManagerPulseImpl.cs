using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CUserMessageHapticsManagerPulseImpl : NetMessage<CUserMessageHapticsManagerPulse>, CUserMessageHapticsManagerPulse
{
    public CUserMessageHapticsManagerPulseImpl(nint handle, bool isManuallyAllocated) : base(handle, isManuallyAllocated)
    {
    }

    public int HandId
    { get => Accessor.GetInt32(1 /* hand_id */); set => Accessor.SetInt32(1 /* hand_id */, value); }
    public float EffectAmplitude
    { get => Accessor.GetFloat(2 /* effect_amplitude */); set => Accessor.SetFloat(2 /* effect_amplitude */, value); }
    public float EffectFrequency
    { get => Accessor.GetFloat(3 /* effect_frequency */); set => Accessor.SetFloat(3 /* effect_frequency */, value); }
    public float EffectDuration
    { get => Accessor.GetFloat(4 /* effect_duration */); set => Accessor.SetFloat(4 /* effect_duration */, value); }
}