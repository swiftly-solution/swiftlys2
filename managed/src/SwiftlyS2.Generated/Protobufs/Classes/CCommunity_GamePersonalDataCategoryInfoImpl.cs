using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CCommunity_GamePersonalDataCategoryInfoImpl : TypedProtobuf<CCommunity_GamePersonalDataCategoryInfo>, CCommunity_GamePersonalDataCategoryInfo
{
    public CCommunity_GamePersonalDataCategoryInfoImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public string Type
    { get => Accessor.GetString(1 /* type */); set => Accessor.SetString(1 /* type */, value); }
    public string LocalizationToken
    { get => Accessor.GetString(2 /* localization_token */); set => Accessor.SetString(2 /* localization_token */, value); }
    public string TemplateFile
    { get => Accessor.GetString(3 /* template_file */); set => Accessor.SetString(3 /* template_file */, value); }
}