using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgSource2PlayStatsPackedRecordListImpl : TypedProtobuf<CMsgSource2PlayStatsPackedRecordList>, CMsgSource2PlayStatsPackedRecordList
{
    public CMsgSource2PlayStatsPackedRecordListImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public string RecordName
    { get => Accessor.GetString(1 /* record_name */); set => Accessor.SetString(1 /* record_name */, value); }
    private IProtobufRepeatedFieldSubMessageType<CMsgSource2PlayStatsPackedRecordList_FieldDef>? _FieldDefs;
    public IProtobufRepeatedFieldSubMessageType<CMsgSource2PlayStatsPackedRecordList_FieldDef> FieldDefs
    { get => _FieldDefs ??= new ProtobufRepeatedFieldSubMessageType<CMsgSource2PlayStatsPackedRecordList_FieldDef>(Accessor, 2 /* field_defs */); }
    public uint RecordCount
    { get => Accessor.GetUInt32(3 /* record_count */); set => Accessor.SetUInt32(3 /* record_count */, value); }
    private IProtobufRepeatedFieldValueType<ulong>? _Uint64Vals;
    public IProtobufRepeatedFieldValueType<ulong> Uint64Vals
    { get => _Uint64Vals ??= new ProtobufRepeatedFieldValueType<ulong>(Accessor, 4 /* uint64_vals */); }
    private IProtobufRepeatedFieldValueType<uint>? _Uint32Vals;
    public IProtobufRepeatedFieldValueType<uint> Uint32Vals
    { get => _Uint32Vals ??= new ProtobufRepeatedFieldValueType<uint>(Accessor, 5 /* uint32_vals */); }
    private IProtobufRepeatedFieldValueType<uint>? _Uint16Vals;
    public IProtobufRepeatedFieldValueType<uint> Uint16Vals
    { get => _Uint16Vals ??= new ProtobufRepeatedFieldValueType<uint>(Accessor, 6 /* uint16_vals */); }
    private IProtobufRepeatedFieldValueType<uint>? _Uint8Vals;
    public IProtobufRepeatedFieldValueType<uint> Uint8Vals
    { get => _Uint8Vals ??= new ProtobufRepeatedFieldValueType<uint>(Accessor, 7 /* uint8_vals */); }
    private IProtobufRepeatedFieldValueType<long>? _Int64Vals;
    public IProtobufRepeatedFieldValueType<long> Int64Vals
    { get => _Int64Vals ??= new ProtobufRepeatedFieldValueType<long>(Accessor, 8 /* int64_vals */); }
    private IProtobufRepeatedFieldValueType<int>? _Int32Vals;
    public IProtobufRepeatedFieldValueType<int> Int32Vals
    { get => _Int32Vals ??= new ProtobufRepeatedFieldValueType<int>(Accessor, 9 /* int32_vals */); }
    private IProtobufRepeatedFieldValueType<int>? _Int16Vals;
    public IProtobufRepeatedFieldValueType<int> Int16Vals
    { get => _Int16Vals ??= new ProtobufRepeatedFieldValueType<int>(Accessor, 10 /* int16_vals */); }
    private IProtobufRepeatedFieldValueType<int>? _Int8Vals;
    public IProtobufRepeatedFieldValueType<int> Int8Vals
    { get => _Int8Vals ??= new ProtobufRepeatedFieldValueType<int>(Accessor, 11 /* int8_vals */); }
    private IProtobufRepeatedFieldValueType<double>? _Float64Vals;
    public IProtobufRepeatedFieldValueType<double> Float64Vals
    { get => _Float64Vals ??= new ProtobufRepeatedFieldValueType<double>(Accessor, 12 /* float64_vals */); }
    private IProtobufRepeatedFieldValueType<float>? _Float32Vals;
    public IProtobufRepeatedFieldValueType<float> Float32Vals
    { get => _Float32Vals ??= new ProtobufRepeatedFieldValueType<float>(Accessor, 13 /* float32_vals */); }
    private IProtobufRepeatedFieldValueType<bool>? _BoolVals;
    public IProtobufRepeatedFieldValueType<bool> BoolVals
    { get => _BoolVals ??= new ProtobufRepeatedFieldValueType<bool>(Accessor, 14 /* bool_vals */); }
    private IProtobufRepeatedFieldValueType<string>? _StringVals;
    public IProtobufRepeatedFieldValueType<string> StringVals
    { get => _StringVals ??= new ProtobufRepeatedFieldValueType<string>(Accessor, 15 /* string_vals */); }
    private IProtobufRepeatedFieldValueType<string>? _LowCardinalityStringVals;
    public IProtobufRepeatedFieldValueType<string> LowCardinalityStringVals
    { get => _LowCardinalityStringVals ??= new ProtobufRepeatedFieldValueType<string>(Accessor, 16 /* low_cardinality_string_vals */); }
    private IProtobufRepeatedFieldValueType<uint>? _UtcdatetimeVals;
    public IProtobufRepeatedFieldValueType<uint> UtcdatetimeVals
    { get => _UtcdatetimeVals ??= new ProtobufRepeatedFieldValueType<uint>(Accessor, 17 /* utcdatetime_vals */); }
    private IProtobufRepeatedFieldValueType<ulong>? _SteamidtrustbucketVals;
    public IProtobufRepeatedFieldValueType<ulong> SteamidtrustbucketVals
    { get => _SteamidtrustbucketVals ??= new ProtobufRepeatedFieldValueType<ulong>(Accessor, 18 /* steamidtrustbucket_vals */); }
    private IProtobufRepeatedFieldSubMessageType<CMsgSource2PlayStatsPackedRecordList_SteamIDList>? _TrustbucketVals;
    public IProtobufRepeatedFieldSubMessageType<CMsgSource2PlayStatsPackedRecordList_SteamIDList> TrustbucketVals
    { get => _TrustbucketVals ??= new ProtobufRepeatedFieldSubMessageType<CMsgSource2PlayStatsPackedRecordList_SteamIDList>(Accessor, 19 /* trustbucket_vals */); }
    private IProtobufRepeatedFieldValueType<ulong>? _SteamidVals;
    public IProtobufRepeatedFieldValueType<ulong> SteamidVals
    { get => _SteamidVals ??= new ProtobufRepeatedFieldValueType<ulong>(Accessor, 20 /* steamid_vals */); }
}