using SwiftlyS2.Core.GameEvents;
using SwiftlyS2.Shared.GameEvents;
using SwiftlyS2.Shared.SchemaDefinitions;
using SwiftlyS2.Shared.GameEventDefinitions;
using SwiftlyS2.Shared.Players;

namespace SwiftlyS2.Core.GameEventDefinitions;

// generated
/// <summary>
/// Event "game_start"
/// a new game starts
/// </summary>
internal class EventGameStartImpl : GameEvent<EventGameStart>, EventGameStart
{

    public EventGameStartImpl(nint address) : base(address)
    {
    }

    // max round
    public int RoundsLimit
    { get => Accessor.GetInt32(0x24C9D3CEu /* roundslimit */); set => Accessor.SetInt32(0x24C9D3CEu /* roundslimit */, value); }

    // time limit
    public int TimeLimit
    { get => Accessor.GetInt32(0x75DB3EB2u /* timelimit */); set => Accessor.SetInt32(0x75DB3EB2u /* timelimit */, value); }

    // frag limit
    public int FragLimit
    { get => Accessor.GetInt32(0x8F50D957u /* fraglimit */); set => Accessor.SetInt32(0x8F50D957u /* fraglimit */, value); }

    // round objective
    public string Objective
    { get => Accessor.GetString(0xE9CB6A0Bu /* objective */); set => Accessor.SetString(0xE9CB6A0Bu /* objective */, value); }
}
