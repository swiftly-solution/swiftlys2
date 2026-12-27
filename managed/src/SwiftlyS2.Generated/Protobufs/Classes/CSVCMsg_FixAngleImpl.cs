using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CSVCMsg_FixAngleImpl : TypedProtobuf<CSVCMsg_FixAngle>, CSVCMsg_FixAngle
{
    public CSVCMsg_FixAngleImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public bool Relative
    { get => Accessor.GetBool(1 /* relative */); set => Accessor.SetBool(1 /* relative */, value); }
    public QAngle Angle
    { get => Accessor.GetQAngle(2 /* angle */); set => Accessor.SetQAngle(2 /* angle */, value); }
}