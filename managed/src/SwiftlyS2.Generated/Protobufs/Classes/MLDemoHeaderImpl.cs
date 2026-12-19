using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class MLDemoHeaderImpl : TypedProtobuf<MLDemoHeader>, MLDemoHeader
{
    public MLDemoHeaderImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public string MapName
    { get => Accessor.GetString(1 /* map_name */); set => Accessor.SetString(1 /* map_name */, value); }
    public int TickRate
    { get => Accessor.GetInt32(2 /* tick_rate */); set => Accessor.SetInt32(2 /* tick_rate */, value); }
    public uint Version
    { get => Accessor.GetUInt32(3 /* version */); set => Accessor.SetUInt32(3 /* version */, value); }
    public uint SteamUniverse
    { get => Accessor.GetUInt32(4 /* steam_universe */); set => Accessor.SetUInt32(4 /* steam_universe */, value); }
}