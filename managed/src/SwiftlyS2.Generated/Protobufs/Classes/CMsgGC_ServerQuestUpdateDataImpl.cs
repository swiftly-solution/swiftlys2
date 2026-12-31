using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgGC_ServerQuestUpdateDataImpl : TypedProtobuf<CMsgGC_ServerQuestUpdateData>, CMsgGC_ServerQuestUpdateData
{
    public CMsgGC_ServerQuestUpdateDataImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    private IProtobufRepeatedFieldSubMessageType<PlayerQuestData>? _PlayerQuestData;
    public IProtobufRepeatedFieldSubMessageType<PlayerQuestData> PlayerQuestData
    { get => _PlayerQuestData ??= new ProtobufRepeatedFieldSubMessageType<PlayerQuestData>(Accessor, 1 /* player_quest_data */); }
    public byte[] BinaryData
    { get => Accessor.GetBytes(2 /* binary_data */); set => Accessor.SetBytes(2 /* binary_data */, value); }
    public uint MmGameMode
    { get => Accessor.GetUInt32(3 /* mm_game_mode */); set => Accessor.SetUInt32(3 /* mm_game_mode */, value); }
    private ScoreLeaderboardDataImpl? _Missionlbsdata;
    public ScoreLeaderboardData Missionlbsdata
    { get { var instance = _Missionlbsdata ??= new ScoreLeaderboardDataImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 4 /* missionlbsdata */)); return instance; } }
    public uint Flags
    { get => Accessor.GetUInt32(5 /* flags */); set => Accessor.SetUInt32(5 /* flags */, value); }
}