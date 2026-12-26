using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class DeepPlayerMatchEventImpl : TypedProtobuf<DeepPlayerMatchEvent>, DeepPlayerMatchEvent
{
    public DeepPlayerMatchEventImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public uint Accountid
    { get => Accessor.GetUInt32(1 /* accountid */); set => Accessor.SetUInt32(1 /* accountid */, value); }
    public ulong MatchId
    { get => Accessor.GetUInt64(2 /* match_id */); set => Accessor.SetUInt64(2 /* match_id */, value); }
    public uint EventId
    { get => Accessor.GetUInt32(3 /* event_id */); set => Accessor.SetUInt32(3 /* event_id */, value); }
    public uint EventType
    { get => Accessor.GetUInt32(4 /* event_type */); set => Accessor.SetUInt32(4 /* event_type */, value); }
    public bool BPlayingCt
    { get => Accessor.GetBool(5 /* b_playing_ct */); set => Accessor.SetBool(5 /* b_playing_ct */, value); }
    public int UserPosX
    { get => Accessor.GetInt32(6 /* user_pos_x */); set => Accessor.SetInt32(6 /* user_pos_x */, value); }
    public int UserPosY
    { get => Accessor.GetInt32(7 /* user_pos_y */); set => Accessor.SetInt32(7 /* user_pos_y */, value); }
    public int UserPosZ
    { get => Accessor.GetInt32(12 /* user_pos_z */); set => Accessor.SetInt32(12 /* user_pos_z */, value); }
    public uint UserDefidx
    { get => Accessor.GetUInt32(8 /* user_defidx */); set => Accessor.SetUInt32(8 /* user_defidx */, value); }
    public int OtherPosX
    { get => Accessor.GetInt32(9 /* other_pos_x */); set => Accessor.SetInt32(9 /* other_pos_x */, value); }
    public int OtherPosY
    { get => Accessor.GetInt32(10 /* other_pos_y */); set => Accessor.SetInt32(10 /* other_pos_y */, value); }
    public int OtherPosZ
    { get => Accessor.GetInt32(13 /* other_pos_z */); set => Accessor.SetInt32(13 /* other_pos_z */, value); }
    public uint OtherDefidx
    { get => Accessor.GetUInt32(11 /* other_defidx */); set => Accessor.SetUInt32(11 /* other_defidx */, value); }
    public int EventData
    { get => Accessor.GetInt32(14 /* event_data */); set => Accessor.SetInt32(14 /* event_data */, value); }
}