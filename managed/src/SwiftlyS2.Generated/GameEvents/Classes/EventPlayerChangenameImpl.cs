using SwiftlyS2.Core.GameEvents;
using SwiftlyS2.Shared.GameEvents;
using SwiftlyS2.Shared.SchemaDefinitions;
using SwiftlyS2.Shared.GameEventDefinitions;
using SwiftlyS2.Shared.Players;

namespace SwiftlyS2.Core.GameEventDefinitions;

// generated
/// <summary>
/// Event "player_changename"
/// </summary>
internal class EventPlayerChangenameImpl : GameEvent<EventPlayerChangename>, EventPlayerChangename
{

    public EventPlayerChangenameImpl(nint address) : base(address)
    {
    }

    // user ID on server
    public CCSPlayerController UserIdController
    { get => Accessor.GetPlayerController(0x3E7B804Bu /* userid */); }

    // user ID on server
    public CCSPlayerPawn UserIdPawn
    { get => Accessor.GetPlayerPawn(0x3E7B804Bu /* userid */); }

    // user ID on server
    public IPlayer? UserIdPlayer
    { get => Accessor.GetPlayer(0x3E7B804Bu /* userid */); }

    // user ID on server
    public int UserId
    { get => Accessor.GetInt32(0x3E7B804Bu /* userid */); set => Accessor.SetInt32(0x3E7B804Bu /* userid */, value); }

    // players old (current) name
    public string OldName
    { get => Accessor.GetString(0x54F66FFDu /* oldname */); set => Accessor.SetString(0x54F66FFDu /* oldname */, value); }

    // players new name
    public string NewName
    { get => Accessor.GetString(0xE8E833E7u /* newname */); set => Accessor.SetString(0xE8E833E7u /* newname */, value); }
}
