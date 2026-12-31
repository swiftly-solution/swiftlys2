using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgVoiceAudioImpl : TypedProtobuf<CMsgVoiceAudio>, CMsgVoiceAudio
{
    public CMsgVoiceAudioImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public VoiceDataFormat_t Format
    { get => (VoiceDataFormat_t)Accessor.GetInt32(1 /* format */); set => Accessor.SetInt32(1 /* format */, (int)value); }
    public byte[] VoiceData
    { get => Accessor.GetBytes(2 /* voice_data */); set => Accessor.SetBytes(2 /* voice_data */, value); }
    public int SequenceBytes
    { get => Accessor.GetInt32(3 /* sequence_bytes */); set => Accessor.SetInt32(3 /* sequence_bytes */, value); }
    public uint SectionNumber
    { get => Accessor.GetUInt32(4 /* section_number */); set => Accessor.SetUInt32(4 /* section_number */, value); }
    public uint SampleRate
    { get => Accessor.GetUInt32(5 /* sample_rate */); set => Accessor.SetUInt32(5 /* sample_rate */, value); }
    public uint UncompressedSampleOffset
    { get => Accessor.GetUInt32(6 /* uncompressed_sample_offset */); set => Accessor.SetUInt32(6 /* uncompressed_sample_offset */, value); }
    public uint NumPackets
    { get => Accessor.GetUInt32(7 /* num_packets */); set => Accessor.SetUInt32(7 /* num_packets */, value); }
    private IProtobufRepeatedFieldValueType<uint>? _PacketOffsets;
    public IProtobufRepeatedFieldValueType<uint> PacketOffsets
    { get => _PacketOffsets ??= new ProtobufRepeatedFieldValueType<uint>(Accessor, 8 /* packet_offsets */); }
    public float VoiceLevel
    { get => Accessor.GetFloat(9 /* voice_level */); set => Accessor.SetFloat(9 /* voice_level */, value); }
}