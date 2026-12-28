using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgTEEffectDispatchImpl : NetMessage<CMsgTEEffectDispatch>, CMsgTEEffectDispatch
{
    public CMsgTEEffectDispatchImpl(nint handle, bool isManuallyAllocated) : base(handle, isManuallyAllocated)
    {
    }

    private CMsgEffectDataImpl? _Effectdata;
    public CMsgEffectData Effectdata
    { get { var instance = _Effectdata ??= new CMsgEffectDataImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 1 /* effectdata */)); return instance; } }
}