using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CCSPredictionEvent_PlayerTeleportImpl : TypedProtobuf<CCSPredictionEvent_PlayerTeleport>, CCSPredictionEvent_PlayerTeleport
{
    public CCSPredictionEvent_PlayerTeleportImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public bool Relative
    { get => Accessor.GetBool(1 /* relative */); set => Accessor.SetBool(1 /* relative */, value); }
    public Vector Origin
    { get => Accessor.GetVector(2 /* origin */); set => Accessor.SetVector(2 /* origin */, value); }
    public QAngle Angles
    { get => Accessor.GetQAngle(3 /* angles */); set => Accessor.SetQAngle(3 /* angles */, value); }
    public Vector Velocity
    { get => Accessor.GetVector(4 /* velocity */); set => Accessor.SetVector(4 /* velocity */, value); }
}