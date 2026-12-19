using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class IpAddressMaskImpl : TypedProtobuf<IpAddressMask>, IpAddressMask
{
    public IpAddressMaskImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public uint A
    { get => Accessor.GetUInt32(1 /* a */); set => Accessor.SetUInt32(1 /* a */, value); }
    public uint B
    { get => Accessor.GetUInt32(2 /* b */); set => Accessor.SetUInt32(2 /* b */, value); }
    public uint C
    { get => Accessor.GetUInt32(3 /* c */); set => Accessor.SetUInt32(3 /* c */, value); }
    public uint D
    { get => Accessor.GetUInt32(4 /* d */); set => Accessor.SetUInt32(4 /* d */, value); }
    public uint Bits
    { get => Accessor.GetUInt32(5 /* bits */); set => Accessor.SetUInt32(5 /* bits */, value); }
    public uint Token
    { get => Accessor.GetUInt32(6 /* token */); set => Accessor.SetUInt32(6 /* token */, value); }
}