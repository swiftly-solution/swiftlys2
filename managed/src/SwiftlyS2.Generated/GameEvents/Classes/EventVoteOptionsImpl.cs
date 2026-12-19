using SwiftlyS2.Core.GameEvents;
using SwiftlyS2.Shared.GameEvents;
using SwiftlyS2.Shared.SchemaDefinitions;
using SwiftlyS2.Shared.GameEventDefinitions;
using SwiftlyS2.Shared.Players;

namespace SwiftlyS2.Core.GameEventDefinitions;

// generated
/// <summary>
/// Event "vote_options"
/// </summary>
internal class EventVoteOptionsImpl : GameEvent<EventVoteOptions>, EventVoteOptions
{

    public EventVoteOptionsImpl(nint address) : base(address)
    {
    }

    // Number of options - up to MAX_VOTE_OPTIONS
    public byte Count
    { get => (byte)Accessor.GetInt32(0x14B7FE5Du /* count */); set => Accessor.SetInt32(0x14B7FE5Du /* count */, value); }

    public string Option1
    { get => Accessor.GetString(0x3FB83248u /* option1 */); set => Accessor.SetString(0x3FB83248u /* option1 */, value); }

    public string Option2
    { get => Accessor.GetString(0x2F3B0376u /* option2 */); set => Accessor.SetString(0x2F3B0376u /* option2 */, value); }

    public string Option3
    { get => Accessor.GetString(0xA42AB59Fu /* option3 */); set => Accessor.SetString(0xA42AB59Fu /* option3 */, value); }

    public string Option4
    { get => Accessor.GetString(0x7DFC21A9u /* option4 */); set => Accessor.SetString(0x7DFC21A9u /* option4 */, value); }

    public string Option5
    { get => Accessor.GetString(0x446BA3CEu /* option5 */); set => Accessor.SetString(0x446BA3CEu /* option5 */, value); }
}
