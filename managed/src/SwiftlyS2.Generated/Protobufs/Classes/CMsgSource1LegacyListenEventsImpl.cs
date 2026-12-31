using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgSource1LegacyListenEventsImpl : NetMessage<CMsgSource1LegacyListenEvents>, CMsgSource1LegacyListenEvents
{
    public CMsgSource1LegacyListenEventsImpl(nint handle, bool isManuallyAllocated) : base(handle, isManuallyAllocated)
    {
    }

    public int Playerslot
    { get => Accessor.GetInt32(1 /* playerslot */); set => Accessor.SetInt32(1 /* playerslot */, value); }
    private IProtobufRepeatedFieldValueType<uint>? _Eventarraybits;
    public IProtobufRepeatedFieldValueType<uint> Eventarraybits
    { get => _Eventarraybits ??= new ProtobufRepeatedFieldValueType<uint>(Accessor, 2 /* eventarraybits */); }
}