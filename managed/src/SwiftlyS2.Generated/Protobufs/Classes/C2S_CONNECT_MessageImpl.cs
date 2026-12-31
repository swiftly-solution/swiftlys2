using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class C2S_CONNECT_MessageImpl : TypedProtobuf<C2S_CONNECT_Message>, C2S_CONNECT_Message
{
    public C2S_CONNECT_MessageImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public uint HostVersion
    { get => Accessor.GetUInt32(1 /* host_version */); set => Accessor.SetUInt32(1 /* host_version */, value); }
    public uint AuthProtocol
    { get => Accessor.GetUInt32(2 /* auth_protocol */); set => Accessor.SetUInt32(2 /* auth_protocol */, value); }
    public uint ChallengeNumber
    { get => Accessor.GetUInt32(3 /* challenge_number */); set => Accessor.SetUInt32(3 /* challenge_number */, value); }
    public ulong ReservationCookie
    { get => Accessor.GetUInt64(4 /* reservation_cookie */); set => Accessor.SetUInt64(4 /* reservation_cookie */, value); }
    public bool LowViolence
    { get => Accessor.GetBool(5 /* low_violence */); set => Accessor.SetBool(5 /* low_violence */, value); }
    public byte[] EncryptedPassword
    { get => Accessor.GetBytes(6 /* encrypted_password */); set => Accessor.SetBytes(6 /* encrypted_password */, value); }
    private IProtobufRepeatedFieldSubMessageType<CCLCMsg_SplitPlayerConnect>? _Splitplayers;
    public IProtobufRepeatedFieldSubMessageType<CCLCMsg_SplitPlayerConnect> Splitplayers
    { get => _Splitplayers ??= new ProtobufRepeatedFieldSubMessageType<CCLCMsg_SplitPlayerConnect>(Accessor, 7 /* splitplayers */); }
    public byte[] AuthSteam
    { get => Accessor.GetBytes(8 /* auth_steam */); set => Accessor.SetBytes(8 /* auth_steam */, value); }
    public string ChallengeContext
    { get => Accessor.GetString(9 /* challenge_context */); set => Accessor.SetString(9 /* challenge_context */, value); }
    private C2S_CONNECT_SameProcessCheckImpl? _LocalhostSameProcessCheck;
    public C2S_CONNECT_SameProcessCheck LocalhostSameProcessCheck
    { get { var instance = _LocalhostSameProcessCheck ??= new C2S_CONNECT_SameProcessCheckImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 10 /* localhost_same_process_check */)); return instance; } }
}