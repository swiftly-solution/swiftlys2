using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CSVCMsg_PacketEntitiesImpl : NetMessage<CSVCMsg_PacketEntities>, CSVCMsg_PacketEntities
{
    public CSVCMsg_PacketEntitiesImpl(nint handle, bool isManuallyAllocated) : base(handle, isManuallyAllocated)
    {
    }

    public int MaxEntries
    { get => Accessor.GetInt32(1 /* max_entries */); set => Accessor.SetInt32(1 /* max_entries */, value); }
    public int UpdatedEntries
    { get => Accessor.GetInt32(2 /* updated_entries */); set => Accessor.SetInt32(2 /* updated_entries */, value); }
    public bool LegacyIsDelta
    { get => Accessor.GetBool(3 /* legacy_is_delta */); set => Accessor.SetBool(3 /* legacy_is_delta */, value); }
    public bool UpdateBaseline
    { get => Accessor.GetBool(4 /* update_baseline */); set => Accessor.SetBool(4 /* update_baseline */, value); }
    public int Baseline
    { get => Accessor.GetInt32(5 /* baseline */); set => Accessor.SetInt32(5 /* baseline */, value); }
    public int DeltaFrom
    { get => Accessor.GetInt32(6 /* delta_from */); set => Accessor.SetInt32(6 /* delta_from */, value); }
    public byte[] EntityData
    { get => Accessor.GetBytes(7 /* entity_data */); set => Accessor.SetBytes(7 /* entity_data */, value); }
    public bool PendingFullFrame
    { get => Accessor.GetBool(8 /* pending_full_frame */); set => Accessor.SetBool(8 /* pending_full_frame */, value); }
    public uint ActiveSpawngroupHandle
    { get => Accessor.GetUInt32(9 /* active_spawngroup_handle */); set => Accessor.SetUInt32(9 /* active_spawngroup_handle */, value); }
    public uint MaxSpawngroupCreationsequence
    { get => Accessor.GetUInt32(10 /* max_spawngroup_creationsequence */); set => Accessor.SetUInt32(10 /* max_spawngroup_creationsequence */, value); }
    public uint LastCmdNumberExecuted
    { get => Accessor.GetUInt32(11 /* last_cmd_number_executed */); set => Accessor.SetUInt32(11 /* last_cmd_number_executed */, value); }
    public int LastCmdNumberRecvDelta
    { get => Accessor.GetInt32(17 /* last_cmd_number_recv_delta */); set => Accessor.SetInt32(17 /* last_cmd_number_recv_delta */, value); }
    public uint ServerTick
    { get => Accessor.GetUInt32(12 /* server_tick */); set => Accessor.SetUInt32(12 /* server_tick */, value); }
    public byte[] SerializedEntities
    { get => Accessor.GetBytes(13 /* serialized_entities */); set => Accessor.SetBytes(13 /* serialized_entities */, value); }
    private IProtobufRepeatedFieldSubMessageType<CSVCMsg_PacketEntities_alternate_baseline_t>? _AlternateBaselines;
    public IProtobufRepeatedFieldSubMessageType<CSVCMsg_PacketEntities_alternate_baseline_t> AlternateBaselines
    { get => _AlternateBaselines ??= new ProtobufRepeatedFieldSubMessageType<CSVCMsg_PacketEntities_alternate_baseline_t>(Accessor, 15 /* alternate_baselines */); }
    public uint HasPvsVisBitsDeprecated
    { get => Accessor.GetUInt32(16 /* has_pvs_vis_bits_deprecated */); set => Accessor.SetUInt32(16 /* has_pvs_vis_bits_deprecated */, value); }
    private IProtobufRepeatedFieldValueType<int>? _CmdRecvStatus;
    public IProtobufRepeatedFieldValueType<int> CmdRecvStatus
    { get => _CmdRecvStatus ??= new ProtobufRepeatedFieldValueType<int>(Accessor, 22 /* cmd_recv_status */); }
    private CSVCMsg_PacketEntities_non_transmitted_entities_tImpl? _NonTransmittedEntities;
    public CSVCMsg_PacketEntities_non_transmitted_entities_t NonTransmittedEntities
    { get { var instance = _NonTransmittedEntities ??= new CSVCMsg_PacketEntities_non_transmitted_entities_tImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 19 /* non_transmitted_entities */)); return instance; } }
    public uint CqStarvedCommandTicks
    { get => Accessor.GetUInt32(20 /* cq_starved_command_ticks */); set => Accessor.SetUInt32(20 /* cq_starved_command_ticks */, value); }
    public uint CqDiscardedCommandTicks
    { get => Accessor.GetUInt32(21 /* cq_discarded_command_ticks */); set => Accessor.SetUInt32(21 /* cq_discarded_command_ticks */, value); }
    private CSVCMsg_PacketEntities_outofpvs_entity_updates_tImpl? _OutofpvsEntityUpdates;
    public CSVCMsg_PacketEntities_outofpvs_entity_updates_t OutofpvsEntityUpdates
    { get { var instance = _OutofpvsEntityUpdates ??= new CSVCMsg_PacketEntities_outofpvs_entity_updates_tImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 23 /* outofpvs_entity_updates */)); return instance; } }
    public byte[] DevPadding
    { get => Accessor.GetBytes(999 /* dev_padding */); set => Accessor.SetBytes(999 /* dev_padding */, value); }
}