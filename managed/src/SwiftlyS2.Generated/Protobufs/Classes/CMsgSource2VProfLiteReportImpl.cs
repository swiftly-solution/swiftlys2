using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgSource2VProfLiteReportImpl : TypedProtobuf<CMsgSource2VProfLiteReport>, CMsgSource2VProfLiteReport
{
    public CMsgSource2VProfLiteReportImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    private CMsgSource2VProfLiteReportItemImpl? _Total;
    public CMsgSource2VProfLiteReportItem Total
    { get { var instance = _Total ??= new CMsgSource2VProfLiteReportItemImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 1 /* total */)); return instance; } }
    private IProtobufRepeatedFieldSubMessageType<CMsgSource2VProfLiteReportItem>? _Items;
    public IProtobufRepeatedFieldSubMessageType<CMsgSource2VProfLiteReportItem> Items
    { get => _Items ??= new ProtobufRepeatedFieldSubMessageType<CMsgSource2VProfLiteReportItem>(Accessor, 2 /* items */); }
    public uint DiscardedFrames
    { get => Accessor.GetUInt32(3 /* discarded_frames */); set => Accessor.SetUInt32(3 /* discarded_frames */, value); }
}