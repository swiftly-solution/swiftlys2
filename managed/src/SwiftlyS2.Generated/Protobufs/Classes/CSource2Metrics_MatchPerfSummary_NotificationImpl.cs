using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CSource2Metrics_MatchPerfSummary_NotificationImpl : TypedProtobuf<CSource2Metrics_MatchPerfSummary_Notification>, CSource2Metrics_MatchPerfSummary_Notification
{
    public CSource2Metrics_MatchPerfSummary_NotificationImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public uint Appid
    { get => Accessor.GetUInt32(1 /* appid */); set => Accessor.SetUInt32(1 /* appid */, value); }
    public string GameMode
    { get => Accessor.GetString(2 /* game_mode */); set => Accessor.SetString(2 /* game_mode */, value); }
    public uint ServerBuildId
    { get => Accessor.GetUInt32(3 /* server_build_id */); set => Accessor.SetUInt32(3 /* server_build_id */, value); }
    public uint ServerPopid
    { get => Accessor.GetUInt32(4 /* server_popid */); set => Accessor.SetUInt32(4 /* server_popid */, value); }
    private CMsgSource2VProfLiteReportImpl? _ServerProfile;
    public CMsgSource2VProfLiteReport ServerProfile
    { get { var instance = _ServerProfile ??= new CMsgSource2VProfLiteReportImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 10 /* server_profile */)); return instance; } }
    private IProtobufRepeatedFieldSubMessageType<CSource2Metrics_MatchPerfSummary_Notification_Client>? _Clients;
    public IProtobufRepeatedFieldSubMessageType<CSource2Metrics_MatchPerfSummary_Notification_Client> Clients
    { get => _Clients ??= new ProtobufRepeatedFieldSubMessageType<CSource2Metrics_MatchPerfSummary_Notification_Client>(Accessor, 11 /* clients */); }
    public string Map
    { get => Accessor.GetString(20 /* map */); set => Accessor.SetString(20 /* map */, value); }
}