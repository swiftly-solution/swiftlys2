using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CDemoSaveGameImpl : TypedProtobuf<CDemoSaveGame>, CDemoSaveGame
{
    public CDemoSaveGameImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public byte[] Data
    { get => Accessor.GetBytes(1 /* data */); set => Accessor.SetBytes(1 /* data */, value); }
    public ulong SteamId
    { get => Accessor.GetUInt64(2 /* steam_id */); set => Accessor.SetUInt64(2 /* steam_id */, value); }
    public ulong Signature
    { get => Accessor.GetUInt64(3 /* signature */); set => Accessor.SetUInt64(3 /* signature */, value); }
    public int Version
    { get => Accessor.GetInt32(4 /* version */); set => Accessor.SetInt32(4 /* version */, value); }
}