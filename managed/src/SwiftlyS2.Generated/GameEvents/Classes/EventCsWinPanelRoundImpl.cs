using SwiftlyS2.Core.GameEvents;
using SwiftlyS2.Shared.GameEvents;
using SwiftlyS2.Shared.SchemaDefinitions;
using SwiftlyS2.Shared.GameEventDefinitions;
using SwiftlyS2.Shared.Players;

namespace SwiftlyS2.Core.GameEventDefinitions;

// generated
/// <summary>
/// Event "cs_win_panel_round"
/// </summary>
internal class EventCsWinPanelRoundImpl : GameEvent<EventCsWinPanelRound>, EventCsWinPanelRound
{

    public EventCsWinPanelRoundImpl(nint address) : base(address)
    {
    }

    public bool ShowTimerDefend
    { get => Accessor.GetBool(0x0C7B16F7u /* show_timer_defend */); set => Accessor.SetBool(0x0C7B16F7u /* show_timer_defend */, value); }

    public bool ShowTimerAttack
    { get => Accessor.GetBool(0x2ECF9321u /* show_timer_attack */); set => Accessor.SetBool(0x2ECF9321u /* show_timer_attack */, value); }

    public short TimerTime
    { get => (short)Accessor.GetInt32(0x45F0F5A4u /* timer_time */); set => Accessor.SetInt32(0x45F0F5A4u /* timer_time */, value); }

    // define in cs_gamerules.h
    public byte FinalEvent
    { get => (byte)Accessor.GetInt32(0x4D4EEF29u /* final_event */); set => Accessor.SetInt32(0x4D4EEF29u /* final_event */, value); }

    public string FunfactToken
    { get => Accessor.GetString(0xCF9E00E0u /* funfact_token */); set => Accessor.SetString(0xCF9E00E0u /* funfact_token */, value); }

    public CCSPlayerController FunfactPlayerController
    { get => Accessor.GetPlayerController(0x68CB6A24u /* funfact_player */); }

    public CCSPlayerPawn FunfactPlayerPawn
    { get => Accessor.GetPlayerPawn(0x68CB6A24u /* funfact_player */); }

    public IPlayer? FunfactPlayerPlayer
    { get => Accessor.GetPlayer(0x68CB6A24u /* funfact_player */); }

    public int FunfactPlayer
    { get => Accessor.GetInt32(0x68CB6A24u /* funfact_player */); set => Accessor.SetInt32(0x68CB6A24u /* funfact_player */, value); }

    public int FunfactData1
    { get => Accessor.GetInt32(0x12C644BCu /* funfact_data1 */); set => Accessor.SetInt32(0x12C644BCu /* funfact_data1 */, value); }

    public int FunfactData2
    { get => Accessor.GetInt32(0xEBECA06Cu /* funfact_data2 */); set => Accessor.SetInt32(0xEBECA06Cu /* funfact_data2 */, value); }

    public int FunfactData3
    { get => Accessor.GetInt32(0x94BE83A8u /* funfact_data3 */); set => Accessor.SetInt32(0x94BE83A8u /* funfact_data3 */, value); }
}
