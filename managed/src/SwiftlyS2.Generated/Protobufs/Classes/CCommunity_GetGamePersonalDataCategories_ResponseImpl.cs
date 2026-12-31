using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CCommunity_GetGamePersonalDataCategories_ResponseImpl : TypedProtobuf<CCommunity_GetGamePersonalDataCategories_Response>, CCommunity_GetGamePersonalDataCategories_Response
{
    public CCommunity_GetGamePersonalDataCategories_ResponseImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    private IProtobufRepeatedFieldSubMessageType<CCommunity_GamePersonalDataCategoryInfo>? _Categories;
    public IProtobufRepeatedFieldSubMessageType<CCommunity_GamePersonalDataCategoryInfo> Categories
    { get => _Categories ??= new ProtobufRepeatedFieldSubMessageType<CCommunity_GamePersonalDataCategoryInfo>(Accessor, 1 /* categories */); }
    public string AppAssetsBasename
    { get => Accessor.GetString(2 /* app_assets_basename */); set => Accessor.SetString(2 /* app_assets_basename */, value); }
}