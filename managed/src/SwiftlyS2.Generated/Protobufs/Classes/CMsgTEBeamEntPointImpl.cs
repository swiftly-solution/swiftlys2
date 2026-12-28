using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgTEBeamEntPointImpl : NetMessage<CMsgTEBeamEntPoint>, CMsgTEBeamEntPoint
{
    public CMsgTEBeamEntPointImpl(nint handle, bool isManuallyAllocated) : base(handle, isManuallyAllocated)
    {
    }

    private CMsgTEBaseBeamImpl? _Base;
    public CMsgTEBaseBeam Base
    { get { var instance = _Base ??= new CMsgTEBaseBeamImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 1 /* base */)); return instance; } }
    public uint Startentity
    { get => Accessor.GetUInt32(2 /* startentity */); set => Accessor.SetUInt32(2 /* startentity */, value); }
    public uint Endentity
    { get => Accessor.GetUInt32(3 /* endentity */); set => Accessor.SetUInt32(3 /* endentity */, value); }
    public Vector Start
    { get => Accessor.GetVector(4 /* start */); set => Accessor.SetVector(4 /* start */, value); }
    public Vector End
    { get => Accessor.GetVector(5 /* end */); set => Accessor.SetVector(5 /* end */, value); }
}