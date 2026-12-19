using SwiftlyS2.Core.GameEvents;
using SwiftlyS2.Shared.GameEvents;
using SwiftlyS2.Shared.SchemaDefinitions;
using SwiftlyS2.Shared.GameEventDefinitions;
using SwiftlyS2.Shared.Players;

namespace SwiftlyS2.Core.GameEventDefinitions;

// generated
/// <summary>
/// Event "tournament_reward"
/// </summary>
internal class EventTournamentRewardImpl : GameEvent<EventTournamentReward>, EventTournamentReward
{

    public EventTournamentRewardImpl(nint address) : base(address)
    {
    }

    public int DefIndex
    { get => Accessor.GetInt32(0xC0E05D0Cu /* defindex */); set => Accessor.SetInt32(0xC0E05D0Cu /* defindex */, value); }

    public int TotalRewards
    { get => Accessor.GetInt32(0xF9811D09u /* totalrewards */); set => Accessor.SetInt32(0xF9811D09u /* totalrewards */, value); }

    public int AccountID
    { get => Accessor.GetInt32(0x7F70FE23u /* accountid */); set => Accessor.SetInt32(0x7F70FE23u /* accountid */, value); }
}
