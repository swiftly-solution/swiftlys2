using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgGCItemCustomizationNotificationImpl : TypedProtobuf<CMsgGCItemCustomizationNotification>, CMsgGCItemCustomizationNotification
{
    public CMsgGCItemCustomizationNotificationImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    private IProtobufRepeatedFieldValueType<ulong>? _ItemId;
    public IProtobufRepeatedFieldValueType<ulong> ItemId
    { get => _ItemId ??= new ProtobufRepeatedFieldValueType<ulong>(Accessor, 1 /* item_id */); }
    public uint Request
    { get => Accessor.GetUInt32(2 /* request */); set => Accessor.SetUInt32(2 /* request */, value); }
    private IProtobufRepeatedFieldValueType<ulong>? _ExtraData;
    public IProtobufRepeatedFieldValueType<ulong> ExtraData
    { get => _ExtraData ??= new ProtobufRepeatedFieldValueType<ulong>(Accessor, 3 /* extra_data */); }
}