using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CWorkshop_PopulateItemDescriptions_Request_ItemDescriptionsLanguageBlockImpl : TypedProtobuf<CWorkshop_PopulateItemDescriptions_Request_ItemDescriptionsLanguageBlock>, CWorkshop_PopulateItemDescriptions_Request_ItemDescriptionsLanguageBlock
{
    public CWorkshop_PopulateItemDescriptions_Request_ItemDescriptionsLanguageBlockImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public string Language
    { get => Accessor.GetString(1 /* language */); set => Accessor.SetString(1 /* language */, value); }
    private IProtobufRepeatedFieldSubMessageType<CWorkshop_PopulateItemDescriptions_Request_SingleItemDescription>? _Descriptions;
    public IProtobufRepeatedFieldSubMessageType<CWorkshop_PopulateItemDescriptions_Request_SingleItemDescription> Descriptions
    { get => _Descriptions ??= new ProtobufRepeatedFieldSubMessageType<CWorkshop_PopulateItemDescriptions_Request_SingleItemDescription>(Accessor, 2 /* descriptions */); }
}