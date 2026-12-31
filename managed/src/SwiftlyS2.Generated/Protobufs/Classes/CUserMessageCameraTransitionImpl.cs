using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CUserMessageCameraTransitionImpl : NetMessage<CUserMessageCameraTransition>, CUserMessageCameraTransition
{
    public CUserMessageCameraTransitionImpl(nint handle, bool isManuallyAllocated) : base(handle, isManuallyAllocated)
    {
    }

    public uint CameraType
    { get => Accessor.GetUInt32(1 /* camera_type */); set => Accessor.SetUInt32(1 /* camera_type */, value); }
    public float Duration
    { get => Accessor.GetFloat(2 /* duration */); set => Accessor.SetFloat(2 /* duration */, value); }
    private CUserMessageCameraTransition_Transition_DataDrivenImpl? _ParamsDataDriven;
    public CUserMessageCameraTransition_Transition_DataDriven ParamsDataDriven
    { get { var instance = _ParamsDataDriven ??= new CUserMessageCameraTransition_Transition_DataDrivenImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 3 /* params_data_driven */)); return instance; } }
}