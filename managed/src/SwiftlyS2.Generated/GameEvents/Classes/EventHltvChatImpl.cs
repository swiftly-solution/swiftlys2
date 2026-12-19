using SwiftlyS2.Core.GameEvents;
using SwiftlyS2.Shared.GameEvents;
using SwiftlyS2.Shared.SchemaDefinitions;
using SwiftlyS2.Shared.GameEventDefinitions;
using SwiftlyS2.Shared.Players;

namespace SwiftlyS2.Core.GameEventDefinitions;

// generated
/// <summary>
/// Event "hltv_chat"
/// a HLTV chat msg sent by spectators
/// </summary>
internal class EventHltvChatImpl : GameEvent<EventHltvChat>, EventHltvChat
{

    public EventHltvChatImpl(nint address) : base(address)
    {
    }

    public string Text
    { get => Accessor.GetString(0x1DA5E0B4u /* text */); set => Accessor.SetString(0x1DA5E0B4u /* text */, value); }

    // steam id
    public ulong SteamID
    { get => Accessor.GetUInt64(0x763F9E0Cu /* steamID */); set => Accessor.SetUInt64(0x763F9E0Cu /* steamID */, value); }
}
