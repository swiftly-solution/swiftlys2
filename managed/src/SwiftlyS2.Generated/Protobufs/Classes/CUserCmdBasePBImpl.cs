using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CUserCmdBasePBImpl : TypedProtobuf<CUserCmdBasePB>, CUserCmdBasePB
{
    public CUserCmdBasePBImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    private CBaseUserCmdPBImpl? _Base;
    public CBaseUserCmdPB Base
    { get { var instance = _Base ??= new CBaseUserCmdPBImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 1 /* base */)); return instance; } }
}