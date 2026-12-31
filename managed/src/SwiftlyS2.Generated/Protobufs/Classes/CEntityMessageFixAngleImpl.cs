using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CEntityMessageFixAngleImpl : TypedProtobuf<CEntityMessageFixAngle>, CEntityMessageFixAngle
{
    public CEntityMessageFixAngleImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public bool Relative
    { get => Accessor.GetBool(1 /* relative */); set => Accessor.SetBool(1 /* relative */, value); }
    public QAngle Angle
    { get => Accessor.GetQAngle(2 /* angle */); set => Accessor.SetQAngle(2 /* angle */, value); }
    private CEntityMsgImpl? _EntityMsg;
    public CEntityMsg EntityMsg
    { get { var instance = _EntityMsg ??= new CEntityMsgImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 3 /* entity_msg */)); return instance; } }
}