using SwiftlyS2.Core.GameEvents;
using SwiftlyS2.Shared.GameEvents;
using SwiftlyS2.Shared.SchemaDefinitions;
using SwiftlyS2.Shared.GameEventDefinitions;
using SwiftlyS2.Shared.Players;

namespace SwiftlyS2.Core.GameEventDefinitions;

// generated
/// <summary>
/// Event "item_pickup_failed"
/// </summary>
internal class EventItemPickupFailedImpl : GameEvent<EventItemPickupFailed>, EventItemPickupFailed
{

    public EventItemPickupFailedImpl(nint address) : base(address)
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

    public string Item
    { get => Accessor.GetString(0x31879AEAu /* item */); set => Accessor.SetString(0x31879AEAu /* item */, value); }

    public short Reason
    { get => (short)Accessor.GetInt32(0x41FE9153u /* reason */); set => Accessor.SetInt32(0x41FE9153u /* reason */, value); }

    public short Limit
    { get => (short)Accessor.GetInt32(0xB3F1D012u /* limit */); set => Accessor.SetInt32(0xB3F1D012u /* limit */, value); }
}
