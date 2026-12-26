using SwiftlyS2.Core.GameEvents;
using SwiftlyS2.Shared.GameEvents;
using SwiftlyS2.Shared.SchemaDefinitions;
using SwiftlyS2.Shared.GameEventDefinitions;
using SwiftlyS2.Shared.Players;

namespace SwiftlyS2.Core.GameEventDefinitions;

// generated
/// <summary>
/// Event "bullet_damage"
/// </summary>
internal class EventBulletDamageImpl : GameEvent<EventBulletDamage>, EventBulletDamage
{

    public EventBulletDamageImpl(nint address) : base(address)
    {
    }

    // player index who was hurt
    public CCSPlayerController VictimController
    { get => Accessor.GetPlayerController(0xBA2C3FFFu /* victim */); }

    // player index who was hurt
    public CCSPlayerPawn VictimPawn
    { get => Accessor.GetPlayerPawn(0xBA2C3FFFu /* victim */); }

    // player index who was hurt
    public IPlayer? VictimPlayer
    { get => Accessor.GetPlayer(0xBA2C3FFFu /* victim */); }

    // player index who was hurt
    public int Victim
    { get => Accessor.GetInt32(0xBA2C3FFFu /* victim */); set => Accessor.SetInt32(0xBA2C3FFFu /* victim */, value); }

    // player index who attacked
    public CCSPlayerController AttackerController
    { get => Accessor.GetPlayerController(0xC819DD8Au /* attacker */); }

    // player index who attacked
    public CCSPlayerPawn AttackerPawn
    { get => Accessor.GetPlayerPawn(0xC819DD8Au /* attacker */); }

    // player index who attacked
    public IPlayer? AttackerPlayer
    { get => Accessor.GetPlayer(0xC819DD8Au /* attacker */); }

    // player index who attacked
    public int Attacker
    { get => Accessor.GetInt32(0xC819DD8Au /* attacker */); set => Accessor.SetInt32(0xC819DD8Au /* attacker */, value); }

    // how far the bullet travelled before it hit the player
    public float Distance
    { get => Accessor.GetFloat(0x39B96498u /* distance */); set => Accessor.SetFloat(0x39B96498u /* distance */, value); }

    // direction vector of the bullet
    public float DamageDirX
    { get => Accessor.GetFloat(0xE34EF35Eu /* damage_dir_x */); set => Accessor.SetFloat(0xE34EF35Eu /* damage_dir_x */, value); }

    // direction vector of the bullet
    public float DamageDirY
    { get => Accessor.GetFloat(0x9219EA9Fu /* damage_dir_y */); set => Accessor.SetFloat(0x9219EA9Fu /* damage_dir_y */, value); }

    // direction vector of the bullet
    public float DamageDirZ
    { get => Accessor.GetFloat(0x108543E9u /* damage_dir_z */); set => Accessor.SetFloat(0x108543E9u /* damage_dir_z */, value); }

    // how many surfaces were penetrated
    public byte NumPenetrations
    { get => (byte)Accessor.GetInt32(0xDC5E57F4u /* num_penetrations */); set => Accessor.SetInt32(0xDC5E57F4u /* num_penetrations */, value); }

    // was the shooter noscoped?
    public bool NoScope
    { get => Accessor.GetBool(0xB76914CEu /* no_scope */); set => Accessor.SetBool(0xB76914CEu /* no_scope */, value); }

    // was the shooter jumping?
    public bool InAir
    { get => Accessor.GetBool(0x8AC48692u /* in_air */); set => Accessor.SetBool(0x8AC48692u /* in_air */, value); }

    // shoot angle x
    public float ShootAngX
    { get => Accessor.GetFloat(0x3BA8DF06u /* shoot_ang_x */); set => Accessor.SetFloat(0x3BA8DF06u /* shoot_ang_x */, value); }

    // shoot angle y
    public float ShootAngY
    { get => Accessor.GetFloat(0x64A2875Bu /* shoot_ang_y */); set => Accessor.SetFloat(0x64A2875Bu /* shoot_ang_y */, value); }

    // shoot angle z
    public float ShootAngZ
    { get => Accessor.GetFloat(0x4F5BD411u /* shoot_ang_z */); set => Accessor.SetFloat(0x4F5BD411u /* shoot_ang_z */, value); }

    // aim punch x
    public float AimPunchX
    { get => Accessor.GetFloat(0xD871ABC6u /* aim_punch_x */); set => Accessor.SetFloat(0xD871ABC6u /* aim_punch_x */, value); }

    // aim punch y
    public float AimPunchY
    { get => Accessor.GetFloat(0x5E8A79BBu /* aim_punch_y */); set => Accessor.SetFloat(0x5E8A79BBu /* aim_punch_y */, value); }

    // aim punch z
    public float AimPunchZ
    { get => Accessor.GetFloat(0x0C368D5Bu /* aim_punch_z */); set => Accessor.SetFloat(0x0C368D5Bu /* aim_punch_z */, value); }

    // attack tick
    public int AttackTickCount
    { get => Accessor.GetInt32(0xCF0949AAu /* attack_tick_count */); set => Accessor.SetInt32(0xCF0949AAu /* attack_tick_count */, value); }

    // attack frac
    public float AttackTickFrac
    { get => Accessor.GetFloat(0xF0C174A0u /* attack_tick_frac */); set => Accessor.SetFloat(0xF0C174A0u /* attack_tick_frac */, value); }

    // render tick
    public int RenderTickCount
    { get => Accessor.GetInt32(0xFCFE5D5Du /* render_tick_count */); set => Accessor.SetInt32(0xFCFE5D5Du /* render_tick_count */, value); }

    // render frac
    public float RenderTickFrac
    { get => Accessor.GetFloat(0xD37301F1u /* render_tick_frac */); set => Accessor.SetFloat(0xD37301F1u /* render_tick_frac */, value); }

    // total inaccuracy
    public float InaccuracyTotal
    { get => Accessor.GetFloat(0xC25C5988u /* inaccuracy_total */); set => Accessor.SetFloat(0xC25C5988u /* inaccuracy_total */, value); }

    // move inaccuracy
    public float InaccuracyMove
    { get => Accessor.GetFloat(0x1A317576u /* inaccuracy_move */); set => Accessor.SetFloat(0x1A317576u /* inaccuracy_move */, value); }

    // air inaccuracy
    public float InaccuracyAir
    { get => Accessor.GetFloat(0x6A102CBFu /* inaccuracy_air */); set => Accessor.SetFloat(0x6A102CBFu /* inaccuracy_air */, value); }

    // recoil index. Yes this is really a float.
    public float RecoilIndex
    { get => Accessor.GetFloat(0x5431F7F5u /* recoil_index */); set => Accessor.SetFloat(0x5431F7F5u /* recoil_index */, value); }

    // lag compensation type
    public int Type
    { get => Accessor.GetInt32(0x1CF1719Cu /* type */); set => Accessor.SetInt32(0x1CF1719Cu /* type */, value); }
}
