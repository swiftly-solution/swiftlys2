using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgTEFireBullets_ExtraImpl : TypedProtobuf<CMsgTEFireBullets_Extra>, CMsgTEFireBullets_Extra
{
    public CMsgTEFireBullets_ExtraImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public QAngle AimPunch
    { get => Accessor.GetQAngle(1 /* aim_punch */); set => Accessor.SetQAngle(1 /* aim_punch */, value); }
    public int AttackTickCount
    { get => Accessor.GetInt32(2 /* attack_tick_count */); set => Accessor.SetInt32(2 /* attack_tick_count */, value); }
    public float AttackTickFrac
    { get => Accessor.GetFloat(3 /* attack_tick_frac */); set => Accessor.SetFloat(3 /* attack_tick_frac */, value); }
    public int RenderTickCount
    { get => Accessor.GetInt32(4 /* render_tick_count */); set => Accessor.SetInt32(4 /* render_tick_count */, value); }
    public float RenderTickFrac
    { get => Accessor.GetFloat(5 /* render_tick_frac */); set => Accessor.SetFloat(5 /* render_tick_frac */, value); }
    public float InaccuracyMove
    { get => Accessor.GetFloat(6 /* inaccuracy_move */); set => Accessor.SetFloat(6 /* inaccuracy_move */, value); }
    public float InaccuracyAir
    { get => Accessor.GetFloat(7 /* inaccuracy_air */); set => Accessor.SetFloat(7 /* inaccuracy_air */, value); }
    public int Type
    { get => Accessor.GetInt32(8 /* type */); set => Accessor.SetInt32(8 /* type */, value); }
}