using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class MLGameStateImpl : TypedProtobuf<MLGameState>, MLGameState
{
    public MLGameStateImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    private MLMatchStateImpl? _Match;
    public MLMatchState Match
    { get { var instance = _Match ??= new MLMatchStateImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 1 /* match */)); return instance; } }
    private MLRoundStateImpl? _Round;
    public MLRoundState Round
    { get { var instance = _Round ??= new MLRoundStateImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 2 /* round */)); return instance; } }
    private IProtobufRepeatedFieldSubMessageType<MLPlayerState>? _Players;
    public IProtobufRepeatedFieldSubMessageType<MLPlayerState> Players
    { get => _Players ??= new ProtobufRepeatedFieldSubMessageType<MLPlayerState>(Accessor, 3 /* players */); }
}