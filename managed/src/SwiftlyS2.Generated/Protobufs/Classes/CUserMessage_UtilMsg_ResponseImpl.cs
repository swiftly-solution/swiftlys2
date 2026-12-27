using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CUserMessage_UtilMsg_ResponseImpl : TypedProtobuf<CUserMessage_UtilMsg_Response>, CUserMessage_UtilMsg_Response
{
    public CUserMessage_UtilMsg_ResponseImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public uint Crc
    { get => Accessor.GetUInt32(1 /* crc */); set => Accessor.SetUInt32(1 /* crc */, value); }
    public int ItemCount
    { get => Accessor.GetInt32(2 /* item_count */); set => Accessor.SetInt32(2 /* item_count */, value); }
    public uint Crc2
    { get => Accessor.GetUInt32(3 /* crc2 */); set => Accessor.SetUInt32(3 /* crc2 */, value); }
    public int ItemCount2
    { get => Accessor.GetInt32(4 /* item_count2 */); set => Accessor.SetInt32(4 /* item_count2 */, value); }
    public IProtobufRepeatedFieldValueType<int> CrcPart
    { get => new ProtobufRepeatedFieldValueType<int>(Accessor, 5 /* crc_part */); }
    public IProtobufRepeatedFieldValueType<int> CrcPart2
    { get => new ProtobufRepeatedFieldValueType<int>(Accessor, 6 /* crc_part2 */); }
    public int ClientTimestamp
    { get => Accessor.GetInt32(7 /* client_timestamp */); set => Accessor.SetInt32(7 /* client_timestamp */, value); }
    public int Platform
    { get => Accessor.GetInt32(8 /* platform */); set => Accessor.SetInt32(8 /* platform */, value); }
    public IProtobufRepeatedFieldSubMessageType<CUserMessage_UtilMsg_Response_ItemDetail> Itemdetails
    { get => new ProtobufRepeatedFieldSubMessageType<CUserMessage_UtilMsg_Response_ItemDetail>(Accessor, 9 /* itemdetails */); }
    public int Itemgroup
    { get => Accessor.GetInt32(10 /* itemgroup */); set => Accessor.SetInt32(10 /* itemgroup */, value); }
    public int TotalCount
    { get => Accessor.GetInt32(11 /* total_count */); set => Accessor.SetInt32(11 /* total_count */, value); }
    public int TotalCount2
    { get => Accessor.GetInt32(12 /* total_count2 */); set => Accessor.SetInt32(12 /* total_count2 */, value); }
}