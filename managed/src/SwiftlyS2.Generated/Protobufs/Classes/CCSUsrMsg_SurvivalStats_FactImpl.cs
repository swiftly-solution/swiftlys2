using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CCSUsrMsg_SurvivalStats_FactImpl : TypedProtobuf<CCSUsrMsg_SurvivalStats_Fact>, CCSUsrMsg_SurvivalStats_Fact
{
    public CCSUsrMsg_SurvivalStats_FactImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public int Type
    { get => Accessor.GetInt32(1 /* type */); set => Accessor.SetInt32(1 /* type */, value); }
    public int Display
    { get => Accessor.GetInt32(2 /* display */); set => Accessor.SetInt32(2 /* display */, value); }
    public int Value
    { get => Accessor.GetInt32(3 /* value */); set => Accessor.SetInt32(3 /* value */, value); }
    public float Interestingness
    { get => Accessor.GetFloat(4 /* interestingness */); set => Accessor.SetFloat(4 /* interestingness */, value); }
}