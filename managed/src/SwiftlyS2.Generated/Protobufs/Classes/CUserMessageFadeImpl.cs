using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CUserMessageFadeImpl : NetMessage<CUserMessageFade>, CUserMessageFade
{
    public CUserMessageFadeImpl(nint handle, bool isManuallyAllocated) : base(handle, isManuallyAllocated)
    {
    }

    public uint Duration
    { get => Accessor.GetUInt32(1 /* duration */); set => Accessor.SetUInt32(1 /* duration */, value); }
    public uint HoldTime
    { get => Accessor.GetUInt32(2 /* hold_time */); set => Accessor.SetUInt32(2 /* hold_time */, value); }
    public uint Flags
    { get => Accessor.GetUInt32(3 /* flags */); set => Accessor.SetUInt32(3 /* flags */, value); }
    public uint Color
    { get => Accessor.GetUInt32(4 /* color */); set => Accessor.SetUInt32(4 /* color */, value); }
}