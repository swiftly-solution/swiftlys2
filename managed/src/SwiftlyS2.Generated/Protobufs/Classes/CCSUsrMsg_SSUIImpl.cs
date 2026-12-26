using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CCSUsrMsg_SSUIImpl : NetMessage<CCSUsrMsg_SSUI>, CCSUsrMsg_SSUI
{
    public CCSUsrMsg_SSUIImpl(nint handle, bool isManuallyAllocated) : base(handle, isManuallyAllocated)
    {
    }

    public bool Show
    { get => Accessor.GetBool(1 /* show */); set => Accessor.SetBool(1 /* show */, value); }
    public float StartTime
    { get => Accessor.GetFloat(2 /* start_time */); set => Accessor.SetFloat(2 /* start_time */, value); }
    public float EndTime
    { get => Accessor.GetFloat(3 /* end_time */); set => Accessor.SetFloat(3 /* end_time */, value); }
}