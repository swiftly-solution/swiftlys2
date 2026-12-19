using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgGCReportAbuseResponseImpl : TypedProtobuf<CMsgGCReportAbuseResponse>, CMsgGCReportAbuseResponse
{
    public CMsgGCReportAbuseResponseImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public ulong TargetSteamId
    { get => Accessor.GetUInt64(1 /* target_steam_id */); set => Accessor.SetUInt64(1 /* target_steam_id */, value); }
    public uint Result
    { get => Accessor.GetUInt32(2 /* result */); set => Accessor.SetUInt32(2 /* result */, value); }
    public string ErrorMessage
    { get => Accessor.GetString(3 /* error_message */); set => Accessor.SetString(3 /* error_message */, value); }
}