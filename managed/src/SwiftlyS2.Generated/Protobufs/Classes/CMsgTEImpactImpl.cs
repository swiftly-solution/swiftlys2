using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgTEImpactImpl : NetMessage<CMsgTEImpact>, CMsgTEImpact
{
    public CMsgTEImpactImpl(nint handle, bool isManuallyAllocated) : base(handle, isManuallyAllocated)
    {
    }

    public Vector Origin
    { get => Accessor.GetVector(1 /* origin */); set => Accessor.SetVector(1 /* origin */, value); }
    public Vector Normal
    { get => Accessor.GetVector(2 /* normal */); set => Accessor.SetVector(2 /* normal */, value); }
    public uint Type
    { get => Accessor.GetUInt32(3 /* type */); set => Accessor.SetUInt32(3 /* type */, value); }
}