using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgServerPeerImpl : TypedProtobuf<CMsgServerPeer>, CMsgServerPeer
{
    public CMsgServerPeerImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public int PlayerSlot
    { get => Accessor.GetInt32(1 /* player_slot */); set => Accessor.SetInt32(1 /* player_slot */, value); }
    public ulong Steamid
    { get => Accessor.GetUInt64(2 /* steamid */); set => Accessor.SetUInt64(2 /* steamid */, value); }
    private CMsgIPCAddressImpl? _Ipc;
    public CMsgIPCAddress Ipc
    { get { var instance = _Ipc ??= new CMsgIPCAddressImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 3 /* ipc */)); return instance; } }
    public bool TheyHearYou
    { get => Accessor.GetBool(4 /* they_hear_you */); set => Accessor.SetBool(4 /* they_hear_you */, value); }
    public bool YouHearThem
    { get => Accessor.GetBool(5 /* you_hear_them */); set => Accessor.SetBool(5 /* you_hear_them */, value); }
    public bool IsListenserverHost
    { get => Accessor.GetBool(6 /* is_listenserver_host */); set => Accessor.SetBool(6 /* is_listenserver_host */, value); }
}