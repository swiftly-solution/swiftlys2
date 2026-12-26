using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CSVCMsg_CreateStringTableImpl : NetMessage<CSVCMsg_CreateStringTable>, CSVCMsg_CreateStringTable
{
    public CSVCMsg_CreateStringTableImpl(nint handle, bool isManuallyAllocated) : base(handle, isManuallyAllocated)
    {
    }

    public string Name
    { get => Accessor.GetString(1 /* name */); set => Accessor.SetString(1 /* name */, value); }
    public int NumEntries
    { get => Accessor.GetInt32(2 /* num_entries */); set => Accessor.SetInt32(2 /* num_entries */, value); }
    public bool UserDataFixedSize
    { get => Accessor.GetBool(3 /* user_data_fixed_size */); set => Accessor.SetBool(3 /* user_data_fixed_size */, value); }
    public int UserDataSize
    { get => Accessor.GetInt32(4 /* user_data_size */); set => Accessor.SetInt32(4 /* user_data_size */, value); }
    public int UserDataSizeBits
    { get => Accessor.GetInt32(5 /* user_data_size_bits */); set => Accessor.SetInt32(5 /* user_data_size_bits */, value); }
    public int Flags
    { get => Accessor.GetInt32(6 /* flags */); set => Accessor.SetInt32(6 /* flags */, value); }
    public byte[] StringData
    { get => Accessor.GetBytes(7 /* string_data */); set => Accessor.SetBytes(7 /* string_data */, value); }
    public bool DataCompressed
    { get => Accessor.GetBool(9 /* data_compressed */); set => Accessor.SetBool(9 /* data_compressed */, value); }
    public bool UsingVarintBitcounts
    { get => Accessor.GetBool(10 /* using_varint_bitcounts */); set => Accessor.SetBool(10 /* using_varint_bitcounts */, value); }
}