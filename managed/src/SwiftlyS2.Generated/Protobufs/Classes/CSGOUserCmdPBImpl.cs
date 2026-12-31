using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CSGOUserCmdPBImpl : TypedProtobuf<CSGOUserCmdPB>, CSGOUserCmdPB
{
    public CSGOUserCmdPBImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    private CBaseUserCmdPBImpl? _Base;
    public CBaseUserCmdPB Base
    { get { var instance = _Base ??= new CBaseUserCmdPBImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 1 /* base */)); return instance; } }
    private IProtobufRepeatedFieldSubMessageType<CSGOInputHistoryEntryPB>? _InputHistory;
    public IProtobufRepeatedFieldSubMessageType<CSGOInputHistoryEntryPB> InputHistory
    { get => _InputHistory ??= new ProtobufRepeatedFieldSubMessageType<CSGOInputHistoryEntryPB>(Accessor, 2 /* input_history */); }
    public int Attack1StartHistoryIndex
    { get => Accessor.GetInt32(6 /* attack1_start_history_index */); set => Accessor.SetInt32(6 /* attack1_start_history_index */, value); }
    public int Attack2StartHistoryIndex
    { get => Accessor.GetInt32(7 /* attack2_start_history_index */); set => Accessor.SetInt32(7 /* attack2_start_history_index */, value); }
    public bool LeftHandDesired
    { get => Accessor.GetBool(9 /* left_hand_desired */); set => Accessor.SetBool(9 /* left_hand_desired */, value); }
    public bool IsPredictingBodyShotFx
    { get => Accessor.GetBool(11 /* is_predicting_body_shot_fx */); set => Accessor.SetBool(11 /* is_predicting_body_shot_fx */, value); }
    public bool IsPredictingHeadShotFx
    { get => Accessor.GetBool(12 /* is_predicting_head_shot_fx */); set => Accessor.SetBool(12 /* is_predicting_head_shot_fx */, value); }
    public bool IsPredictingKillRagdolls
    { get => Accessor.GetBool(13 /* is_predicting_kill_ragdolls */); set => Accessor.SetBool(13 /* is_predicting_kill_ragdolls */, value); }
}