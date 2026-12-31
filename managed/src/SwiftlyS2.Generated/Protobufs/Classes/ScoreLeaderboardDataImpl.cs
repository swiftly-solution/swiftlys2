using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class ScoreLeaderboardDataImpl : TypedProtobuf<ScoreLeaderboardData>, ScoreLeaderboardData
{
    public ScoreLeaderboardDataImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public ulong QuestId
    { get => Accessor.GetUInt64(1 /* quest_id */); set => Accessor.SetUInt64(1 /* quest_id */, value); }
    public uint Score
    { get => Accessor.GetUInt32(2 /* score */); set => Accessor.SetUInt32(2 /* score */, value); }
    private IProtobufRepeatedFieldSubMessageType<ScoreLeaderboardData_AccountEntries>? _Accountentries;
    public IProtobufRepeatedFieldSubMessageType<ScoreLeaderboardData_AccountEntries> Accountentries
    { get => _Accountentries ??= new ProtobufRepeatedFieldSubMessageType<ScoreLeaderboardData_AccountEntries>(Accessor, 3 /* accountentries */); }
    private IProtobufRepeatedFieldSubMessageType<ScoreLeaderboardData_Entry>? _Matchentries;
    public IProtobufRepeatedFieldSubMessageType<ScoreLeaderboardData_Entry> Matchentries
    { get => _Matchentries ??= new ProtobufRepeatedFieldSubMessageType<ScoreLeaderboardData_Entry>(Accessor, 5 /* matchentries */); }
    public string LeaderboardName
    { get => Accessor.GetString(6 /* leaderboard_name */); set => Accessor.SetString(6 /* leaderboard_name */, value); }
}