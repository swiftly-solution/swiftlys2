using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgGCCStrike15_GotvSyncPacketImpl : TypedProtobuf<CMsgGCCStrike15_GotvSyncPacket>, CMsgGCCStrike15_GotvSyncPacket
{
    public CMsgGCCStrike15_GotvSyncPacketImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    private CEngineGotvSyncPacketImpl? _Data;
    public CEngineGotvSyncPacket Data
    { get { var instance = _Data ??= new CEngineGotvSyncPacketImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 1 /* data */)); return instance; } }
}