using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class C2S_CONNECTION_MessageImpl : TypedProtobuf<C2S_CONNECTION_Message>, C2S_CONNECTION_Message
{
    public C2S_CONNECTION_MessageImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public string AddonName
    { get => Accessor.GetString(1 /* addon_name */); set => Accessor.SetString(1 /* addon_name */, value); }
    private C2S_CONNECT_SameProcessCheckImpl? _LocalhostSameProcessCheck;
    public C2S_CONNECT_SameProcessCheck LocalhostSameProcessCheck
    { get { var instance = _LocalhostSameProcessCheck ??= new C2S_CONNECT_SameProcessCheckImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 2 /* localhost_same_process_check */)); return instance; } }
}