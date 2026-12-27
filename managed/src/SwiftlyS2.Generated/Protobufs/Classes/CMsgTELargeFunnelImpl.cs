using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgTELargeFunnelImpl : NetMessage<CMsgTELargeFunnel>, CMsgTELargeFunnel
{
    public CMsgTELargeFunnelImpl(nint handle, bool isManuallyAllocated) : base(handle, isManuallyAllocated)
    {
    }

    public Vector Origin
    { get => Accessor.GetVector(1 /* origin */); set => Accessor.SetVector(1 /* origin */, value); }
    public uint Reversed
    { get => Accessor.GetUInt32(2 /* reversed */); set => Accessor.SetUInt32(2 /* reversed */, value); }
}