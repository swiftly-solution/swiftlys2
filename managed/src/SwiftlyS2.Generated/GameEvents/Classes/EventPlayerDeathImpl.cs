using SwiftlyS2.Core.GameEvents;
using SwiftlyS2.Shared.GameEvents;
using SwiftlyS2.Shared.SchemaDefinitions;
using SwiftlyS2.Shared.GameEventDefinitions;
using SwiftlyS2.Shared.Players;

namespace SwiftlyS2.Core.GameEventDefinitions;

// generated
/// <summary>
/// Event "player_death"
/// a game event, name may be 32 charaters long
/// </summary>
internal class EventPlayerDeathImpl : GameEvent<EventPlayerDeath>, EventPlayerDeath
{

    public EventPlayerDeathImpl(nint address) : base(address)
    {
    }

    // user ID who died
    public CCSPlayerController UserIdController
    { get => Accessor.GetPlayerController(0x3E7B804Bu /* userid */); }

    // user ID who died
    public CCSPlayerPawn UserIdPawn
    { get => Accessor.GetPlayerPawn(0x3E7B804Bu /* userid */); }

    // user ID who died
    public IPlayer? UserIdPlayer
    { get => Accessor.GetPlayer(0x3E7B804Bu /* userid */); }

    // user ID who died
    public int UserId
    { get => Accessor.GetInt32(0x3E7B804Bu /* userid */); set => Accessor.SetInt32(0x3E7B804Bu /* userid */, value); }

    // user ID who killed
    public CCSPlayerController AttackerController
    { get => Accessor.GetPlayerController(0xC819DD8Au /* attacker */); }

    // user ID who killed
    public CCSPlayerPawn AttackerPawn
    { get => Accessor.GetPlayerPawn(0xC819DD8Au /* attacker */); }

    // user ID who killed
    public IPlayer? AttackerPlayer
    { get => Accessor.GetPlayer(0xC819DD8Au /* attacker */); }

    // user ID who killed
    public int Attacker
    { get => Accessor.GetInt32(0xC819DD8Au /* attacker */); set => Accessor.SetInt32(0xC819DD8Au /* attacker */, value); }

    // player who assisted in the kill
    public CCSPlayerController AssisterController
    { get => Accessor.GetPlayerController(0xF5677D92u /* assister */); }

    // player who assisted in the kill
    public CCSPlayerPawn AssisterPawn
    { get => Accessor.GetPlayerPawn(0xF5677D92u /* assister */); }

    // player who assisted in the kill
    public IPlayer? AssisterPlayer
    { get => Accessor.GetPlayer(0xF5677D92u /* assister */); }

    // player who assisted in the kill
    public int Assister
    { get => Accessor.GetInt32(0xF5677D92u /* assister */); set => Accessor.SetInt32(0xF5677D92u /* assister */, value); }

    // assister helped with a flash
    public bool AssistedFlash
    { get => Accessor.GetBool(0x671DC910u /* assistedflash */); set => Accessor.SetBool(0x671DC910u /* assistedflash */, value); }

    // weapon name killer used
    public string Weapon
    { get => Accessor.GetString(0xEBDE2B13u /* weapon */); set => Accessor.SetString(0xEBDE2B13u /* weapon */, value); }

    // inventory item id of weapon killer used
    public string WeaponItemid
    { get => Accessor.GetString(0x416FC43Du /* weapon_itemid */); set => Accessor.SetString(0x416FC43Du /* weapon_itemid */, value); }

    // faux item id of weapon killer used
    public string WeaponFauxitemid
    { get => Accessor.GetString(0xFE538058u /* weapon_fauxitemid */); set => Accessor.SetString(0xFE538058u /* weapon_fauxitemid */, value); }

    public string WeaponOriginalownerXuid
    { get => Accessor.GetString(0xADEE4D68u /* weapon_originalowner_xuid */); set => Accessor.SetString(0xADEE4D68u /* weapon_originalowner_xuid */, value); }

    // singals a headshot
    public bool Headshot
    { get => Accessor.GetBool(0x533754F8u /* headshot */); set => Accessor.SetBool(0x533754F8u /* headshot */, value); }

    // did killer dominate victim with this kill
    public short Dominated
    { get => (short)Accessor.GetInt32(0x4C120D75u /* dominated */); set => Accessor.SetInt32(0x4C120D75u /* dominated */, value); }

    // did killer get revenge on victim with this kill
    public short Revenge
    { get => (short)Accessor.GetInt32(0xB641E84Fu /* revenge */); set => Accessor.SetInt32(0xB641E84Fu /* revenge */, value); }

    // is the kill resulting in squad wipe
    public short Wipe
    { get => (short)Accessor.GetInt32(0xC8C4D7FDu /* wipe */); set => Accessor.SetInt32(0xC8C4D7FDu /* wipe */, value); }

    // number of objects shot penetrated before killing target
    public short Penetrated
    { get => (short)Accessor.GetInt32(0xA00B04C3u /* penetrated */); set => Accessor.SetInt32(0xA00B04C3u /* penetrated */, value); }

    // if replay data is unavailable, this will be present and set to false
    public bool NoReplay
    { get => Accessor.GetBool(0xADE11AE6u /* noreplay */); set => Accessor.SetBool(0xADE11AE6u /* noreplay */, value); }

    // kill happened without a scope, used for death notice icon
    public bool NoScope
    { get => Accessor.GetBool(0x4487B3C0u /* noscope */); set => Accessor.SetBool(0x4487B3C0u /* noscope */, value); }

    // hitscan weapon went through smoke grenade
    public bool ThruSmoke
    { get => Accessor.GetBool(0xD30DEE3Du /* thrusmoke */); set => Accessor.SetBool(0xD30DEE3Du /* thrusmoke */, value); }

    // attacker was blind from flashbang
    public bool AttackerBlind
    { get => Accessor.GetBool(0x076ED2B3u /* attackerblind */); set => Accessor.SetBool(0x076ED2B3u /* attackerblind */, value); }

    // distance to victim in meters
    public float Distance
    { get => Accessor.GetFloat(0x39B96498u /* distance */); set => Accessor.SetFloat(0x39B96498u /* distance */, value); }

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

    // attacker was in midair
    public bool AttackerInAir
    { get => Accessor.GetBool(0xFA2E9AB9u /* attackerinair */); set => Accessor.SetBool(0xFA2E9AB9u /* attackerinair */, value); }
}
