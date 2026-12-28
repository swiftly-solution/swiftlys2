using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CEntityMessageScreenOverlayImpl : TypedProtobuf<CEntityMessageScreenOverlay>, CEntityMessageScreenOverlay
{
    public CEntityMessageScreenOverlayImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public bool StartEffect
    { get => Accessor.GetBool(1 /* start_effect */); set => Accessor.SetBool(1 /* start_effect */, value); }
    private CEntityMsgImpl? _EntityMsg;
    public CEntityMsg EntityMsg
    { get { var instance = _EntityMsg ??= new CEntityMsgImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 2 /* entity_msg */)); return instance; } }
}