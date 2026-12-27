using SwiftlyS2.Core.GameEvents;
using SwiftlyS2.Shared.GameEvents;
using SwiftlyS2.Shared.SchemaDefinitions;
using SwiftlyS2.Shared.GameEventDefinitions;
using SwiftlyS2.Shared.Players;

namespace SwiftlyS2.Core.GameEventDefinitions;

// generated
/// <summary>
/// Event "player_ping"
/// </summary>
internal class EventPlayerPingImpl : GameEvent<EventPlayerPing>, EventPlayerPing
{

    public EventPlayerPingImpl(nint address) : base(address)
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

    public short EntityID
    { get => (short)Accessor.GetInt32(0x8C431576u /* entityid */); set => Accessor.SetInt32(0x8C431576u /* entityid */, value); }

    public float X
    { get => Accessor.GetFloat(0xF38610FFu /* x */); set => Accessor.SetFloat(0xF38610FFu /* x */, value); }

    public float Y
    { get => Accessor.GetFloat(0x3225AF29u /* y */); set => Accessor.SetFloat(0x3225AF29u /* y */, value); }

    public float Z
    { get => Accessor.GetFloat(0x2BF4F9C5u /* z */); set => Accessor.SetFloat(0x2BF4F9C5u /* z */, value); }

    public bool Urgent
    { get => Accessor.GetBool(0x85079315u /* urgent */); set => Accessor.SetBool(0x85079315u /* urgent */, value); }
}
