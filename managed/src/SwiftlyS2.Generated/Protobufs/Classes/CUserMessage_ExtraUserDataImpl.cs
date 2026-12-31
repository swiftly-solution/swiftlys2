using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CUserMessage_ExtraUserDataImpl : NetMessage<CUserMessage_ExtraUserData>, CUserMessage_ExtraUserData
{
    public CUserMessage_ExtraUserDataImpl(nint handle, bool isManuallyAllocated) : base(handle, isManuallyAllocated)
    {
    }

    public int Item
    { get => Accessor.GetInt32(1 /* item */); set => Accessor.SetInt32(1 /* item */, value); }
    public long Value1
    { get => Accessor.GetInt64(2 /* value1 */); set => Accessor.SetInt64(2 /* value1 */, value); }
    public long Value2
    { get => Accessor.GetInt64(3 /* value2 */); set => Accessor.SetInt64(3 /* value2 */, value); }
    private IProtobufRepeatedFieldValueType<byte[]>? _Detail1;
    public IProtobufRepeatedFieldValueType<byte[]> Detail1
    { get => _Detail1 ??= new ProtobufRepeatedFieldValueType<byte[]>(Accessor, 4 /* detail1 */); }
    private IProtobufRepeatedFieldValueType<byte[]>? _Detail2;
    public IProtobufRepeatedFieldValueType<byte[]> Detail2
    { get => _Detail2 ??= new ProtobufRepeatedFieldValueType<byte[]>(Accessor, 5 /* detail2 */); }
}