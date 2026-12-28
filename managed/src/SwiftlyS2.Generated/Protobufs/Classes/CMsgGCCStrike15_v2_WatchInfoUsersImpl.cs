using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgGCCStrike15_v2_WatchInfoUsersImpl : TypedProtobuf<CMsgGCCStrike15_v2_WatchInfoUsers>, CMsgGCCStrike15_v2_WatchInfoUsers
{
    public CMsgGCCStrike15_v2_WatchInfoUsersImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public uint RequestId
    { get => Accessor.GetUInt32(1 /* request_id */); set => Accessor.SetUInt32(1 /* request_id */, value); }
    private IProtobufRepeatedFieldValueType<uint>? _AccountIds;
    public IProtobufRepeatedFieldValueType<uint> AccountIds
    { get => _AccountIds ??= new ProtobufRepeatedFieldValueType<uint>(Accessor, 2 /* account_ids */); }
    private IProtobufRepeatedFieldSubMessageType<WatchableMatchInfo>? _WatchableMatchInfos;
    public IProtobufRepeatedFieldSubMessageType<WatchableMatchInfo> WatchableMatchInfos
    { get => _WatchableMatchInfos ??= new ProtobufRepeatedFieldSubMessageType<WatchableMatchInfo>(Accessor, 3 /* watchable_match_infos */); }
    public uint ExtendedTimeout
    { get => Accessor.GetUInt32(5 /* extended_timeout */); set => Accessor.SetUInt32(5 /* extended_timeout */, value); }
}