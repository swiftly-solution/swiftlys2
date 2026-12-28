using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class PlayerQuestDataImpl : TypedProtobuf<PlayerQuestData>, PlayerQuestData
{
    public PlayerQuestDataImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public uint QuesterAccountId
    { get => Accessor.GetUInt32(1 /* quester_account_id */); set => Accessor.SetUInt32(1 /* quester_account_id */, value); }
    private IProtobufRepeatedFieldSubMessageType<PlayerQuestData_QuestItemData>? _QuestItemData;
    public IProtobufRepeatedFieldSubMessageType<PlayerQuestData_QuestItemData> QuestItemData
    { get => _QuestItemData ??= new ProtobufRepeatedFieldSubMessageType<PlayerQuestData_QuestItemData>(Accessor, 2 /* quest_item_data */); }
    private IProtobufRepeatedFieldSubMessageType<XpProgressData>? _XpProgressData;
    public IProtobufRepeatedFieldSubMessageType<XpProgressData> XpProgressData
    { get => _XpProgressData ??= new ProtobufRepeatedFieldSubMessageType<XpProgressData>(Accessor, 3 /* xp_progress_data */); }
    public uint TimePlayed
    { get => Accessor.GetUInt32(4 /* time_played */); set => Accessor.SetUInt32(4 /* time_played */, value); }
    public uint MmGameMode
    { get => Accessor.GetUInt32(5 /* mm_game_mode */); set => Accessor.SetUInt32(5 /* mm_game_mode */, value); }
    private IProtobufRepeatedFieldSubMessageType<MatchEndItemUpdates>? _ItemUpdates;
    public IProtobufRepeatedFieldSubMessageType<MatchEndItemUpdates> ItemUpdates
    { get => _ItemUpdates ??= new ProtobufRepeatedFieldSubMessageType<MatchEndItemUpdates>(Accessor, 6 /* item_updates */); }
    public bool OperationPointsEligible
    { get => Accessor.GetBool(7 /* operation_points_eligible */); set => Accessor.SetBool(7 /* operation_points_eligible */, value); }
    private IProtobufRepeatedFieldSubMessageType<CMsgCsgoSteamUserStatChange>? _Userstatchanges;
    public IProtobufRepeatedFieldSubMessageType<CMsgCsgoSteamUserStatChange> Userstatchanges
    { get => _Userstatchanges ??= new ProtobufRepeatedFieldSubMessageType<CMsgCsgoSteamUserStatChange>(Accessor, 8 /* userstatchanges */); }
}