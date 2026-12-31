using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CDemoFullPacketImpl : TypedProtobuf<CDemoFullPacket>, CDemoFullPacket
{
    public CDemoFullPacketImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    private CDemoStringTablesImpl? _StringTable;
    public CDemoStringTables StringTable
    { get { var instance = _StringTable ??= new CDemoStringTablesImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 1 /* string_table */)); return instance; } }
    private CDemoPacketImpl? _Packet;
    public CDemoPacket Packet
    { get { var instance = _Packet ??= new CDemoPacketImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 2 /* packet */)); return instance; } }
}