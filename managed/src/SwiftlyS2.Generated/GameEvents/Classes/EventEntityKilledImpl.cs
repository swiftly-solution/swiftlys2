using SwiftlyS2.Core.GameEvents;
using SwiftlyS2.Shared.GameEvents;
using SwiftlyS2.Shared.SchemaDefinitions;
using SwiftlyS2.Shared.GameEventDefinitions;
using SwiftlyS2.Shared.Players;

namespace SwiftlyS2.Core.GameEventDefinitions;

// generated
/// <summary>
/// Event "entity_killed"
/// </summary>
internal class EventEntityKilledImpl : GameEvent<EventEntityKilled>, EventEntityKilled
{

    public EventEntityKilledImpl(nint address) : base(address)
    {
    }

    public int EntindexKilled
    { get => Accessor.GetInt32(0x9F9C40DDu /* entindex_killed */); set => Accessor.SetInt32(0x9F9C40DDu /* entindex_killed */, value); }

    public int EntindexAttacker
    { get => Accessor.GetInt32(0xEFCBE917u /* entindex_attacker */); set => Accessor.SetInt32(0xEFCBE917u /* entindex_attacker */, value); }

    public int EntindexInflictor
    { get => Accessor.GetInt32(0x867B49B4u /* entindex_inflictor */); set => Accessor.SetInt32(0x867B49B4u /* entindex_inflictor */, value); }

    public int DamageBits
    { get => Accessor.GetInt32(0x1960C1B6u /* damagebits */); set => Accessor.SetInt32(0x1960C1B6u /* damagebits */, value); }
}
