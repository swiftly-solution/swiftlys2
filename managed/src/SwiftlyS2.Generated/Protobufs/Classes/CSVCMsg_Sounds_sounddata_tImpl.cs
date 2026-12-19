using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CSVCMsg_Sounds_sounddata_tImpl : TypedProtobuf<CSVCMsg_Sounds_sounddata_t>, CSVCMsg_Sounds_sounddata_t
{
    public CSVCMsg_Sounds_sounddata_tImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public int OriginX
    { get => Accessor.GetInt32(1 /* origin_x */); set => Accessor.SetInt32(1 /* origin_x */, value); }
    public int OriginY
    { get => Accessor.GetInt32(2 /* origin_y */); set => Accessor.SetInt32(2 /* origin_y */, value); }
    public int OriginZ
    { get => Accessor.GetInt32(3 /* origin_z */); set => Accessor.SetInt32(3 /* origin_z */, value); }
    public uint Volume
    { get => Accessor.GetUInt32(4 /* volume */); set => Accessor.SetUInt32(4 /* volume */, value); }
    public float DelayValue
    { get => Accessor.GetFloat(5 /* delay_value */); set => Accessor.SetFloat(5 /* delay_value */, value); }
    public int SequenceNumber
    { get => Accessor.GetInt32(6 /* sequence_number */); set => Accessor.SetInt32(6 /* sequence_number */, value); }
    public int EntityIndex
    { get => Accessor.GetInt32(7 /* entity_index */); set => Accessor.SetInt32(7 /* entity_index */, value); }
    public int Channel
    { get => Accessor.GetInt32(8 /* channel */); set => Accessor.SetInt32(8 /* channel */, value); }
    public int Pitch
    { get => Accessor.GetInt32(9 /* pitch */); set => Accessor.SetInt32(9 /* pitch */, value); }
    public int Flags
    { get => Accessor.GetInt32(10 /* flags */); set => Accessor.SetInt32(10 /* flags */, value); }
    public uint SoundNum
    { get => Accessor.GetUInt32(11 /* sound_num */); set => Accessor.SetUInt32(11 /* sound_num */, value); }
    public uint SoundNumHandle
    { get => Accessor.GetUInt32(12 /* sound_num_handle */); set => Accessor.SetUInt32(12 /* sound_num_handle */, value); }
    public int SpeakerEntity
    { get => Accessor.GetInt32(13 /* speaker_entity */); set => Accessor.SetInt32(13 /* speaker_entity */, value); }
    public int RandomSeed
    { get => Accessor.GetInt32(14 /* random_seed */); set => Accessor.SetInt32(14 /* random_seed */, value); }
    public int SoundLevel
    { get => Accessor.GetInt32(15 /* sound_level */); set => Accessor.SetInt32(15 /* sound_level */, value); }
    public bool IsSentence
    { get => Accessor.GetBool(16 /* is_sentence */); set => Accessor.SetBool(16 /* is_sentence */, value); }
    public bool IsAmbient
    { get => Accessor.GetBool(17 /* is_ambient */); set => Accessor.SetBool(17 /* is_ambient */, value); }
    public uint Guid
    { get => Accessor.GetUInt32(18 /* guid */); set => Accessor.SetUInt32(18 /* guid */, value); }
    public ulong SoundResourceId
    { get => Accessor.GetUInt64(19 /* sound_resource_id */); set => Accessor.SetUInt64(19 /* sound_resource_id */, value); }
}