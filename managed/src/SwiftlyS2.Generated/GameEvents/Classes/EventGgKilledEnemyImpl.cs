using SwiftlyS2.Core.GameEvents;
using SwiftlyS2.Shared.GameEvents;
using SwiftlyS2.Shared.SchemaDefinitions;
using SwiftlyS2.Shared.GameEventDefinitions;
using SwiftlyS2.Shared.Players;

namespace SwiftlyS2.Core.GameEventDefinitions;

// generated
/// <summary>
/// Event "gg_killed_enemy"
/// </summary>
internal class EventGgKilledEnemyImpl : GameEvent<EventGgKilledEnemy>, EventGgKilledEnemy
{

    public EventGgKilledEnemyImpl(nint address) : base(address)
    {
    }

    // user ID who died
    public CCSPlayerController VictimIDController
    { get => Accessor.GetPlayerController(0xAA653914u /* victimid */); }

    // user ID who died
    public CCSPlayerPawn VictimIDPawn
    { get => Accessor.GetPlayerPawn(0xAA653914u /* victimid */); }

    // user ID who died
    public IPlayer? VictimIDPlayer
    { get => Accessor.GetPlayer(0xAA653914u /* victimid */); }

    // user ID who died
    public int VictimID
    { get => Accessor.GetInt32(0xAA653914u /* victimid */); set => Accessor.SetInt32(0xAA653914u /* victimid */, value); }

    // user ID who killed
    public CCSPlayerController AttackerIDController
    { get => Accessor.GetPlayerController(0x10AD3F7Fu /* attackerid */); }

    // user ID who killed
    public CCSPlayerPawn AttackerIDPawn
    { get => Accessor.GetPlayerPawn(0x10AD3F7Fu /* attackerid */); }

    // user ID who killed
    public IPlayer? AttackerIDPlayer
    { get => Accessor.GetPlayer(0x10AD3F7Fu /* attackerid */); }

    // user ID who killed
    public int AttackerID
    { get => Accessor.GetInt32(0x10AD3F7Fu /* attackerid */); set => Accessor.SetInt32(0x10AD3F7Fu /* attackerid */, value); }

    // did killer dominate victim with this kill
    public short Dominated
    { get => (short)Accessor.GetInt32(0x4C120D75u /* dominated */); set => Accessor.SetInt32(0x4C120D75u /* dominated */, value); }

    // did killer get revenge on victim with this kill
    public short Revenge
    { get => (short)Accessor.GetInt32(0xB641E84Fu /* revenge */); set => Accessor.SetInt32(0xB641E84Fu /* revenge */, value); }

    // did killer kill with a bonus weapon?
    public bool Bonus
    { get => Accessor.GetBool(0xA5EE6081u /* bonus */); set => Accessor.SetBool(0xA5EE6081u /* bonus */, value); }
}
