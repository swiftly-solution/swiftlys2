using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CCommunity_GetGamePersonalDataCategories_RequestImpl : TypedProtobuf<CCommunity_GetGamePersonalDataCategories_Request>, CCommunity_GetGamePersonalDataCategories_Request
{
    public CCommunity_GetGamePersonalDataCategories_RequestImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public uint Appid
    { get => Accessor.GetUInt32(1 /* appid */); set => Accessor.SetUInt32(1 /* appid */, value); }
}