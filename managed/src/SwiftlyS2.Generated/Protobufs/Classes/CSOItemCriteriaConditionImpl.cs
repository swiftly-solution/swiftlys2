using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CSOItemCriteriaConditionImpl : TypedProtobuf<CSOItemCriteriaCondition>, CSOItemCriteriaCondition
{
    public CSOItemCriteriaConditionImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public int Op
    { get => Accessor.GetInt32(1 /* op */); set => Accessor.SetInt32(1 /* op */, value); }
    public string Field
    { get => Accessor.GetString(2 /* field */); set => Accessor.SetString(2 /* field */, value); }
    public bool Required
    { get => Accessor.GetBool(3 /* required */); set => Accessor.SetBool(3 /* required */, value); }
    public float FloatValue
    { get => Accessor.GetFloat(4 /* float_value */); set => Accessor.SetFloat(4 /* float_value */, value); }
    public string StringValue
    { get => Accessor.GetString(5 /* string_value */); set => Accessor.SetString(5 /* string_value */, value); }
}