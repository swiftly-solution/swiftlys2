using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CSVCMsg_VoiceDataImpl : NetMessage<CSVCMsg_VoiceData>, CSVCMsg_VoiceData
{
    public CSVCMsg_VoiceDataImpl(nint handle, bool isManuallyAllocated) : base(handle, isManuallyAllocated)
    {
    }

    private CMsgVoiceAudioImpl? _Audio;
    public CMsgVoiceAudio Audio
    { get { var instance = _Audio ??= new CMsgVoiceAudioImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 1 /* audio */)); return instance; } }
    public int ClientDeprecated
    { get => Accessor.GetInt32(2 /* client_deprecated */); set => Accessor.SetInt32(2 /* client_deprecated */, value); }
    public bool Proximity
    { get => Accessor.GetBool(3 /* proximity */); set => Accessor.SetBool(3 /* proximity */, value); }
    public ulong Xuid
    { get => Accessor.GetUInt64(4 /* xuid */); set => Accessor.SetUInt64(4 /* xuid */, value); }
    public int AudibleMask
    { get => Accessor.GetInt32(5 /* audible_mask */); set => Accessor.SetInt32(5 /* audible_mask */, value); }
    public uint Tick
    { get => Accessor.GetUInt32(6 /* tick */); set => Accessor.SetUInt32(6 /* tick */, value); }
    public int Passthrough
    { get => Accessor.GetInt32(7 /* passthrough */); set => Accessor.SetInt32(7 /* passthrough */, value); }
    public int Entity
    { get => Accessor.GetInt32(8 /* entity */); set => Accessor.SetInt32(8 /* entity */, value); }
    public bool Caster
    { get => Accessor.GetBool(9 /* caster */); set => Accessor.SetBool(9 /* caster */, value); }
}