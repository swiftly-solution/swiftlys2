using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgTEEnergySplashImpl : NetMessage<CMsgTEEnergySplash>, CMsgTEEnergySplash
{
    public CMsgTEEnergySplashImpl(nint handle, bool isManuallyAllocated) : base(handle, isManuallyAllocated)
    {
    }

    public Vector Pos
    { get => Accessor.GetVector(1 /* pos */); set => Accessor.SetVector(1 /* pos */, value); }
    public Vector Dir
    { get => Accessor.GetVector(2 /* dir */); set => Accessor.SetVector(2 /* dir */, value); }
    public bool Explosive
    { get => Accessor.GetBool(3 /* explosive */); set => Accessor.SetBool(3 /* explosive */, value); }
}