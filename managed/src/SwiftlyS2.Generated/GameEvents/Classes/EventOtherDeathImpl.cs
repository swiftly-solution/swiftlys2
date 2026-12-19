using SwiftlyS2.Core.GameEvents;
using SwiftlyS2.Shared.GameEvents;
using SwiftlyS2.Shared.SchemaDefinitions;
using SwiftlyS2.Shared.GameEventDefinitions;
using SwiftlyS2.Shared.Players;

namespace SwiftlyS2.Core.GameEventDefinitions;

// generated
/// <summary>
/// Event "other_death"
/// </summary>
internal class EventOtherDeathImpl : GameEvent<EventOtherDeath>, EventOtherDeath
{

    public EventOtherDeathImpl(nint address) : base(address)
    {
    }

    // other entity ID who died
    public short OtherID
    { get => (short)Accessor.GetInt32(0x2CF63810u /* otherid */); set => Accessor.SetInt32(0x2CF63810u /* otherid */, value); }

    // other entity type
    public string OtherType
    { get => Accessor.GetString(0x37575361u /* othertype */); set => Accessor.SetString(0x37575361u /* othertype */, value); }

    // user ID who killed
    public short Attacker
    { get => (short)Accessor.GetInt32(0xC819DD8Au /* attacker */); set => Accessor.SetInt32(0xC819DD8Au /* attacker */, value); }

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

    // number of objects shot penetrated before killing target
    public short Penetrated
    { get => (short)Accessor.GetInt32(0xA00B04C3u /* penetrated */); set => Accessor.SetInt32(0xA00B04C3u /* penetrated */, value); }

    // kill happened without a scope, used for death notice icon
    public bool NoScope
    { get => Accessor.GetBool(0x4487B3C0u /* noscope */); set => Accessor.SetBool(0x4487B3C0u /* noscope */, value); }

    // hitscan weapon went through smoke grenade
    public bool ThruSmoke
    { get => Accessor.GetBool(0xD30DEE3Du /* thrusmoke */); set => Accessor.SetBool(0xD30DEE3Du /* thrusmoke */, value); }

    // attacker was blind from flashbang
    public bool AttackerBlind
    { get => Accessor.GetBool(0x076ED2B3u /* attackerblind */); set => Accessor.SetBool(0x076ED2B3u /* attackerblind */, value); }
}
