using SwiftlyS2.Core.GameEvents;
using SwiftlyS2.Shared.GameEvents;
using SwiftlyS2.Shared.SchemaDefinitions;
using SwiftlyS2.Shared.GameEventDefinitions;
using SwiftlyS2.Shared.Players;

namespace SwiftlyS2.Core.GameEventDefinitions;

// generated
/// <summary>
/// Event "item_purchase"
/// </summary>
internal class EventItemPurchaseImpl : GameEvent<EventItemPurchase>, EventItemPurchase
{

    public EventItemPurchaseImpl(nint address) : base(address)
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

    public short Team
    { get => (short)Accessor.GetInt32(0xCEF285B0u /* team */); set => Accessor.SetInt32(0xCEF285B0u /* team */, value); }

    public short LoadOut
    { get => (short)Accessor.GetInt32(0x569932ECu /* loadout */); set => Accessor.SetInt32(0x569932ECu /* loadout */, value); }

    public string Weapon
    { get => Accessor.GetString(0xEBDE2B13u /* weapon */); set => Accessor.SetString(0xEBDE2B13u /* weapon */, value); }
}
