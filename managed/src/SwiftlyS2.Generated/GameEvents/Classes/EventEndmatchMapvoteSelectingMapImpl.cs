using SwiftlyS2.Core.GameEvents;
using SwiftlyS2.Shared.GameEvents;
using SwiftlyS2.Shared.SchemaDefinitions;
using SwiftlyS2.Shared.GameEventDefinitions;
using SwiftlyS2.Shared.Players;

namespace SwiftlyS2.Core.GameEventDefinitions;

// generated
/// <summary>
/// Event "endmatch_mapvote_selecting_map"
/// </summary>
internal class EventEndmatchMapvoteSelectingMapImpl : GameEvent<EventEndmatchMapvoteSelectingMap>, EventEndmatchMapvoteSelectingMap
{

    public EventEndmatchMapvoteSelectingMapImpl(nint address) : base(address)
    {
    }

    // Number of "ties"
    public byte Count
    { get => (byte)Accessor.GetInt32(0x14B7FE5Du /* count */); set => Accessor.SetInt32(0x14B7FE5Du /* count */, value); }

    public byte Slot1
    { get => (byte)Accessor.GetInt32(0x4E46C2F7u /* slot1 */); set => Accessor.SetInt32(0x4E46C2F7u /* slot1 */, value); }

    public byte Slot2
    { get => (byte)Accessor.GetInt32(0xB3B6C685u /* slot2 */); set => Accessor.SetInt32(0xB3B6C685u /* slot2 */, value); }

    public byte Slot3
    { get => (byte)Accessor.GetInt32(0x1909BBC0u /* slot3 */); set => Accessor.SetInt32(0x1909BBC0u /* slot3 */, value); }

    public byte Slot4
    { get => (byte)Accessor.GetInt32(0x20192B68u /* slot4 */); set => Accessor.SetInt32(0x20192B68u /* slot4 */, value); }

    public byte Slot5
    { get => (byte)Accessor.GetInt32(0x0D5BDF8Fu /* slot5 */); set => Accessor.SetInt32(0x0D5BDF8Fu /* slot5 */, value); }

    public byte Slot6
    { get => (byte)Accessor.GetInt32(0xE5199DEDu /* slot6 */); set => Accessor.SetInt32(0xE5199DEDu /* slot6 */, value); }

    public byte Slot7
    { get => (byte)Accessor.GetInt32(0xBD83017Du /* slot7 */); set => Accessor.SetInt32(0xBD83017Du /* slot7 */, value); }

    public byte Slot8
    { get => (byte)Accessor.GetInt32(0xDE8C1B52u /* slot8 */); set => Accessor.SetInt32(0xDE8C1B52u /* slot8 */, value); }

    public byte Slot9
    { get => (byte)Accessor.GetInt32(0xD1D21E52u /* slot9 */); set => Accessor.SetInt32(0xD1D21E52u /* slot9 */, value); }

    public byte Slot10
    { get => (byte)Accessor.GetInt32(0x3630C72Eu /* slot10 */); set => Accessor.SetInt32(0x3630C72Eu /* slot10 */, value); }
}
