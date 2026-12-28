using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgLegacySource1ClientWelcomeImpl : TypedProtobuf<CMsgLegacySource1ClientWelcome>, CMsgLegacySource1ClientWelcome
{
    public CMsgLegacySource1ClientWelcomeImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public uint Version
    { get => Accessor.GetUInt32(1 /* version */); set => Accessor.SetUInt32(1 /* version */, value); }
    public byte[] GameData
    { get => Accessor.GetBytes(2 /* game_data */); set => Accessor.SetBytes(2 /* game_data */, value); }
    private IProtobufRepeatedFieldSubMessageType<CMsgSOCacheSubscribed>? _OutofdateSubscribedCaches;
    public IProtobufRepeatedFieldSubMessageType<CMsgSOCacheSubscribed> OutofdateSubscribedCaches
    { get => _OutofdateSubscribedCaches ??= new ProtobufRepeatedFieldSubMessageType<CMsgSOCacheSubscribed>(Accessor, 3 /* outofdate_subscribed_caches */); }
    private IProtobufRepeatedFieldSubMessageType<CMsgSOCacheSubscriptionCheck>? _UptodateSubscribedCaches;
    public IProtobufRepeatedFieldSubMessageType<CMsgSOCacheSubscriptionCheck> UptodateSubscribedCaches
    { get => _UptodateSubscribedCaches ??= new ProtobufRepeatedFieldSubMessageType<CMsgSOCacheSubscriptionCheck>(Accessor, 4 /* uptodate_subscribed_caches */); }
    private CMsgLegacySource1ClientWelcome_LocationImpl? _Location;
    public CMsgLegacySource1ClientWelcome_Location Location
    { get { var instance = _Location ??= new CMsgLegacySource1ClientWelcome_LocationImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 5 /* location */)); return instance; } }
    public byte[] GameData2
    { get => Accessor.GetBytes(6 /* game_data2 */); set => Accessor.SetBytes(6 /* game_data2 */, value); }
    public uint Rtime32GcWelcomeTimestamp
    { get => Accessor.GetUInt32(7 /* rtime32_gc_welcome_timestamp */); set => Accessor.SetUInt32(7 /* rtime32_gc_welcome_timestamp */, value); }
    public uint Currency
    { get => Accessor.GetUInt32(8 /* currency */); set => Accessor.SetUInt32(8 /* currency */, value); }
    public uint Balance
    { get => Accessor.GetUInt32(9 /* balance */); set => Accessor.SetUInt32(9 /* balance */, value); }
    public string BalanceUrl
    { get => Accessor.GetString(10 /* balance_url */); set => Accessor.SetString(10 /* balance_url */, value); }
    public string TxnCountryCode
    { get => Accessor.GetString(11 /* txn_country_code */); set => Accessor.SetString(11 /* txn_country_code */, value); }
}