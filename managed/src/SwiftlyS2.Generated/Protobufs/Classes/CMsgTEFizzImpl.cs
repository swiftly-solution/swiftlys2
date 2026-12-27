using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgTEFizzImpl : NetMessage<CMsgTEFizz>, CMsgTEFizz
{
    public CMsgTEFizzImpl(nint handle, bool isManuallyAllocated) : base(handle, isManuallyAllocated)
    {
    }

    public int Entity
    { get => Accessor.GetInt32(1 /* entity */); set => Accessor.SetInt32(1 /* entity */, value); }
    public uint Density
    { get => Accessor.GetUInt32(2 /* density */); set => Accessor.SetUInt32(2 /* density */, value); }
    public int Current
    { get => Accessor.GetInt32(3 /* current */); set => Accessor.SetInt32(3 /* current */, value); }
}