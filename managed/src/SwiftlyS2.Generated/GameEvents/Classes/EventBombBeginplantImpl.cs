using SwiftlyS2.Core.GameEvents;
using SwiftlyS2.Shared.GameEvents;
using SwiftlyS2.Shared.SchemaDefinitions;
using SwiftlyS2.Shared.GameEventDefinitions;
using SwiftlyS2.Shared.Players;

namespace SwiftlyS2.Core.GameEventDefinitions;

// generated
/// <summary>
/// Event "bomb_beginplant"
/// </summary>
internal class EventBombBeginplantImpl : GameEvent<EventBombBeginplant>, EventBombBeginplant
{

    public EventBombBeginplantImpl(nint address) : base(address)
    {
    }

    // player who is planting the bomb
    public CCSPlayerController UserIdController
    { get => Accessor.GetPlayerController(0x3E7B804Bu /* userid */); }

    // player who is planting the bomb
    public CCSPlayerPawn UserIdPawn
    { get => Accessor.GetPlayerPawn(0x3E7B804Bu /* userid */); }

    // player who is planting the bomb
    public IPlayer? UserIdPlayer
    { get => Accessor.GetPlayer(0x3E7B804Bu /* userid */); }

    // player who is planting the bomb
    public int UserId
    { get => Accessor.GetInt32(0x3E7B804Bu /* userid */); set => Accessor.SetInt32(0x3E7B804Bu /* userid */, value); }

    // bombsite index
    public short Site
    { get => (short)Accessor.GetInt32(0x536A0810u /* site */); set => Accessor.SetInt32(0x536A0810u /* site */, value); }
}
