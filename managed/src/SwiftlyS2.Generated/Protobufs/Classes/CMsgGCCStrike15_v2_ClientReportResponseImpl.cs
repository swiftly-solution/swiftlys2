using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgGCCStrike15_v2_ClientReportResponseImpl : TypedProtobuf<CMsgGCCStrike15_v2_ClientReportResponse>, CMsgGCCStrike15_v2_ClientReportResponse
{
    public CMsgGCCStrike15_v2_ClientReportResponseImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public ulong ConfirmationId
    { get => Accessor.GetUInt64(1 /* confirmation_id */); set => Accessor.SetUInt64(1 /* confirmation_id */, value); }
    public uint AccountId
    { get => Accessor.GetUInt32(2 /* account_id */); set => Accessor.SetUInt32(2 /* account_id */, value); }
    public uint ServerIp
    { get => Accessor.GetUInt32(3 /* server_ip */); set => Accessor.SetUInt32(3 /* server_ip */, value); }
    public uint ResponseType
    { get => Accessor.GetUInt32(4 /* response_type */); set => Accessor.SetUInt32(4 /* response_type */, value); }
    public uint ResponseResult
    { get => Accessor.GetUInt32(5 /* response_result */); set => Accessor.SetUInt32(5 /* response_result */, value); }
    public uint Tokens
    { get => Accessor.GetUInt32(6 /* tokens */); set => Accessor.SetUInt32(6 /* tokens */, value); }
}