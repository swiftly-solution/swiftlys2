using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CCSUsrMsg_ReportHitImpl : NetMessage<CCSUsrMsg_ReportHit>, CCSUsrMsg_ReportHit
{
    public CCSUsrMsg_ReportHitImpl(nint handle, bool isManuallyAllocated) : base(handle, isManuallyAllocated)
    {
    }

    public float PosX
    { get => Accessor.GetFloat(1 /* pos_x */); set => Accessor.SetFloat(1 /* pos_x */, value); }
    public float PosY
    { get => Accessor.GetFloat(2 /* pos_y */); set => Accessor.SetFloat(2 /* pos_y */, value); }
    public float Timestamp
    { get => Accessor.GetFloat(4 /* timestamp */); set => Accessor.SetFloat(4 /* timestamp */, value); }
    public float PosZ
    { get => Accessor.GetFloat(3 /* pos_z */); set => Accessor.SetFloat(3 /* pos_z */, value); }
}