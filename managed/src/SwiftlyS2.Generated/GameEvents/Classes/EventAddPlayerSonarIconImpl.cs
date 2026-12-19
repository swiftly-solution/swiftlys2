using SwiftlyS2.Core.GameEvents;
using SwiftlyS2.Shared.GameEvents;
using SwiftlyS2.Shared.SchemaDefinitions;
using SwiftlyS2.Shared.GameEventDefinitions;
using SwiftlyS2.Shared.Players;

namespace SwiftlyS2.Core.GameEventDefinitions;

// generated
/// <summary>
/// Event "add_player_sonar_icon"
/// </summary>
internal class EventAddPlayerSonarIconImpl : GameEvent<EventAddPlayerSonarIcon>, EventAddPlayerSonarIcon
{

    public EventAddPlayerSonarIconImpl(nint address) : base(address)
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

    public float PosX
    { get => Accessor.GetFloat(0x99B9F5EAu /* pos_x */); set => Accessor.SetFloat(0x99B9F5EAu /* pos_x */, value); }

    public float PosY
    { get => Accessor.GetFloat(0x13F5D999u /* pos_y */); set => Accessor.SetFloat(0x13F5D999u /* pos_y */, value); }

    public float PosZ
    { get => Accessor.GetFloat(0xE77EF8FDu /* pos_z */); set => Accessor.SetFloat(0xE77EF8FDu /* pos_z */, value); }
}
