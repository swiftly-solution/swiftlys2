using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CEntityMessagePlayJingleImpl : TypedProtobuf<CEntityMessagePlayJingle>, CEntityMessagePlayJingle
{
    public CEntityMessagePlayJingleImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    private CEntityMsgImpl? _EntityMsg;
    public CEntityMsg EntityMsg
    { get { var instance = _EntityMsg ??= new CEntityMsgImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 1 /* entity_msg */)); return instance; } }
}