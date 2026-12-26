using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CCSUsrMsg_HudMsgImpl : NetMessage<CCSUsrMsg_HudMsg>, CCSUsrMsg_HudMsg
{
    public CCSUsrMsg_HudMsgImpl(nint handle, bool isManuallyAllocated) : base(handle, isManuallyAllocated)
    {
    }

    public int Channel
    { get => Accessor.GetInt32(1 /* channel */); set => Accessor.SetInt32(1 /* channel */, value); }
    public Vector2D Pos
    { get => Accessor.GetVector2D(2 /* pos */); set => Accessor.SetVector2D(2 /* pos */, value); }
    public Color Clr1
    { get => Accessor.GetColor(3 /* clr1 */); set => Accessor.SetColor(3 /* clr1 */, value); }
    public Color Clr2
    { get => Accessor.GetColor(4 /* clr2 */); set => Accessor.SetColor(4 /* clr2 */, value); }
    public int Effect
    { get => Accessor.GetInt32(5 /* effect */); set => Accessor.SetInt32(5 /* effect */, value); }
    public float FadeInTime
    { get => Accessor.GetFloat(6 /* fade_in_time */); set => Accessor.SetFloat(6 /* fade_in_time */, value); }
    public float FadeOutTime
    { get => Accessor.GetFloat(7 /* fade_out_time */); set => Accessor.SetFloat(7 /* fade_out_time */, value); }
    public float HoldTime
    { get => Accessor.GetFloat(9 /* hold_time */); set => Accessor.SetFloat(9 /* hold_time */, value); }
    public float FxTime
    { get => Accessor.GetFloat(10 /* fx_time */); set => Accessor.SetFloat(10 /* fx_time */, value); }
    public string Text
    { get => Accessor.GetString(11 /* text */); set => Accessor.SetString(11 /* text */, value); }
}