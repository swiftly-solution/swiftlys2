using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CGameInfoImpl : TypedProtobuf<CGameInfo>, CGameInfo
{
    public CGameInfoImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    private CGameInfo_CDotaGameInfoImpl? _Dota;
    public CGameInfo_CDotaGameInfo Dota
    { get { var instance = _Dota ??= new CGameInfo_CDotaGameInfoImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 4 /* dota */)); return instance; } }
    private CGameInfo_CCSGameInfoImpl? _Cs;
    public CGameInfo_CCSGameInfo Cs
    { get { var instance = _Cs ??= new CGameInfo_CCSGameInfoImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 5 /* cs */)); return instance; } }
}