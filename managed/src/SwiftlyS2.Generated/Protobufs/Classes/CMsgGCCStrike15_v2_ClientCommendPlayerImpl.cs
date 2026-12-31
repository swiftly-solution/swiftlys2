using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgGCCStrike15_v2_ClientCommendPlayerImpl : TypedProtobuf<CMsgGCCStrike15_v2_ClientCommendPlayer>, CMsgGCCStrike15_v2_ClientCommendPlayer
{
    public CMsgGCCStrike15_v2_ClientCommendPlayerImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public uint AccountId
    { get => Accessor.GetUInt32(1 /* account_id */); set => Accessor.SetUInt32(1 /* account_id */, value); }
    public ulong MatchId
    { get => Accessor.GetUInt64(8 /* match_id */); set => Accessor.SetUInt64(8 /* match_id */, value); }
    private PlayerCommendationInfoImpl? _Commendation;
    public PlayerCommendationInfo Commendation
    { get { var instance = _Commendation ??= new PlayerCommendationInfoImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 9 /* commendation */)); return instance; } }
    public uint Tokens
    { get => Accessor.GetUInt32(10 /* tokens */); set => Accessor.SetUInt32(10 /* tokens */, value); }
}