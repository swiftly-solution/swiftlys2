using SwiftlyS2.Core.GameEvents;
using SwiftlyS2.Shared.GameEvents;
using SwiftlyS2.Shared.SchemaDefinitions;
using SwiftlyS2.Shared.GameEventDefinitions;
using SwiftlyS2.Shared.Players;

namespace SwiftlyS2.Core.GameEventDefinitions;

// generated
/// <summary>
/// Event "show_deathpanel"
/// </summary>
internal class EventShowDeathpanelImpl : GameEvent<EventShowDeathpanel>, EventShowDeathpanel
{

    public EventShowDeathpanelImpl(nint address) : base(address)
    {
    }

    // endindex of the one who was killed
    public CCSPlayerController VictimController
    { get => Accessor.GetPlayerController(0xBA2C3FFFu /* victim */); }

    // endindex of the one who was killed
    public CCSPlayerPawn VictimPawn
    { get => Accessor.GetPlayerPawn(0xBA2C3FFFu /* victim */); }

    // endindex of the one who was killed
    public IPlayer? VictimPlayer
    { get => Accessor.GetPlayer(0xBA2C3FFFu /* victim */); }

    // endindex of the one who was killed
    public int Victim
    { get => Accessor.GetInt32(0xBA2C3FFFu /* victim */); set => Accessor.SetInt32(0xBA2C3FFFu /* victim */, value); }

    // entindex of the killer entity
    public nint Killer
    { get => Accessor.GetPtr(0x6636430Bu /* killer */); set => Accessor.SetPtr(0x6636430Bu /* killer */, value); }

    public CCSPlayerController KillerControllerController
    { get => Accessor.GetPlayerController(0x610BC75Eu /* killer_controller */); }

    public CCSPlayerPawn KillerControllerPawn
    { get => Accessor.GetPlayerPawn(0x610BC75Eu /* killer_controller */); }

    public IPlayer? KillerControllerPlayer
    { get => Accessor.GetPlayer(0x610BC75Eu /* killer_controller */); }

    public int KillerController
    { get => Accessor.GetInt32(0x610BC75Eu /* killer_controller */); set => Accessor.SetInt32(0x610BC75Eu /* killer_controller */, value); }

    public short HitsTaken
    { get => (short)Accessor.GetInt32(0x52D058E9u /* hits_taken */); set => Accessor.SetInt32(0x52D058E9u /* hits_taken */, value); }

    public short DamageTaken
    { get => (short)Accessor.GetInt32(0x00AD3383u /* damage_taken */); set => Accessor.SetInt32(0x00AD3383u /* damage_taken */, value); }

    public short HitsGiven
    { get => (short)Accessor.GetInt32(0xCE71A2CBu /* hits_given */); set => Accessor.SetInt32(0xCE71A2CBu /* hits_given */, value); }

    public short DamageGiven
    { get => (short)Accessor.GetInt32(0xCBEF1C90u /* damage_given */); set => Accessor.SetInt32(0xCBEF1C90u /* damage_given */, value); }
}
