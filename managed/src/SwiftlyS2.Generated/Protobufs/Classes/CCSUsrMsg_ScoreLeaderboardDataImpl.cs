using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CCSUsrMsg_ScoreLeaderboardDataImpl : NetMessage<CCSUsrMsg_ScoreLeaderboardData>, CCSUsrMsg_ScoreLeaderboardData
{
    public CCSUsrMsg_ScoreLeaderboardDataImpl(nint handle, bool isManuallyAllocated) : base(handle, isManuallyAllocated)
    {
    }

    private ScoreLeaderboardDataImpl? _Data;
    public ScoreLeaderboardData Data
    { get { var instance = _Data ??= new ScoreLeaderboardDataImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 1 /* data */)); return instance; } }
}