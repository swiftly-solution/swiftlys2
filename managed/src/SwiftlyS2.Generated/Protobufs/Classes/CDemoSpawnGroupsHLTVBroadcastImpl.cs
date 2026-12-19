using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CDemoSpawnGroupsHLTVBroadcastImpl : TypedProtobuf<CDemoSpawnGroupsHLTVBroadcast>, CDemoSpawnGroupsHLTVBroadcast
{
    public CDemoSpawnGroupsHLTVBroadcastImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public byte[] Data
    { get => Accessor.GetBytes(1 /* data */); set => Accessor.SetBytes(1 /* data */, value); }
}