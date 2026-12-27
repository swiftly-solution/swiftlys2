using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CUserMessageCameraTransition_Transition_DataDrivenImpl : TypedProtobuf<CUserMessageCameraTransition_Transition_DataDriven>, CUserMessageCameraTransition_Transition_DataDriven
{
    public CUserMessageCameraTransition_Transition_DataDrivenImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public string Filename
    { get => Accessor.GetString(1 /* filename */); set => Accessor.SetString(1 /* filename */, value); }
    public int AttachEntIndex
    { get => Accessor.GetInt32(2 /* attach_ent_index */); set => Accessor.SetInt32(2 /* attach_ent_index */, value); }
    public float Duration
    { get => Accessor.GetFloat(3 /* duration */); set => Accessor.SetFloat(3 /* duration */, value); }
}