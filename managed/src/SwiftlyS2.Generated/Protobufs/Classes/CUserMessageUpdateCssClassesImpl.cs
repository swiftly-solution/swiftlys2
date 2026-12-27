using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CUserMessageUpdateCssClassesImpl : NetMessage<CUserMessageUpdateCssClasses>, CUserMessageUpdateCssClasses
{
    public CUserMessageUpdateCssClassesImpl(nint handle, bool isManuallyAllocated) : base(handle, isManuallyAllocated)
    {
    }

    public int TargetWorldPanel
    { get => Accessor.GetInt32(1 /* target_world_panel */); set => Accessor.SetInt32(1 /* target_world_panel */, value); }
    public string CssClasses
    { get => Accessor.GetString(2 /* css_classes */); set => Accessor.SetString(2 /* css_classes */, value); }
    public bool IsAdd
    { get => Accessor.GetBool(3 /* is_add */); set => Accessor.SetBool(3 /* is_add */, value); }
}