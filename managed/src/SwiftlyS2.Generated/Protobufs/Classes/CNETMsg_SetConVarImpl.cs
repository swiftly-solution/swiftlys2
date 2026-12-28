using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CNETMsg_SetConVarImpl : NetMessage<CNETMsg_SetConVar>, CNETMsg_SetConVar
{
    public CNETMsg_SetConVarImpl(nint handle, bool isManuallyAllocated) : base(handle, isManuallyAllocated)
    {
    }

    private CMsg_CVarsImpl? _Convars;
    public CMsg_CVars Convars
    { get { var instance = _Convars ??= new CMsg_CVarsImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 1 /* convars */)); return instance; } }
}