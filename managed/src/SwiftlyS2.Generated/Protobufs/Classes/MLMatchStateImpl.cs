using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class MLMatchStateImpl : TypedProtobuf<MLMatchState>, MLMatchState
{
    public MLMatchStateImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public string GameMode
    { get => Accessor.GetString(1 /* game_mode */); set => Accessor.SetString(1 /* game_mode */, value); }
    public string Phase
    { get => Accessor.GetString(2 /* phase */); set => Accessor.SetString(2 /* phase */, value); }
    public int Round
    { get => Accessor.GetInt32(3 /* round */); set => Accessor.SetInt32(3 /* round */, value); }
    public int ScoreCt
    { get => Accessor.GetInt32(4 /* score_ct */); set => Accessor.SetInt32(4 /* score_ct */, value); }
    public int ScoreT
    { get => Accessor.GetInt32(5 /* score_t */); set => Accessor.SetInt32(5 /* score_t */, value); }
}