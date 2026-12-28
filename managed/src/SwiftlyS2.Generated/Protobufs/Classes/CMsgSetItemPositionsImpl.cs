using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgSetItemPositionsImpl : TypedProtobuf<CMsgSetItemPositions>, CMsgSetItemPositions
{
    public CMsgSetItemPositionsImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    private IProtobufRepeatedFieldSubMessageType<CMsgSetItemPositions_ItemPosition>? _ItemPositions;
    public IProtobufRepeatedFieldSubMessageType<CMsgSetItemPositions_ItemPosition> ItemPositions
    { get => _ItemPositions ??= new ProtobufRepeatedFieldSubMessageType<CMsgSetItemPositions_ItemPosition>(Accessor, 1 /* item_positions */); }
}