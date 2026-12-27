using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CPredictionEvent_TeleportImpl : TypedProtobuf<CPredictionEvent_Teleport>, CPredictionEvent_Teleport
{
    public CPredictionEvent_TeleportImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public Vector Origin
    { get => Accessor.GetVector(1 /* origin */); set => Accessor.SetVector(1 /* origin */, value); }
    public QAngle Angles
    { get => Accessor.GetQAngle(2 /* angles */); set => Accessor.SetQAngle(2 /* angles */, value); }
    public float DropToGroundRange
    { get => Accessor.GetFloat(3 /* drop_to_ground_range */); set => Accessor.SetFloat(3 /* drop_to_ground_range */, value); }
    public Vector Velocity
    { get => Accessor.GetVector(4 /* velocity */); set => Accessor.SetVector(4 /* velocity */, value); }
}