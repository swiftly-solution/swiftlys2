using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CSGOInputHistoryEntryPBImpl : TypedProtobuf<CSGOInputHistoryEntryPB>, CSGOInputHistoryEntryPB
{
    public CSGOInputHistoryEntryPBImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public QAngle ViewAngles
    { get => Accessor.GetQAngle(2 /* view_angles */); set => Accessor.SetQAngle(2 /* view_angles */, value); }
    public int RenderTickCount
    { get => Accessor.GetInt32(4 /* render_tick_count */); set => Accessor.SetInt32(4 /* render_tick_count */, value); }
    public float RenderTickFraction
    { get => Accessor.GetFloat(5 /* render_tick_fraction */); set => Accessor.SetFloat(5 /* render_tick_fraction */, value); }
    public int PlayerTickCount
    { get => Accessor.GetInt32(6 /* player_tick_count */); set => Accessor.SetInt32(6 /* player_tick_count */, value); }
    public float PlayerTickFraction
    { get => Accessor.GetFloat(7 /* player_tick_fraction */); set => Accessor.SetFloat(7 /* player_tick_fraction */, value); }
    private CSGOInterpolationInfoPB_CLImpl? _ClInterp;
    public CSGOInterpolationInfoPB_CL ClInterp
    { get { var instance = _ClInterp ??= new CSGOInterpolationInfoPB_CLImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 12 /* cl_interp */)); return instance; } }
    private CSGOInterpolationInfoPBImpl? _SvInterp0;
    public CSGOInterpolationInfoPB SvInterp0
    { get { var instance = _SvInterp0 ??= new CSGOInterpolationInfoPBImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 13 /* sv_interp0 */)); return instance; } }
    private CSGOInterpolationInfoPBImpl? _SvInterp1;
    public CSGOInterpolationInfoPB SvInterp1
    { get { var instance = _SvInterp1 ??= new CSGOInterpolationInfoPBImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 14 /* sv_interp1 */)); return instance; } }
    private CSGOInterpolationInfoPBImpl? _PlayerInterp;
    public CSGOInterpolationInfoPB PlayerInterp
    { get { var instance = _PlayerInterp ??= new CSGOInterpolationInfoPBImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 15 /* player_interp */)); return instance; } }
    public int FrameNumber
    { get => Accessor.GetInt32(64 /* frame_number */); set => Accessor.SetInt32(64 /* frame_number */, value); }
    public int TargetEntIndex
    { get => Accessor.GetInt32(65 /* target_ent_index */); set => Accessor.SetInt32(65 /* target_ent_index */, value); }
    public Vector ShootPosition
    { get => Accessor.GetVector(66 /* shoot_position */); set => Accessor.SetVector(66 /* shoot_position */, value); }
    public Vector TargetHeadPosCheck
    { get => Accessor.GetVector(67 /* target_head_pos_check */); set => Accessor.SetVector(67 /* target_head_pos_check */, value); }
    public Vector TargetAbsPosCheck
    { get => Accessor.GetVector(68 /* target_abs_pos_check */); set => Accessor.SetVector(68 /* target_abs_pos_check */, value); }
    public QAngle TargetAbsAngCheck
    { get => Accessor.GetQAngle(69 /* target_abs_ang_check */); set => Accessor.SetQAngle(69 /* target_abs_ang_check */, value); }
}