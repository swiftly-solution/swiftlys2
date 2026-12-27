using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CUserMessageDesiredTimescaleImpl : NetMessage<CUserMessageDesiredTimescale>, CUserMessageDesiredTimescale
{
    public CUserMessageDesiredTimescaleImpl(nint handle, bool isManuallyAllocated) : base(handle, isManuallyAllocated)
    {
    }

    public float Desired
    { get => Accessor.GetFloat(1 /* desired */); set => Accessor.SetFloat(1 /* desired */, value); }
    public float Acceleration
    { get => Accessor.GetFloat(2 /* acceleration */); set => Accessor.SetFloat(2 /* acceleration */, value); }
    public float Minblendrate
    { get => Accessor.GetFloat(3 /* minblendrate */); set => Accessor.SetFloat(3 /* minblendrate */, value); }
    public float Blenddeltamultiplier
    { get => Accessor.GetFloat(4 /* blenddeltamultiplier */); set => Accessor.SetFloat(4 /* blenddeltamultiplier */, value); }
}