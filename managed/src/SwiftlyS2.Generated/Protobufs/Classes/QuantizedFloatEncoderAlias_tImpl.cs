using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class QuantizedFloatEncoderAlias_tImpl : TypedProtobuf<QuantizedFloatEncoderAlias_t>, QuantizedFloatEncoderAlias_t
{
    public QuantizedFloatEncoderAlias_tImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public string Name
    { get => Accessor.GetString(1 /* name */); set => Accessor.SetString(1 /* name */, value); }
    public int BitCount
    { get => Accessor.GetInt32(2 /* bit_count */); set => Accessor.SetInt32(2 /* bit_count */, value); }
    public int EncodeFlags
    { get => Accessor.GetInt32(3 /* encode_flags */); set => Accessor.SetInt32(3 /* encode_flags */, value); }
    public float MinValue
    { get => Accessor.GetFloat(4 /* min_value */); set => Accessor.SetFloat(4 /* min_value */, value); }
    public float MaxValue
    { get => Accessor.GetFloat(5 /* max_value */); set => Accessor.SetFloat(5 /* max_value */, value); }
    public bool Validate
    { get => Accessor.GetBool(6 /* validate */); set => Accessor.SetBool(6 /* validate */, value); }
}