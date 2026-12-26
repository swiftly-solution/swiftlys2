using SwiftlyS2.Core.GameEvents;
using SwiftlyS2.Shared.GameEvents;
using SwiftlyS2.Shared.SchemaDefinitions;
using SwiftlyS2.Shared.GameEventDefinitions;
using SwiftlyS2.Shared.Players;

namespace SwiftlyS2.Core.GameEventDefinitions;

// generated
/// <summary>
/// Event "player_disconnect"
/// a client was disconnected
/// </summary>
internal class EventPlayerDisconnectImpl : GameEvent<EventPlayerDisconnect>, EventPlayerDisconnect
{

    public EventPlayerDisconnectImpl(nint address) : base(address)
    {
    }

    // user ID on server
    public CCSPlayerController UserIdController
    { get => Accessor.GetPlayerController(0x3E7B804Bu /* userid */); }

    // user ID on server
    public CCSPlayerPawn UserIdPawn
    { get => Accessor.GetPlayerPawn(0x3E7B804Bu /* userid */); }

    // user ID on server
    public IPlayer? UserIdPlayer
    { get => Accessor.GetPlayer(0x3E7B804Bu /* userid */); }

    // user ID on server
    public int UserId
    { get => Accessor.GetInt32(0x3E7B804Bu /* userid */); set => Accessor.SetInt32(0x3E7B804Bu /* userid */, value); }

    // see networkdisconnect enum protobuf
    public short Reason
    { get => (short)Accessor.GetInt32(0x41FE9153u /* reason */); set => Accessor.SetInt32(0x41FE9153u /* reason */, value); }

    // player name
    public string Name
    { get => Accessor.GetString(0x70E8F456u /* name */); set => Accessor.SetString(0x70E8F456u /* name */, value); }

    // player network (i.e steam) id
    public string NetworkID
    { get => Accessor.GetString(0x97C51873u /* networkid */); set => Accessor.SetString(0x97C51873u /* networkid */, value); }

    // steam id
    public ulong XuID
    { get => Accessor.GetUInt64(0x2829C926u /* xuid */); set => Accessor.SetUInt64(0x2829C926u /* xuid */, value); }

    public short PlayerID
    { get => (short)Accessor.GetInt32(0x794AF1DEu /* PlayerID */); set => Accessor.SetInt32(0x794AF1DEu /* PlayerID */, value); }

    // Was the player ever fully connected?
    public bool EverFullyConnected
    { get => Accessor.GetBool(0xE7C933C4u /* ever_fully_connected */); set => Accessor.SetBool(0xE7C933C4u /* ever_fully_connected */, value); }
}
