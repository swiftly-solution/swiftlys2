using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class AccountActivityImpl : TypedProtobuf<AccountActivity>, AccountActivity
{
    public AccountActivityImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public uint Activity
    { get => Accessor.GetUInt32(1 /* activity */); set => Accessor.SetUInt32(1 /* activity */, value); }
    public uint Mode
    { get => Accessor.GetUInt32(2 /* mode */); set => Accessor.SetUInt32(2 /* mode */, value); }
    public uint Map
    { get => Accessor.GetUInt32(3 /* map */); set => Accessor.SetUInt32(3 /* map */, value); }
    public ulong Matchid
    { get => Accessor.GetUInt64(4 /* matchid */); set => Accessor.SetUInt64(4 /* matchid */, value); }
}