using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CCSUsrMsg_ShootInfoImpl : NetMessage<CCSUsrMsg_ShootInfo>, CCSUsrMsg_ShootInfo
{
    public CCSUsrMsg_ShootInfoImpl(nint handle, bool isManuallyAllocated) : base(handle, isManuallyAllocated)
    {
    }

    public int FrameNumber
    { get => Accessor.GetInt32(1 /* frame_number */); set => Accessor.SetInt32(1 /* frame_number */, value); }
    private IProtobufRepeatedFieldSubMessageType<CMsgTransform>? _HitboxTransforms;
    public IProtobufRepeatedFieldSubMessageType<CMsgTransform> HitboxTransforms
    { get => _HitboxTransforms ??= new ProtobufRepeatedFieldSubMessageType<CMsgTransform>(Accessor, 2 /* hitbox_transforms */); }
    public Vector ShootPos
    { get => Accessor.GetVector(3 /* shoot_pos */); set => Accessor.SetVector(3 /* shoot_pos */, value); }
    public QAngle ShootDir
    { get => Accessor.GetQAngle(4 /* shoot_dir */); set => Accessor.SetQAngle(4 /* shoot_dir */, value); }
}