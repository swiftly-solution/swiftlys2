using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgGCMultiplexMessageImpl : TypedProtobuf<CMsgGCMultiplexMessage>, CMsgGCMultiplexMessage
{
    public CMsgGCMultiplexMessageImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public uint Msgtype
    { get => Accessor.GetUInt32(1 /* msgtype */); set => Accessor.SetUInt32(1 /* msgtype */, value); }
    public byte[] Payload
    { get => Accessor.GetBytes(2 /* payload */); set => Accessor.SetBytes(2 /* payload */, value); }
    private IProtobufRepeatedFieldValueType<ulong>? _Steamids;
    public IProtobufRepeatedFieldValueType<ulong> Steamids
    { get => _Steamids ??= new ProtobufRepeatedFieldValueType<ulong>(Accessor, 3 /* steamids */); }
    public bool Replytogc
    { get => Accessor.GetBool(4 /* replytogc */); set => Accessor.SetBool(4 /* replytogc */, value); }
}