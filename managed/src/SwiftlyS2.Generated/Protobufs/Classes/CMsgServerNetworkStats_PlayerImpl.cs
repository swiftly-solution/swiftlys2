using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgServerNetworkStats_PlayerImpl : TypedProtobuf<CMsgServerNetworkStats_Player>, CMsgServerNetworkStats_Player
{
    public CMsgServerNetworkStats_PlayerImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public ulong Steamid
    { get => Accessor.GetUInt64(1 /* steamid */); set => Accessor.SetUInt64(1 /* steamid */, value); }
    public string RemoteAddr
    { get => Accessor.GetString(2 /* remote_addr */); set => Accessor.SetString(2 /* remote_addr */, value); }
    public int PingAvgMs
    { get => Accessor.GetInt32(4 /* ping_avg_ms */); set => Accessor.SetInt32(4 /* ping_avg_ms */, value); }
    public float PacketLossPct
    { get => Accessor.GetFloat(5 /* packet_loss_pct */); set => Accessor.SetFloat(5 /* packet_loss_pct */, value); }
    public bool IsBot
    { get => Accessor.GetBool(6 /* is_bot */); set => Accessor.SetBool(6 /* is_bot */, value); }
    public float LossIn
    { get => Accessor.GetFloat(7 /* loss_in */); set => Accessor.SetFloat(7 /* loss_in */, value); }
    public float LossOut
    { get => Accessor.GetFloat(8 /* loss_out */); set => Accessor.SetFloat(8 /* loss_out */, value); }
    public int EngineLatencyMs
    { get => Accessor.GetInt32(9 /* engine_latency_ms */); set => Accessor.SetInt32(9 /* engine_latency_ms */, value); }
}