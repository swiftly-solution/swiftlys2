using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgTEBeamPointsImpl : NetMessage<CMsgTEBeamPoints>, CMsgTEBeamPoints
{
    public CMsgTEBeamPointsImpl(nint handle, bool isManuallyAllocated) : base(handle, isManuallyAllocated)
    {
    }

    public CMsgTEBaseBeam Base
    { get => new CMsgTEBaseBeamImpl(NativeNetMessages.GetNestedMessage(Address, 1 /* base */), false); }
    public Vector Start
    { get => Accessor.GetVector(2 /* start */); set => Accessor.SetVector(2 /* start */, value); }
    public Vector End
    { get => Accessor.GetVector(3 /* end */); set => Accessor.SetVector(3 /* end */, value); }
}