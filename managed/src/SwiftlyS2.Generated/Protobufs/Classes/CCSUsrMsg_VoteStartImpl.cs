using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CCSUsrMsg_VoteStartImpl : NetMessage<CCSUsrMsg_VoteStart>, CCSUsrMsg_VoteStart
{
    public CCSUsrMsg_VoteStartImpl(nint handle, bool isManuallyAllocated) : base(handle, isManuallyAllocated)
    {
    }

    public int Team
    { get => Accessor.GetInt32(1 /* team */); set => Accessor.SetInt32(1 /* team */, value); }
    public int PlayerSlot
    { get => Accessor.GetInt32(2 /* player_slot */); set => Accessor.SetInt32(2 /* player_slot */, value); }
    public int VoteType
    { get => Accessor.GetInt32(3 /* vote_type */); set => Accessor.SetInt32(3 /* vote_type */, value); }
    public string DispStr
    { get => Accessor.GetString(4 /* disp_str */); set => Accessor.SetString(4 /* disp_str */, value); }
    public string DetailsStr
    { get => Accessor.GetString(5 /* details_str */); set => Accessor.SetString(5 /* details_str */, value); }
    public string OtherTeamStr
    { get => Accessor.GetString(6 /* other_team_str */); set => Accessor.SetString(6 /* other_team_str */, value); }
    public bool IsYesNoVote
    { get => Accessor.GetBool(7 /* is_yes_no_vote */); set => Accessor.SetBool(7 /* is_yes_no_vote */, value); }
    public int PlayerSlotTarget
    { get => Accessor.GetInt32(8 /* player_slot_target */); set => Accessor.SetInt32(8 /* player_slot_target */, value); }
}