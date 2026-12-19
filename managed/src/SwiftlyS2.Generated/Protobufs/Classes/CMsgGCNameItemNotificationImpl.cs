using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgGCNameItemNotificationImpl : TypedProtobuf<CMsgGCNameItemNotification>, CMsgGCNameItemNotification
{
    public CMsgGCNameItemNotificationImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public ulong PlayerSteamid
    { get => Accessor.GetUInt64(1 /* player_steamid */); set => Accessor.SetUInt64(1 /* player_steamid */, value); }
    public uint ItemDefIndex
    { get => Accessor.GetUInt32(2 /* item_def_index */); set => Accessor.SetUInt32(2 /* item_def_index */, value); }
    public string ItemNameCustom
    { get => Accessor.GetString(3 /* item_name_custom */); set => Accessor.SetString(3 /* item_name_custom */, value); }
}