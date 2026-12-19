using SwiftlyS2.Core.GameEvents;
using SwiftlyS2.Shared.GameEvents;
using SwiftlyS2.Shared.SchemaDefinitions;
using SwiftlyS2.Shared.GameEventDefinitions;
using SwiftlyS2.Shared.Players;

namespace SwiftlyS2.Core.GameEventDefinitions;

// generated
/// <summary>
/// Event "hltv_status"
/// general HLTV status
/// </summary>
internal class EventHltvStatusImpl : GameEvent<EventHltvStatus>, EventHltvStatus
{

    public EventHltvStatusImpl(nint address) : base(address)
    {
    }

    // number of HLTV spectators
    public int Clients
    { get => Accessor.GetInt32(0x04CAC7BFu /* clients */); set => Accessor.SetInt32(0x04CAC7BFu /* clients */, value); }

    // number of HLTV slots
    public int Slots
    { get => Accessor.GetInt32(0x2868FD61u /* slots */); set => Accessor.SetInt32(0x2868FD61u /* slots */, value); }

    // number of HLTV proxies
    public short Proxies
    { get => (short)Accessor.GetInt32(0x45FC62A8u /* proxies */); set => Accessor.SetInt32(0x45FC62A8u /* proxies */, value); }

    // disptach master IP:port
    public string Master
    { get => Accessor.GetString(0xFA29CF3Du /* master */); set => Accessor.SetString(0xFA29CF3Du /* master */, value); }
}
