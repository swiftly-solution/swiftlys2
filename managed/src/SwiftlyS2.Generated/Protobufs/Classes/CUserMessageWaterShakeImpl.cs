using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CUserMessageWaterShakeImpl : NetMessage<CUserMessageWaterShake>, CUserMessageWaterShake
{
    public CUserMessageWaterShakeImpl(nint handle, bool isManuallyAllocated) : base(handle, isManuallyAllocated)
    {
    }

    public uint Command
    { get => Accessor.GetUInt32(1 /* command */); set => Accessor.SetUInt32(1 /* command */, value); }
    public float Amplitude
    { get => Accessor.GetFloat(2 /* amplitude */); set => Accessor.SetFloat(2 /* amplitude */, value); }
    public float Frequency
    { get => Accessor.GetFloat(3 /* frequency */); set => Accessor.SetFloat(3 /* frequency */, value); }
    public float Duration
    { get => Accessor.GetFloat(4 /* duration */); set => Accessor.SetFloat(4 /* duration */, value); }
}