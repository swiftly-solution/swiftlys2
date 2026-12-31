using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CUserMessageShakeDirImpl : NetMessage<CUserMessageShakeDir>, CUserMessageShakeDir
{
    public CUserMessageShakeDirImpl(nint handle, bool isManuallyAllocated) : base(handle, isManuallyAllocated)
    {
    }

    private CUserMessageShakeImpl? _Shake;
    public CUserMessageShake Shake
    { get { var instance = _Shake ??= new CUserMessageShakeImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 1 /* shake */)); return instance; } }
    public Vector Direction
    { get => Accessor.GetVector(2 /* direction */); set => Accessor.SetVector(2 /* direction */, value); }
}