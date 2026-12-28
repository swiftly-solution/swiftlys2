using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgTransformImpl : TypedProtobuf<CMsgTransform>, CMsgTransform
{
    public CMsgTransformImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public Vector Position
    { get => Accessor.GetVector(1 /* position */); set => Accessor.SetVector(1 /* position */, value); }
    public float Scale
    { get => Accessor.GetFloat(2 /* scale */); set => Accessor.SetFloat(2 /* scale */, value); }
    private CMsgQuaternionImpl? _Orientation;
    public CMsgQuaternion Orientation
    { get { var instance = _Orientation ??= new CMsgQuaternionImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 3 /* orientation */)); return instance; } }
}