using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgGCCStrike15_ClientDeepStatsImpl : TypedProtobuf<CMsgGCCStrike15_ClientDeepStats>, CMsgGCCStrike15_ClientDeepStats
{
    public CMsgGCCStrike15_ClientDeepStatsImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public uint AccountId
    { get => Accessor.GetUInt32(1 /* account_id */); set => Accessor.SetUInt32(1 /* account_id */, value); }
    private CMsgGCCStrike15_ClientDeepStats_DeepStatsRangeImpl? _Range;
    public CMsgGCCStrike15_ClientDeepStats_DeepStatsRange Range
    { get { var instance = _Range ??= new CMsgGCCStrike15_ClientDeepStats_DeepStatsRangeImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 2 /* range */)); return instance; } }
    private IProtobufRepeatedFieldSubMessageType<CMsgGCCStrike15_ClientDeepStats_DeepStatsMatch>? _Matches;
    public IProtobufRepeatedFieldSubMessageType<CMsgGCCStrike15_ClientDeepStats_DeepStatsMatch> Matches
    { get => _Matches ??= new ProtobufRepeatedFieldSubMessageType<CMsgGCCStrike15_ClientDeepStats_DeepStatsMatch>(Accessor, 3 /* matches */); }
}