using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CCSUsrMsg_SendPlayerItemFoundImpl : NetMessage<CCSUsrMsg_SendPlayerItemFound>, CCSUsrMsg_SendPlayerItemFound
{
    public CCSUsrMsg_SendPlayerItemFoundImpl(nint handle, bool isManuallyAllocated) : base(handle, isManuallyAllocated)
    {
    }

    private CEconItemPreviewDataBlockImpl? _Iteminfo;
    public CEconItemPreviewDataBlock Iteminfo
    { get { var instance = _Iteminfo ??= new CEconItemPreviewDataBlockImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 1 /* iteminfo */)); return instance; } }
    public int Playerslot
    { get => Accessor.GetInt32(2 /* playerslot */); set => Accessor.SetInt32(2 /* playerslot */, value); }
}