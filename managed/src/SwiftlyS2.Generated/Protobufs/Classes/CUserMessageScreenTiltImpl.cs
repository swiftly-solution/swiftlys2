using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CUserMessageScreenTiltImpl : NetMessage<CUserMessageScreenTilt>, CUserMessageScreenTilt
{
    public CUserMessageScreenTiltImpl(nint handle, bool isManuallyAllocated) : base(handle, isManuallyAllocated)
    {
    }

    public uint Command
    { get => Accessor.GetUInt32(1 /* command */); set => Accessor.SetUInt32(1 /* command */, value); }
    public bool EaseInOut
    { get => Accessor.GetBool(2 /* ease_in_out */); set => Accessor.SetBool(2 /* ease_in_out */, value); }
    public Vector Angle
    { get => Accessor.GetVector(3 /* angle */); set => Accessor.SetVector(3 /* angle */, value); }
    public float Duration
    { get => Accessor.GetFloat(4 /* duration */); set => Accessor.SetFloat(4 /* duration */, value); }
    public float Time
    { get => Accessor.GetFloat(5 /* time */); set => Accessor.SetFloat(5 /* time */, value); }
}