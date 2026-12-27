using SwiftlyS2.Core.GameEvents;
using SwiftlyS2.Shared.GameEvents;
using SwiftlyS2.Shared.SchemaDefinitions;
using SwiftlyS2.Shared.GameEventDefinitions;
using SwiftlyS2.Shared.Players;

namespace SwiftlyS2.Core.GameEventDefinitions;

// generated
/// <summary>
/// Event "server_spawn"
/// send once a server starts
/// </summary>
internal class EventServerSpawnImpl : GameEvent<EventServerSpawn>, EventServerSpawn
{

    public EventServerSpawnImpl(nint address) : base(address)
    {
    }

    // public host name
    public string Hostname
    { get => Accessor.GetString(0x0A474267u /* hostname */); set => Accessor.SetString(0x0A474267u /* hostname */, value); }

    // hostame, IP or DNS name
    public string Address
    { get => Accessor.GetString(0x27E11270u /* address */); set => Accessor.SetString(0x27E11270u /* address */, value); }

    // server port
    public short Port
    { get => (short)Accessor.GetInt32(0x8049A013u /* port */); set => Accessor.SetInt32(0x8049A013u /* port */, value); }

    // game dir
    public string Game
    { get => Accessor.GetString(0x42A7ED89u /* game */); set => Accessor.SetString(0x42A7ED89u /* game */, value); }

    // map name
    public string MapName
    { get => Accessor.GetString(0x111833ABu /* mapname */); set => Accessor.SetString(0x111833ABu /* mapname */, value); }

    // addon name
    public string AddonName
    { get => Accessor.GetString(0x6296A65Au /* addonname */); set => Accessor.SetString(0x6296A65Au /* addonname */, value); }

    // max players
    public int MaxPlayers
    { get => Accessor.GetInt32(0xBB1F826Bu /* maxplayers */); set => Accessor.SetInt32(0xBB1F826Bu /* maxplayers */, value); }

    // WIN32, LINUX
    public string Os
    { get => Accessor.GetString(0xE26D7809u /* os */); set => Accessor.SetString(0xE26D7809u /* os */, value); }

    // true if dedicated server
    public bool Dedicated
    { get => Accessor.GetBool(0x87BBF04Fu /* dedicated */); set => Accessor.SetBool(0x87BBF04Fu /* dedicated */, value); }

    // true if password protected
    public bool Password
    { get => Accessor.GetBool(0x72FD24CCu /* password */); set => Accessor.SetBool(0x72FD24CCu /* password */, value); }
}
