using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgPlayerInfoImpl : TypedProtobuf<CMsgPlayerInfo>, CMsgPlayerInfo
{
    public CMsgPlayerInfoImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public string Name
    { get => Accessor.GetString(1 /* name */); set => Accessor.SetString(1 /* name */, value); }
    public ulong Xuid
    { get => Accessor.GetUInt64(2 /* xuid */); set => Accessor.SetUInt64(2 /* xuid */, value); }
    public int Userid
    { get => Accessor.GetInt32(3 /* userid */); set => Accessor.SetInt32(3 /* userid */, value); }
    public ulong Steamid
    { get => Accessor.GetUInt64(4 /* steamid */); set => Accessor.SetUInt64(4 /* steamid */, value); }
    public bool Fakeplayer
    { get => Accessor.GetBool(5 /* fakeplayer */); set => Accessor.SetBool(5 /* fakeplayer */, value); }
    public bool Ishltv
    { get => Accessor.GetBool(6 /* ishltv */); set => Accessor.SetBool(6 /* ishltv */, value); }
    public bool ClanMember
    { get => Accessor.GetBool(9 /* clan_member */); set => Accessor.SetBool(9 /* clan_member */, value); }
    public bool ClanOfficer
    { get => Accessor.GetBool(10 /* clan_officer */); set => Accessor.SetBool(10 /* clan_officer */, value); }
}