using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgServerNetworkStatsImpl : TypedProtobuf<CMsgServerNetworkStats>, CMsgServerNetworkStats
{
    public CMsgServerNetworkStatsImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public bool Dedicated
    { get => Accessor.GetBool(1 /* dedicated */); set => Accessor.SetBool(1 /* dedicated */, value); }
    public int CpuUsage
    { get => Accessor.GetInt32(2 /* cpu_usage */); set => Accessor.SetInt32(2 /* cpu_usage */, value); }
    public int MemoryUsedMb
    { get => Accessor.GetInt32(3 /* memory_used_mb */); set => Accessor.SetInt32(3 /* memory_used_mb */, value); }
    public int MemoryFreeMb
    { get => Accessor.GetInt32(4 /* memory_free_mb */); set => Accessor.SetInt32(4 /* memory_free_mb */, value); }
    public int Uptime
    { get => Accessor.GetInt32(5 /* uptime */); set => Accessor.SetInt32(5 /* uptime */, value); }
    public int SpawnCount
    { get => Accessor.GetInt32(6 /* spawn_count */); set => Accessor.SetInt32(6 /* spawn_count */, value); }
    public int NumClients
    { get => Accessor.GetInt32(8 /* num_clients */); set => Accessor.SetInt32(8 /* num_clients */, value); }
    public int NumBots
    { get => Accessor.GetInt32(9 /* num_bots */); set => Accessor.SetInt32(9 /* num_bots */, value); }
    public int NumSpectators
    { get => Accessor.GetInt32(10 /* num_spectators */); set => Accessor.SetInt32(10 /* num_spectators */, value); }
    public int NumTvRelays
    { get => Accessor.GetInt32(11 /* num_tv_relays */); set => Accessor.SetInt32(11 /* num_tv_relays */, value); }
    public float Fps
    { get => Accessor.GetFloat(12 /* fps */); set => Accessor.SetFloat(12 /* fps */, value); }
    private IProtobufRepeatedFieldSubMessageType<CMsgServerNetworkStats_Port>? _Ports;
    public IProtobufRepeatedFieldSubMessageType<CMsgServerNetworkStats_Port> Ports
    { get => _Ports ??= new ProtobufRepeatedFieldSubMessageType<CMsgServerNetworkStats_Port>(Accessor, 17 /* ports */); }
    public float AvgPingMs
    { get => Accessor.GetFloat(18 /* avg_ping_ms */); set => Accessor.SetFloat(18 /* avg_ping_ms */, value); }
    public float AvgEngineLatencyOut
    { get => Accessor.GetFloat(19 /* avg_engine_latency_out */); set => Accessor.SetFloat(19 /* avg_engine_latency_out */, value); }
    public float AvgPacketsOut
    { get => Accessor.GetFloat(20 /* avg_packets_out */); set => Accessor.SetFloat(20 /* avg_packets_out */, value); }
    public float AvgPacketsIn
    { get => Accessor.GetFloat(21 /* avg_packets_in */); set => Accessor.SetFloat(21 /* avg_packets_in */, value); }
    public float AvgLossOut
    { get => Accessor.GetFloat(22 /* avg_loss_out */); set => Accessor.SetFloat(22 /* avg_loss_out */, value); }
    public float AvgLossIn
    { get => Accessor.GetFloat(23 /* avg_loss_in */); set => Accessor.SetFloat(23 /* avg_loss_in */, value); }
    public float AvgDataOut
    { get => Accessor.GetFloat(24 /* avg_data_out */); set => Accessor.SetFloat(24 /* avg_data_out */, value); }
    public float AvgDataIn
    { get => Accessor.GetFloat(25 /* avg_data_in */); set => Accessor.SetFloat(25 /* avg_data_in */, value); }
    public ulong TotalDataIn
    { get => Accessor.GetUInt64(26 /* total_data_in */); set => Accessor.SetUInt64(26 /* total_data_in */, value); }
    public ulong TotalPacketsIn
    { get => Accessor.GetUInt64(27 /* total_packets_in */); set => Accessor.SetUInt64(27 /* total_packets_in */, value); }
    public ulong TotalDataOut
    { get => Accessor.GetUInt64(28 /* total_data_out */); set => Accessor.SetUInt64(28 /* total_data_out */, value); }
    public ulong TotalPacketsOut
    { get => Accessor.GetUInt64(29 /* total_packets_out */); set => Accessor.SetUInt64(29 /* total_packets_out */, value); }
    private IProtobufRepeatedFieldSubMessageType<CMsgServerNetworkStats_Player>? _Players;
    public IProtobufRepeatedFieldSubMessageType<CMsgServerNetworkStats_Player> Players
    { get => _Players ??= new ProtobufRepeatedFieldSubMessageType<CMsgServerNetworkStats_Player>(Accessor, 30 /* players */); }
}