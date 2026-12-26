using SwiftlyS2.Core.GameEvents;
using SwiftlyS2.Shared.GameEvents;
using SwiftlyS2.Shared.SchemaDefinitions;
using SwiftlyS2.Shared.GameEventDefinitions;
using SwiftlyS2.Shared.Players;

namespace SwiftlyS2.Core.GameEventDefinitions;

// generated
/// <summary>
/// Event "bot_takeover"
/// </summary>
internal class EventBotTakeoverImpl : GameEvent<EventBotTakeover>, EventBotTakeover
{

    public EventBotTakeoverImpl(nint address) : base(address)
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

    public CCSPlayerController BotIDController
    { get => Accessor.GetPlayerController(0x404E08ABu /* botid */); }

    public CCSPlayerPawn BotIDPawn
    { get => Accessor.GetPlayerPawn(0x404E08ABu /* botid */); }

    public IPlayer? BotIDPlayer
    { get => Accessor.GetPlayer(0x404E08ABu /* botid */); }

    public int BotID
    { get => Accessor.GetInt32(0x404E08ABu /* botid */); set => Accessor.SetInt32(0x404E08ABu /* botid */, value); }

    public float P
    { get => Accessor.GetFloat(0xE15F93F6u /* p */); set => Accessor.SetFloat(0xE15F93F6u /* p */, value); }

    public float Y
    { get => Accessor.GetFloat(0x3225AF29u /* y */); set => Accessor.SetFloat(0x3225AF29u /* y */, value); }

    public float R
    { get => Accessor.GetFloat(0x817591DEu /* r */); set => Accessor.SetFloat(0x817591DEu /* r */, value); }
}
