using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgClientWelcome_LocationImpl : TypedProtobuf<CMsgClientWelcome_Location>, CMsgClientWelcome_Location
{
    public CMsgClientWelcome_LocationImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public float Latitude
    { get => Accessor.GetFloat(1 /* latitude */); set => Accessor.SetFloat(1 /* latitude */, value); }
    public float Longitude
    { get => Accessor.GetFloat(2 /* longitude */); set => Accessor.SetFloat(2 /* longitude */, value); }
    public string Country
    { get => Accessor.GetString(3 /* country */); set => Accessor.SetString(3 /* country */, value); }
}