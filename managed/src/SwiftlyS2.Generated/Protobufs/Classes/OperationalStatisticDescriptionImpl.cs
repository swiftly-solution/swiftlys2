using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class OperationalStatisticDescriptionImpl : TypedProtobuf<OperationalStatisticDescription>, OperationalStatisticDescription
{
    public OperationalStatisticDescriptionImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public string Name
    { get => Accessor.GetString(1 /* name */); set => Accessor.SetString(1 /* name */, value); }
    public uint Idkey
    { get => Accessor.GetUInt32(2 /* idkey */); set => Accessor.SetUInt32(2 /* idkey */, value); }
}