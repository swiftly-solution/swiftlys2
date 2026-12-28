using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CCLCMsg_VoiceDataImpl : NetMessage<CCLCMsg_VoiceData>, CCLCMsg_VoiceData
{
    public CCLCMsg_VoiceDataImpl(nint handle, bool isManuallyAllocated) : base(handle, isManuallyAllocated)
    {
    }

    private CMsgVoiceAudioImpl? _Audio;
    public CMsgVoiceAudio Audio
    { get { var instance = _Audio ??= new CMsgVoiceAudioImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 1 /* audio */)); return instance; } }
    public ulong Xuid
    { get => Accessor.GetUInt64(2 /* xuid */); set => Accessor.SetUInt64(2 /* xuid */, value); }
    public uint Tick
    { get => Accessor.GetUInt32(3 /* tick */); set => Accessor.SetUInt32(3 /* tick */, value); }
}