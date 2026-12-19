using SwiftlyS2.Core.GameEvents;
using SwiftlyS2.Shared.GameEvents;
using SwiftlyS2.Shared.SchemaDefinitions;
using SwiftlyS2.Shared.GameEventDefinitions;
using SwiftlyS2.Shared.Players;

namespace SwiftlyS2.Core.GameEventDefinitions;

// generated
/// <summary>
/// Event "clientside_reload_custom_econ"
/// </summary>
internal class EventClientsideReloadCustomEconImpl : GameEvent<EventClientsideReloadCustomEcon>, EventClientsideReloadCustomEcon
{

    public EventClientsideReloadCustomEconImpl(nint address) : base(address)
    {
    }

    public string SteamID
    { get => Accessor.GetString(0x763F9E0Cu /* steamid */); set => Accessor.SetString(0x763F9E0Cu /* steamid */, value); }
}
