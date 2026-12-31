using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class ProtoFlattenedSerializer_tImpl : TypedProtobuf<ProtoFlattenedSerializer_t>, ProtoFlattenedSerializer_t
{
    public ProtoFlattenedSerializer_tImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public int SerializerNameSym
    { get => Accessor.GetInt32(1 /* serializer_name_sym */); set => Accessor.SetInt32(1 /* serializer_name_sym */, value); }
    public int SerializerVersion
    { get => Accessor.GetInt32(2 /* serializer_version */); set => Accessor.SetInt32(2 /* serializer_version */, value); }
    private IProtobufRepeatedFieldValueType<int>? _FieldsIndex;
    public IProtobufRepeatedFieldValueType<int> FieldsIndex
    { get => _FieldsIndex ??= new ProtobufRepeatedFieldValueType<int>(Accessor, 3 /* fields_index */); }
}