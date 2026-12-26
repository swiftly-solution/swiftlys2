using SwiftlyS2.Core.GameEvents;
using SwiftlyS2.Shared.GameEvents;
using SwiftlyS2.Shared.SchemaDefinitions;
using SwiftlyS2.Shared.GameEventDefinitions;
using SwiftlyS2.Shared.Players;

namespace SwiftlyS2.Core.GameEventDefinitions;

// generated
/// <summary>
/// Event "player_sound"
/// </summary>
internal class EventPlayerSoundImpl : GameEvent<EventPlayerSound>, EventPlayerSound
{

    public EventPlayerSoundImpl(nint address) : base(address)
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

    public int Radius
    { get => Accessor.GetInt32(0x6DABCDDCu /* radius */); set => Accessor.SetInt32(0x6DABCDDCu /* radius */, value); }

    public float Duration
    { get => Accessor.GetFloat(0x596322E2u /* duration */); set => Accessor.SetFloat(0x596322E2u /* duration */, value); }

    public bool Step
    { get => Accessor.GetBool(0x15002351u /* step */); set => Accessor.SetBool(0x15002351u /* step */, value); }
}
