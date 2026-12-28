using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgGCCStrike15_ClientDeepStats_DeepStatsMatchImpl : TypedProtobuf<CMsgGCCStrike15_ClientDeepStats_DeepStatsMatch>, CMsgGCCStrike15_ClientDeepStats_DeepStatsMatch
{
    public CMsgGCCStrike15_ClientDeepStats_DeepStatsMatchImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    private DeepPlayerStatsEntryImpl? _Player;
    public DeepPlayerStatsEntry Player
    { get { var instance = _Player ??= new DeepPlayerStatsEntryImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 1 /* player */)); return instance; } }
    private IProtobufRepeatedFieldSubMessageType<DeepPlayerMatchEvent>? _Events;
    public IProtobufRepeatedFieldSubMessageType<DeepPlayerMatchEvent> Events
    { get => _Events ??= new ProtobufRepeatedFieldSubMessageType<DeepPlayerMatchEvent>(Accessor, 2 /* events */); }
}