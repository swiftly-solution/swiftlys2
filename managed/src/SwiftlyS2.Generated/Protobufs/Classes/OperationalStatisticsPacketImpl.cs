using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class OperationalStatisticsPacketImpl : TypedProtobuf<OperationalStatisticsPacket>, OperationalStatisticsPacket
{
    public OperationalStatisticsPacketImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public int Packetid
    { get => Accessor.GetInt32(1 /* packetid */); set => Accessor.SetInt32(1 /* packetid */, value); }
    public int Mstimestamp
    { get => Accessor.GetInt32(2 /* mstimestamp */); set => Accessor.SetInt32(2 /* mstimestamp */, value); }
    private IProtobufRepeatedFieldSubMessageType<OperationalStatisticElement>? _Values;
    public IProtobufRepeatedFieldSubMessageType<OperationalStatisticElement> Values
    { get => _Values ??= new ProtobufRepeatedFieldSubMessageType<OperationalStatisticElement>(Accessor, 3 /* values */); }
}