using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgCraftItemsRequestImpl : TypedProtobuf<CMsgCraftItemsRequest>, CMsgCraftItemsRequest
{
    public CMsgCraftItemsRequestImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public uint RecipeDef
    { get => Accessor.GetUInt32(1 /* recipe_def */); set => Accessor.SetUInt32(1 /* recipe_def */, value); }
    private IProtobufRepeatedFieldValueType<ulong>? _CraftItems;
    public IProtobufRepeatedFieldValueType<ulong> CraftItems
    { get => _CraftItems ??= new ProtobufRepeatedFieldValueType<ulong>(Accessor, 2 /* craft_items */); }
}