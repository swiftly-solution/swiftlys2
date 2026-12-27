using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CSVCMsg_RconServerDetailsImpl : NetMessage<CSVCMsg_RconServerDetails>, CSVCMsg_RconServerDetails
{
    public CSVCMsg_RconServerDetailsImpl(nint handle, bool isManuallyAllocated) : base(handle, isManuallyAllocated)
    {
    }

    public byte[] Token
    { get => Accessor.GetBytes(1 /* token */); set => Accessor.SetBytes(1 /* token */, value); }
    public string Details
    { get => Accessor.GetString(2 /* details */); set => Accessor.SetString(2 /* details */, value); }
}