using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class OperationalStatisticElementImpl : TypedProtobuf<OperationalStatisticElement>, OperationalStatisticElement
{
    public OperationalStatisticElementImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public uint Idkey
    { get => Accessor.GetUInt32(1 /* idkey */); set => Accessor.SetUInt32(1 /* idkey */, value); }
    private IProtobufRepeatedFieldValueType<int>? _Values;
    public IProtobufRepeatedFieldValueType<int> Values
    { get => _Values ??= new ProtobufRepeatedFieldValueType<int>(Accessor, 2 /* values */); }
}