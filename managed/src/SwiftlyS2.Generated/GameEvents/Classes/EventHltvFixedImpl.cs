using SwiftlyS2.Core.GameEvents;
using SwiftlyS2.Shared.GameEvents;
using SwiftlyS2.Shared.SchemaDefinitions;
using SwiftlyS2.Shared.GameEventDefinitions;
using SwiftlyS2.Shared.Players;

namespace SwiftlyS2.Core.GameEventDefinitions;

// generated
/// <summary>
/// Event "hltv_fixed"
/// show from fixed view
/// </summary>
internal class EventHltvFixedImpl : GameEvent<EventHltvFixed>, EventHltvFixed
{

    public EventHltvFixedImpl(nint address) : base(address)
    {
    }

    // camera position in world
    public int PosX
    { get => Accessor.GetInt32(0x28518DBEu /* posx */); set => Accessor.SetInt32(0x28518DBEu /* posx */, value); }

    public int Posy
    { get => Accessor.GetInt32(0x59775372u /* posy */); set => Accessor.SetInt32(0x59775372u /* posy */, value); }

    public int PosZ
    { get => Accessor.GetInt32(0xFDF352FBu /* posz */); set => Accessor.SetInt32(0xFDF352FBu /* posz */, value); }

    // camera angles
    public short Theta
    { get => (short)Accessor.GetInt32(0x92D535BEu /* theta */); set => Accessor.SetInt32(0x92D535BEu /* theta */, value); }

    public short Phi
    { get => (short)Accessor.GetInt32(0x5E9632C0u /* phi */); set => Accessor.SetInt32(0x5E9632C0u /* phi */, value); }

    public short Offset
    { get => (short)Accessor.GetInt32(0xC6FF55D1u /* offset */); set => Accessor.SetInt32(0xC6FF55D1u /* offset */, value); }

    public float FOv
    { get => Accessor.GetFloat(0xFFD7DCFBu /* fov */); set => Accessor.SetFloat(0xFFD7DCFBu /* fov */, value); }

    // follow this player
    public CCSPlayerController TargetController
    { get => Accessor.GetPlayerController(0x6096A62Fu /* target */); }

    // follow this player
    public CCSPlayerPawn TargetPawn
    { get => Accessor.GetPlayerPawn(0x6096A62Fu /* target */); }

    // follow this player
    public IPlayer? TargetPlayer
    { get => Accessor.GetPlayer(0x6096A62Fu /* target */); }

    // follow this player
    public int Target
    { get => Accessor.GetInt32(0x6096A62Fu /* target */); set => Accessor.SetInt32(0x6096A62Fu /* target */, value); }
}
