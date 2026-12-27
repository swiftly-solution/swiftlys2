using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CCSUsrMsg_RawAudioImpl : NetMessage<CCSUsrMsg_RawAudio>, CCSUsrMsg_RawAudio
{
    public CCSUsrMsg_RawAudioImpl(nint handle, bool isManuallyAllocated) : base(handle, isManuallyAllocated)
    {
    }

    public int Pitch
    { get => Accessor.GetInt32(1 /* pitch */); set => Accessor.SetInt32(1 /* pitch */, value); }
    public int Entidx
    { get => Accessor.GetInt32(2 /* entidx */); set => Accessor.SetInt32(2 /* entidx */, value); }
    public float Duration
    { get => Accessor.GetFloat(3 /* duration */); set => Accessor.SetFloat(3 /* duration */, value); }
    public string VoiceFilename
    { get => Accessor.GetString(4 /* voice_filename */); set => Accessor.SetString(4 /* voice_filename */, value); }
}