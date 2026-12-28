using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CBaseUserCmdPBImpl : TypedProtobuf<CBaseUserCmdPB>, CBaseUserCmdPB
{
    public CBaseUserCmdPBImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public int LegacyCommandNumber
    { get => Accessor.GetInt32(1 /* legacy_command_number */); set => Accessor.SetInt32(1 /* legacy_command_number */, value); }
    public int ClientTick
    { get => Accessor.GetInt32(2 /* client_tick */); set => Accessor.SetInt32(2 /* client_tick */, value); }
    public uint PredictionOffsetTicksX256
    { get => Accessor.GetUInt32(17 /* prediction_offset_ticks_x256 */); set => Accessor.SetUInt32(17 /* prediction_offset_ticks_x256 */, value); }
    private CInButtonStatePBImpl? _ButtonsPb;
    public CInButtonStatePB ButtonsPb
    { get { var instance = _ButtonsPb ??= new CInButtonStatePBImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 3 /* buttons_pb */)); return instance; } }
    public QAngle Viewangles
    { get => Accessor.GetQAngle(4 /* viewangles */); set => Accessor.SetQAngle(4 /* viewangles */, value); }
    public float Forwardmove
    { get => Accessor.GetFloat(5 /* forwardmove */); set => Accessor.SetFloat(5 /* forwardmove */, value); }
    public float Leftmove
    { get => Accessor.GetFloat(6 /* leftmove */); set => Accessor.SetFloat(6 /* leftmove */, value); }
    public float Upmove
    { get => Accessor.GetFloat(7 /* upmove */); set => Accessor.SetFloat(7 /* upmove */, value); }
    public int Impulse
    { get => Accessor.GetInt32(8 /* impulse */); set => Accessor.SetInt32(8 /* impulse */, value); }
    public int Weaponselect
    { get => Accessor.GetInt32(9 /* weaponselect */); set => Accessor.SetInt32(9 /* weaponselect */, value); }
    public int RandomSeed
    { get => Accessor.GetInt32(10 /* random_seed */); set => Accessor.SetInt32(10 /* random_seed */, value); }
    public int Mousedx
    { get => Accessor.GetInt32(11 /* mousedx */); set => Accessor.SetInt32(11 /* mousedx */, value); }
    public int Mousedy
    { get => Accessor.GetInt32(12 /* mousedy */); set => Accessor.SetInt32(12 /* mousedy */, value); }
    public uint PawnEntityHandle
    { get => Accessor.GetUInt32(14 /* pawn_entity_handle */); set => Accessor.SetUInt32(14 /* pawn_entity_handle */, value); }
    private IProtobufRepeatedFieldSubMessageType<CSubtickMoveStep>? _SubtickMoves;
    public IProtobufRepeatedFieldSubMessageType<CSubtickMoveStep> SubtickMoves
    { get => _SubtickMoves ??= new ProtobufRepeatedFieldSubMessageType<CSubtickMoveStep>(Accessor, 18 /* subtick_moves */); }
    public byte[] MoveCrc
    { get => Accessor.GetBytes(19 /* move_crc */); set => Accessor.SetBytes(19 /* move_crc */, value); }
    public uint ConsumedServerAngleChanges
    { get => Accessor.GetUInt32(20 /* consumed_server_angle_changes */); set => Accessor.SetUInt32(20 /* consumed_server_angle_changes */, value); }
    public int CmdFlags
    { get => Accessor.GetInt32(21 /* cmd_flags */); set => Accessor.SetInt32(21 /* cmd_flags */, value); }
    private CBaseUserCmdExecutionNotesImpl? _ExecutionNotes;
    public CBaseUserCmdExecutionNotes ExecutionNotes
    { get { var instance = _ExecutionNotes ??= new CBaseUserCmdExecutionNotesImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 22 /* execution_notes */)); return instance; } }
}