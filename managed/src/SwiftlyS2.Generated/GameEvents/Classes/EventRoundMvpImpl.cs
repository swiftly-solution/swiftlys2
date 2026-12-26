using SwiftlyS2.Core.GameEvents;
using SwiftlyS2.Shared.GameEvents;
using SwiftlyS2.Shared.SchemaDefinitions;
using SwiftlyS2.Shared.GameEventDefinitions;
using SwiftlyS2.Shared.Players;

namespace SwiftlyS2.Core.GameEventDefinitions;

// generated
/// <summary>
/// Event "round_mvp"
/// </summary>
internal class EventRoundMvpImpl : GameEvent<EventRoundMvp>, EventRoundMvp
{

    public EventRoundMvpImpl(nint address) : base(address)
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

    public short Reason
    { get => (short)Accessor.GetInt32(0x41FE9153u /* reason */); set => Accessor.SetInt32(0x41FE9153u /* reason */, value); }

    public int Value
    { get => Accessor.GetInt32(0x25D0527Cu /* value */); set => Accessor.SetInt32(0x25D0527Cu /* value */, value); }

    public int MusickItMvps
    { get => Accessor.GetInt32(0x15DAFFD7u /* musickitmvps */); set => Accessor.SetInt32(0x15DAFFD7u /* musickitmvps */, value); }

    public byte NoMusic
    { get => (byte)Accessor.GetInt32(0xDB88CE2Bu /* nomusic */); set => Accessor.SetInt32(0xDB88CE2Bu /* nomusic */, value); }

    public int MusickItID
    { get => Accessor.GetInt32(0x80CB4C8Bu /* musickitid */); set => Accessor.SetInt32(0x80CB4C8Bu /* musickitid */, value); }
}
