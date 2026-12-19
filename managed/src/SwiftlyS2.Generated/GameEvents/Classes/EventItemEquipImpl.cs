using SwiftlyS2.Core.GameEvents;
using SwiftlyS2.Shared.GameEvents;
using SwiftlyS2.Shared.SchemaDefinitions;
using SwiftlyS2.Shared.GameEventDefinitions;
using SwiftlyS2.Shared.Players;

namespace SwiftlyS2.Core.GameEventDefinitions;

// generated
/// <summary>
/// Event "item_equip"
/// </summary>
internal class EventItemEquipImpl : GameEvent<EventItemEquip>, EventItemEquip
{

    public EventItemEquipImpl(nint address) : base(address)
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

    // either a weapon such as 'tmp' or 'hegrenade', or an item such as 'nvgs'
    public string Item
    { get => Accessor.GetString(0x31879AEAu /* item */); set => Accessor.SetString(0x31879AEAu /* item */, value); }

    public int DefIndex
    { get => Accessor.GetInt32(0xC0E05D0Cu /* defindex */); set => Accessor.SetInt32(0xC0E05D0Cu /* defindex */, value); }

    public bool CanZoom
    { get => Accessor.GetBool(0x365BEA73u /* canzoom */); set => Accessor.SetBool(0x365BEA73u /* canzoom */, value); }

    public bool HasSilencer
    { get => Accessor.GetBool(0xE2058992u /* hassilencer */); set => Accessor.SetBool(0xE2058992u /* hassilencer */, value); }

    public bool IsSilenced
    { get => Accessor.GetBool(0x529955BDu /* issilenced */); set => Accessor.SetBool(0x529955BDu /* issilenced */, value); }

    public bool HasTracers
    { get => Accessor.GetBool(0x4A4E46B8u /* hastracers */); set => Accessor.SetBool(0x4A4E46B8u /* hastracers */, value); }

    public short WepType
    { get => (short)Accessor.GetInt32(0x5A33877Bu /* weptype */); set => Accessor.SetInt32(0x5A33877Bu /* weptype */, value); }

    public bool IsPainted
    { get => Accessor.GetBool(0x9B327344u /* ispainted */); set => Accessor.SetBool(0x9B327344u /* ispainted */, value); }
}
