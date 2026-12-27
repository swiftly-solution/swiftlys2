using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CCSUsrMsg_ReloadEffectImpl : NetMessage<CCSUsrMsg_ReloadEffect>, CCSUsrMsg_ReloadEffect
{
    public CCSUsrMsg_ReloadEffectImpl(nint handle, bool isManuallyAllocated) : base(handle, isManuallyAllocated)
    {
    }

    public int Entidx
    { get => Accessor.GetInt32(1 /* entidx */); set => Accessor.SetInt32(1 /* entidx */, value); }
    public int Actanim
    { get => Accessor.GetInt32(2 /* actanim */); set => Accessor.SetInt32(2 /* actanim */, value); }
    public float OriginX
    { get => Accessor.GetFloat(3 /* origin_x */); set => Accessor.SetFloat(3 /* origin_x */, value); }
    public float OriginY
    { get => Accessor.GetFloat(4 /* origin_y */); set => Accessor.SetFloat(4 /* origin_y */, value); }
    public float OriginZ
    { get => Accessor.GetFloat(5 /* origin_z */); set => Accessor.SetFloat(5 /* origin_z */, value); }
}