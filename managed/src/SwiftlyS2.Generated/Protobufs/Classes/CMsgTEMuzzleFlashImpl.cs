using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgTEMuzzleFlashImpl : NetMessage<CMsgTEMuzzleFlash>, CMsgTEMuzzleFlash
{
    public CMsgTEMuzzleFlashImpl(nint handle, bool isManuallyAllocated) : base(handle, isManuallyAllocated)
    {
    }

    public Vector Origin
    { get => Accessor.GetVector(1 /* origin */); set => Accessor.SetVector(1 /* origin */, value); }
    public QAngle Angles
    { get => Accessor.GetQAngle(2 /* angles */); set => Accessor.SetQAngle(2 /* angles */, value); }
    public float Scale
    { get => Accessor.GetFloat(3 /* scale */); set => Accessor.SetFloat(3 /* scale */, value); }
    public uint Type
    { get => Accessor.GetUInt32(4 /* type */); set => Accessor.SetUInt32(4 /* type */, value); }
}