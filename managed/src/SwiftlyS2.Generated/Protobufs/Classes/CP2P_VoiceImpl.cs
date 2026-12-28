using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CP2P_VoiceImpl : TypedProtobuf<CP2P_Voice>, CP2P_Voice
{
    public CP2P_VoiceImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    private CMsgVoiceAudioImpl? _Audio;
    public CMsgVoiceAudio Audio
    { get { var instance = _Audio ??= new CMsgVoiceAudioImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 1 /* audio */)); return instance; } }
    public uint BroadcastGroup
    { get => Accessor.GetUInt32(2 /* broadcast_group */); set => Accessor.SetUInt32(2 /* broadcast_group */, value); }
}