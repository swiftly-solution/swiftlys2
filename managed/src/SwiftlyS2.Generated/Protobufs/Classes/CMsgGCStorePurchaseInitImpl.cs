using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgGCStorePurchaseInitImpl : TypedProtobuf<CMsgGCStorePurchaseInit>, CMsgGCStorePurchaseInit
{
    public CMsgGCStorePurchaseInitImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public string Country
    { get => Accessor.GetString(1 /* country */); set => Accessor.SetString(1 /* country */, value); }
    public int Language
    { get => Accessor.GetInt32(2 /* language */); set => Accessor.SetInt32(2 /* language */, value); }
    public int Currency
    { get => Accessor.GetInt32(3 /* currency */); set => Accessor.SetInt32(3 /* currency */, value); }
    private IProtobufRepeatedFieldSubMessageType<CGCStorePurchaseInit_LineItem>? _LineItems;
    public IProtobufRepeatedFieldSubMessageType<CGCStorePurchaseInit_LineItem> LineItems
    { get => _LineItems ??= new ProtobufRepeatedFieldSubMessageType<CGCStorePurchaseInit_LineItem>(Accessor, 4 /* line_items */); }
}