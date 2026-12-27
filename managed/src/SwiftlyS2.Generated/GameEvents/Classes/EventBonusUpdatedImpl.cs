using SwiftlyS2.Core.GameEvents;
using SwiftlyS2.Shared.GameEvents;
using SwiftlyS2.Shared.SchemaDefinitions;
using SwiftlyS2.Shared.GameEventDefinitions;
using SwiftlyS2.Shared.Players;

namespace SwiftlyS2.Core.GameEventDefinitions;

// generated
/// <summary>
/// Event "bonus_updated"
/// </summary>
internal class EventBonusUpdatedImpl : GameEvent<EventBonusUpdated>, EventBonusUpdated
{

    public EventBonusUpdatedImpl(nint address) : base(address)
    {
    }

    public short NumAdvanced
    { get => (short)Accessor.GetInt32(0xF5E242BDu /* numadvanced */); set => Accessor.SetInt32(0xF5E242BDu /* numadvanced */, value); }

    public short NumBronze
    { get => (short)Accessor.GetInt32(0xF5AC603Eu /* numbronze */); set => Accessor.SetInt32(0xF5AC603Eu /* numbronze */, value); }

    public short NumSilver
    { get => (short)Accessor.GetInt32(0x7C997B3Au /* numsilver */); set => Accessor.SetInt32(0x7C997B3Au /* numsilver */, value); }

    public short NumGold
    { get => (short)Accessor.GetInt32(0xA377E072u /* numgold */); set => Accessor.SetInt32(0xA377E072u /* numgold */, value); }
}
