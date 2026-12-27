using SwiftlyS2.Core.GameEvents;
using SwiftlyS2.Shared.GameEvents;
using SwiftlyS2.Shared.SchemaDefinitions;
using SwiftlyS2.Shared.GameEventDefinitions;
using SwiftlyS2.Shared.Players;

namespace SwiftlyS2.Core.GameEventDefinitions;

// generated
/// <summary>
/// Event "player_chat"
/// a public player chat
/// </summary>
internal class EventPlayerChatImpl : GameEvent<EventPlayerChat>, EventPlayerChat
{

    public EventPlayerChatImpl(nint address) : base(address)
    {
    }

    // true if team only chat
    public bool TeamOnly
    { get => Accessor.GetBool(0x57D4AAEAu /* teamonly */); set => Accessor.SetBool(0x57D4AAEAu /* teamonly */, value); }

    // chatting player
    public CCSPlayerController UserIdController
    { get => Accessor.GetPlayerController(0x3E7B804Bu /* userid */); }

    // chatting player
    public CCSPlayerPawn UserIdPawn
    { get => Accessor.GetPlayerPawn(0x3E7B804Bu /* userid */); }

    // chatting player
    public IPlayer? UserIdPlayer
    { get => Accessor.GetPlayer(0x3E7B804Bu /* userid */); }

    // chatting player
    public int UserId
    { get => Accessor.GetInt32(0x3E7B804Bu /* userid */); set => Accessor.SetInt32(0x3E7B804Bu /* userid */, value); }

    // chatting player ID
    public short Playerid
    { get => (short)Accessor.GetInt32(0x794AF1DEu /* playerid */); set => Accessor.SetInt32(0x794AF1DEu /* playerid */, value); }

    // chat text
    public string Text
    { get => Accessor.GetString(0x1DA5E0B4u /* text */); set => Accessor.SetString(0x1DA5E0B4u /* text */, value); }
}
