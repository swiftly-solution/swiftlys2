using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgQuaternionImpl : TypedProtobuf<CMsgQuaternion>, CMsgQuaternion
{
    public CMsgQuaternionImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public float X
    { get => Accessor.GetFloat(1 /* x */); set => Accessor.SetFloat(1 /* x */, value); }
    public float Y
    { get => Accessor.GetFloat(2 /* y */); set => Accessor.SetFloat(2 /* y */, value); }
    public float Z
    { get => Accessor.GetFloat(3 /* z */); set => Accessor.SetFloat(3 /* z */, value); }
    public float W
    { get => Accessor.GetFloat(4 /* w */); set => Accessor.SetFloat(4 /* w */, value); }
}