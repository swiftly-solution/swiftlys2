using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CEntityMessagePropagateForceImpl : TypedProtobuf<CEntityMessagePropagateForce>, CEntityMessagePropagateForce
{
    public CEntityMessagePropagateForceImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public Vector Impulse
    { get => Accessor.GetVector(1 /* impulse */); set => Accessor.SetVector(1 /* impulse */, value); }
    private CEntityMsgImpl? _EntityMsg;
    public CEntityMsg EntityMsg
    { get { var instance = _EntityMsg ??= new CEntityMsgImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 2 /* entity_msg */)); return instance; } }
}