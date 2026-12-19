using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CSubtickMoveStepImpl : TypedProtobuf<CSubtickMoveStep>, CSubtickMoveStep
{
    public CSubtickMoveStepImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public ulong Button
    { get => Accessor.GetUInt64(1 /* button */); set => Accessor.SetUInt64(1 /* button */, value); }
    public bool Pressed
    { get => Accessor.GetBool(2 /* pressed */); set => Accessor.SetBool(2 /* pressed */, value); }
    public float When
    { get => Accessor.GetFloat(3 /* when */); set => Accessor.SetFloat(3 /* when */, value); }
    public float AnalogForwardDelta
    { get => Accessor.GetFloat(4 /* analog_forward_delta */); set => Accessor.SetFloat(4 /* analog_forward_delta */, value); }
    public float AnalogLeftDelta
    { get => Accessor.GetFloat(5 /* analog_left_delta */); set => Accessor.SetFloat(5 /* analog_left_delta */, value); }
    public float PitchDelta
    { get => Accessor.GetFloat(8 /* pitch_delta */); set => Accessor.SetFloat(8 /* pitch_delta */, value); }
    public float YawDelta
    { get => Accessor.GetFloat(9 /* yaw_delta */); set => Accessor.SetFloat(9 /* yaw_delta */, value); }
}