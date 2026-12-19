using SwiftlyS2.Core.GameEvents;
using SwiftlyS2.Shared.GameEvents;
using SwiftlyS2.Shared.SchemaDefinitions;
using SwiftlyS2.Shared.GameEventDefinitions;
using SwiftlyS2.Shared.Players;

namespace SwiftlyS2.Core.GameEventDefinitions;

// generated
/// <summary>
/// Event "player_hurt"
/// </summary>
internal class EventPlayerHurtImpl : GameEvent<EventPlayerHurt>, EventPlayerHurt
{

    public EventPlayerHurtImpl(nint address) : base(address)
    {
    }

    // player who was hurt
    public CCSPlayerController UserIdController
    { get => Accessor.GetPlayerController(0x3E7B804Bu /* userid */); }

    // player who was hurt
    public CCSPlayerPawn UserIdPawn
    { get => Accessor.GetPlayerPawn(0x3E7B804Bu /* userid */); }

    // player who was hurt
    public IPlayer? UserIdPlayer
    { get => Accessor.GetPlayer(0x3E7B804Bu /* userid */); }

    // player who was hurt
    public int UserId
    { get => Accessor.GetInt32(0x3E7B804Bu /* userid */); set => Accessor.SetInt32(0x3E7B804Bu /* userid */, value); }

    // player who attacked
    public CCSPlayerController AttackerController
    { get => Accessor.GetPlayerController(0xC819DD8Au /* attacker */); }

    // player who attacked
    public CCSPlayerPawn AttackerPawn
    { get => Accessor.GetPlayerPawn(0xC819DD8Au /* attacker */); }

    // player who attacked
    public IPlayer? AttackerPlayer
    { get => Accessor.GetPlayer(0xC819DD8Au /* attacker */); }

    // player who attacked
    public int Attacker
    { get => Accessor.GetInt32(0xC819DD8Au /* attacker */); set => Accessor.SetInt32(0xC819DD8Au /* attacker */, value); }

    // remaining health points
    public byte Health
    { get => (byte)Accessor.GetInt32(0x9AA70A58u /* health */); set => Accessor.SetInt32(0x9AA70A58u /* health */, value); }

    // remaining health points
    public int ActualHealth
    { get => Accessor.GetInt32(0x9AA70A58u /* health */); set => Accessor.SetInt32(0x9AA70A58u /* health */, value); }

    // remaining armor points
    public byte Armor
    { get => (byte)Accessor.GetInt32(0x3E5D62B1u /* armor */); set => Accessor.SetInt32(0x3E5D62B1u /* armor */, value); }

    // remaining armor points
    public int ActualArmor
    { get => Accessor.GetInt32(0x3E5D62B1u /* armor */); set => Accessor.SetInt32(0x3E5D62B1u /* armor */, value); }

    // weapon name attacker used, if not the world
    public string Weapon
    { get => Accessor.GetString(0xEBDE2B13u /* weapon */); set => Accessor.SetString(0xEBDE2B13u /* weapon */, value); }

    // damage done to health
    public short DmgHealth
    { get => (short)Accessor.GetInt32(0x6CDFDF9Du /* dmg_health */); set => Accessor.SetInt32(0x6CDFDF9Du /* dmg_health */, value); }

    // damage done to health
    public int ActualDmgHealth
    { get => Accessor.GetInt32(0x6CDFDF9Du /* dmg_health */); set => Accessor.SetInt32(0x6CDFDF9Du /* dmg_health */, value); }

    // damage done to armor
    public byte DmgArmor
    { get => (byte)Accessor.GetInt32(0x20BD9A4Eu /* dmg_armor */); set => Accessor.SetInt32(0x20BD9A4Eu /* dmg_armor */, value); }

    // damage done to armor
    public int ActualDmgArmor
    { get => Accessor.GetInt32(0x20BD9A4Eu /* dmg_armor */); set => Accessor.SetInt32(0x20BD9A4Eu /* dmg_armor */, value); }

    // hitgroup that was damaged
    public byte HitGroup
    { get => (byte)Accessor.GetInt32(0x103E09F1u /* hitgroup */); set => Accessor.SetInt32(0x103E09F1u /* hitgroup */, value); }

    // hitgroup that was damaged
    public HitGroup_t ActualHitGroup
    { get => (HitGroup_t)Accessor.GetInt32(0x103E09F1u /* hitgroup */); set => Accessor.SetInt32(0x103E09F1u /* hitgroup */, (int)value); }
}
