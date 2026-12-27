using SwiftlyS2.Core.GameEvents;
using SwiftlyS2.Shared.GameEvents;
using SwiftlyS2.Shared.SchemaDefinitions;
using SwiftlyS2.Shared.GameEventDefinitions;
using SwiftlyS2.Shared.Players;

namespace SwiftlyS2.Core.GameEventDefinitions;

// generated
/// <summary>
/// Event "hltv_chase"
/// shot of a single entity
/// </summary>
internal class EventHltvChaseImpl : GameEvent<EventHltvChase>, EventHltvChase
{

    public EventHltvChaseImpl(nint address) : base(address)
    {
    }

    // primary traget index
    public CCSPlayerController Target1Controller
    { get => Accessor.GetPlayerController(0x67A3701Cu /* target1 */); }

    // primary traget index
    public CCSPlayerPawn Target1Pawn
    { get => Accessor.GetPlayerPawn(0x67A3701Cu /* target1 */); }

    // primary traget index
    public IPlayer? Target1Player
    { get => Accessor.GetPlayer(0x67A3701Cu /* target1 */); }

    // primary traget index
    public int Target1
    { get => Accessor.GetInt32(0x67A3701Cu /* target1 */); set => Accessor.SetInt32(0x67A3701Cu /* target1 */, value); }

    // secondary traget index or 0
    public CCSPlayerController Target2Controller
    { get => Accessor.GetPlayerController(0x2D63F274u /* target2 */); }

    // secondary traget index or 0
    public CCSPlayerPawn Target2Pawn
    { get => Accessor.GetPlayerPawn(0x2D63F274u /* target2 */); }

    // secondary traget index or 0
    public IPlayer? Target2Player
    { get => Accessor.GetPlayer(0x2D63F274u /* target2 */); }

    // secondary traget index or 0
    public int Target2
    { get => Accessor.GetInt32(0x2D63F274u /* target2 */); set => Accessor.SetInt32(0x2D63F274u /* target2 */, value); }

    // camera distance
    public short Distance
    { get => (short)Accessor.GetInt32(0x39B96498u /* distance */); set => Accessor.SetInt32(0x39B96498u /* distance */, value); }

    // view angle horizontal
    public short Theta
    { get => (short)Accessor.GetInt32(0x92D535BEu /* theta */); set => Accessor.SetInt32(0x92D535BEu /* theta */, value); }

    // view angle vertical
    public short Phi
    { get => (short)Accessor.GetInt32(0x5E9632C0u /* phi */); set => Accessor.SetInt32(0x5E9632C0u /* phi */, value); }

    // camera inertia
    public byte Inertia
    { get => (byte)Accessor.GetInt32(0x5002E55Au /* inertia */); set => Accessor.SetInt32(0x5002E55Au /* inertia */, value); }

    // diretcor suggests to show ineye
    public byte InEye
    { get => (byte)Accessor.GetInt32(0xB3887D10u /* ineye */); set => Accessor.SetInt32(0xB3887D10u /* ineye */, value); }
}
