using SwiftlyS2.Core.GameEvents;
using SwiftlyS2.Shared.GameEvents;
using SwiftlyS2.Shared.SchemaDefinitions;
using SwiftlyS2.Shared.GameEventDefinitions;
using SwiftlyS2.Shared.Players;

namespace SwiftlyS2.Core.GameEventDefinitions;

// generated
/// <summary>
/// Event "player_full_update"
/// </summary>
internal class EventPlayerFullUpdateImpl : GameEvent<EventPlayerFullUpdate>, EventPlayerFullUpdate
{

    public EventPlayerFullUpdateImpl(nint address) : base(address)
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

    // Number of this full update
    public short Count
    { get => (short)Accessor.GetInt32(0x14B7FE5Du /* count */); set => Accessor.SetInt32(0x14B7FE5Du /* count */, value); }
}
