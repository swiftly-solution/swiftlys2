using SwiftlyS2.Core.GameEvents;
using SwiftlyS2.Shared.GameEvents;
using SwiftlyS2.Shared.SchemaDefinitions;
using SwiftlyS2.Shared.GameEventDefinitions;
using SwiftlyS2.Shared.Players;

namespace SwiftlyS2.Core.GameEventDefinitions;

// generated
/// <summary>
/// Event "player_info"
/// a player changed his name
/// </summary>
internal class EventPlayerInfoImpl : GameEvent<EventPlayerInfo>, EventPlayerInfo
{

    public EventPlayerInfoImpl(nint address) : base(address)
    {
    }

    // player name
    public string Name
    { get => Accessor.GetString(0x70E8F456u /* name */); set => Accessor.SetString(0x70E8F456u /* name */, value); }

    // user ID on server (unique on server)
    public CCSPlayerController UserIdController
    { get => Accessor.GetPlayerController(0x3E7B804Bu /* userid */); }

    // user ID on server (unique on server)
    public CCSPlayerPawn UserIdPawn
    { get => Accessor.GetPlayerPawn(0x3E7B804Bu /* userid */); }

    // user ID on server (unique on server)
    public IPlayer? UserIdPlayer
    { get => Accessor.GetPlayer(0x3E7B804Bu /* userid */); }

    // user ID on server (unique on server)
    public int UserId
    { get => Accessor.GetInt32(0x3E7B804Bu /* userid */); set => Accessor.SetInt32(0x3E7B804Bu /* userid */, value); }

    // player network (i.e steam) id
    public ulong SteamID
    { get => Accessor.GetUInt64(0x763F9E0Cu /* steamid */); set => Accessor.SetUInt64(0x763F9E0Cu /* steamid */, value); }

    // true if player is a AI bot
    public bool Bot
    { get => Accessor.GetBool(0xB22D95D3u /* bot */); set => Accessor.SetBool(0xB22D95D3u /* bot */, value); }
}
