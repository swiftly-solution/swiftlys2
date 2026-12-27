using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CCommunity_GetGamePersonalDataEntries_RequestImpl : TypedProtobuf<CCommunity_GetGamePersonalDataEntries_Request>, CCommunity_GetGamePersonalDataEntries_Request
{
    public CCommunity_GetGamePersonalDataEntries_RequestImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public uint Appid
    { get => Accessor.GetUInt32(1 /* appid */); set => Accessor.SetUInt32(1 /* appid */, value); }
    public ulong Steamid
    { get => Accessor.GetUInt64(2 /* steamid */); set => Accessor.SetUInt64(2 /* steamid */, value); }
    public string Type
    { get => Accessor.GetString(3 /* type */); set => Accessor.SetString(3 /* type */, value); }
    public string ContinueToken
    { get => Accessor.GetString(4 /* continue_token */); set => Accessor.SetString(4 /* continue_token */, value); }
}