using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CSVCMsg_SendTable_sendprop_tImpl : TypedProtobuf<CSVCMsg_SendTable_sendprop_t>, CSVCMsg_SendTable_sendprop_t
{
    public CSVCMsg_SendTable_sendprop_tImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public int Type
    { get => Accessor.GetInt32(1 /* type */); set => Accessor.SetInt32(1 /* type */, value); }
    public string VarName
    { get => Accessor.GetString(2 /* var_name */); set => Accessor.SetString(2 /* var_name */, value); }
    public int Flags
    { get => Accessor.GetInt32(3 /* flags */); set => Accessor.SetInt32(3 /* flags */, value); }
    public int Priority
    { get => Accessor.GetInt32(4 /* priority */); set => Accessor.SetInt32(4 /* priority */, value); }
    public string DtName
    { get => Accessor.GetString(5 /* dt_name */); set => Accessor.SetString(5 /* dt_name */, value); }
    public int NumElements
    { get => Accessor.GetInt32(6 /* num_elements */); set => Accessor.SetInt32(6 /* num_elements */, value); }
    public float LowValue
    { get => Accessor.GetFloat(7 /* low_value */); set => Accessor.SetFloat(7 /* low_value */, value); }
    public float HighValue
    { get => Accessor.GetFloat(8 /* high_value */); set => Accessor.SetFloat(8 /* high_value */, value); }
    public int NumBits
    { get => Accessor.GetInt32(9 /* num_bits */); set => Accessor.SetInt32(9 /* num_bits */, value); }
}