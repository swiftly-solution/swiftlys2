using SwiftlyS2.Core.GameEvents;
using SwiftlyS2.Shared.GameEvents;
using SwiftlyS2.Shared.SchemaDefinitions;
using SwiftlyS2.Shared.GameEventDefinitions;
using SwiftlyS2.Shared.Players;

namespace SwiftlyS2.Core.GameEventDefinitions;

// generated
/// <summary>
/// Event "item_pickup"
/// </summary>
internal class EventItemPickupImpl : GameEvent<EventItemPickup>, EventItemPickup
{

    public EventItemPickupImpl(nint address) : base(address)
    {
    }

    public CCSPlayerController UserIdController
    { get => Accessor.GetPlayerController(0x3E7B804Bu /* userid */); }

    public CCSPlayerPawn UserIdPawn
    { get => Accessor.GetPlayerPawn(0x3E7B804Bu /* userid */); }

    public IPlayer? UserIdPlayer
    { get => Accessor.GetPlayer(0x3E7B804Bu /* userid */); }

    public int UserId
    { get => Accessor.GetInt32(0x3E7B804Bu /* userid */); set => Accessor.SetInt32(0x3E7B804Bu /* userid */, value); }

    // either a weapon such as 'tmp' or 'hegrenade', or an item such as 'nvgs'
    public string Item
    { get => Accessor.GetString(0x31879AEAu /* item */); set => Accessor.SetString(0x31879AEAu /* item */, value); }

    public bool Silent
    { get => Accessor.GetBool(0xEA7957B6u /* silent */); set => Accessor.SetBool(0xEA7957B6u /* silent */, value); }

    public int DefIndex
    { get => Accessor.GetInt32(0xC0E05D0Cu /* defindex */); set => Accessor.SetInt32(0xC0E05D0Cu /* defindex */, value); }
}
