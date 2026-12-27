using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CUserMessageRequestInventoryImpl : NetMessage<CUserMessageRequestInventory>, CUserMessageRequestInventory
{
    public CUserMessageRequestInventoryImpl(nint handle, bool isManuallyAllocated) : base(handle, isManuallyAllocated)
    {
    }

    public int Inventory
    { get => Accessor.GetInt32(1 /* inventory */); set => Accessor.SetInt32(1 /* inventory */, value); }
    public int Offset
    { get => Accessor.GetInt32(2 /* offset */); set => Accessor.SetInt32(2 /* offset */, value); }
    public int Options
    { get => Accessor.GetInt32(3 /* options */); set => Accessor.SetInt32(3 /* options */, value); }
}