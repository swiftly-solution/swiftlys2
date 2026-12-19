using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CCLCMsg_HltvFixupOperatorTickImpl : TypedProtobuf<CCLCMsg_HltvFixupOperatorTick>, CCLCMsg_HltvFixupOperatorTick
{
    public CCLCMsg_HltvFixupOperatorTickImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public int Tick
    { get => Accessor.GetInt32(1 /* tick */); set => Accessor.SetInt32(1 /* tick */, value); }
    public byte[] PropsData
    { get => Accessor.GetBytes(2 /* props_data */); set => Accessor.SetBytes(2 /* props_data */, value); }
    public Vector Origin
    { get => Accessor.GetVector(3 /* origin */); set => Accessor.SetVector(3 /* origin */, value); }
    public QAngle EyeAngles
    { get => Accessor.GetQAngle(4 /* eye_angles */); set => Accessor.SetQAngle(4 /* eye_angles */, value); }
    public int ObserverMode
    { get => Accessor.GetInt32(5 /* observer_mode */); set => Accessor.SetInt32(5 /* observer_mode */, value); }
    public bool CameramanScoreboard
    { get => Accessor.GetBool(6 /* cameraman_scoreboard */); set => Accessor.SetBool(6 /* cameraman_scoreboard */, value); }
    public int ObserverTarget
    { get => Accessor.GetInt32(7 /* observer_target */); set => Accessor.SetInt32(7 /* observer_target */, value); }
    public Vector ViewOffset
    { get => Accessor.GetVector(8 /* view_offset */); set => Accessor.SetVector(8 /* view_offset */, value); }
}