using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class ProtoFlattenedSerializerField_tImpl : TypedProtobuf<ProtoFlattenedSerializerField_t>, ProtoFlattenedSerializerField_t
{
    public ProtoFlattenedSerializerField_tImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public int VarTypeSym
    { get => Accessor.GetInt32(1 /* var_type_sym */); set => Accessor.SetInt32(1 /* var_type_sym */, value); }
    public int VarNameSym
    { get => Accessor.GetInt32(2 /* var_name_sym */); set => Accessor.SetInt32(2 /* var_name_sym */, value); }
    public int BitCount
    { get => Accessor.GetInt32(3 /* bit_count */); set => Accessor.SetInt32(3 /* bit_count */, value); }
    public float LowValue
    { get => Accessor.GetFloat(4 /* low_value */); set => Accessor.SetFloat(4 /* low_value */, value); }
    public float HighValue
    { get => Accessor.GetFloat(5 /* high_value */); set => Accessor.SetFloat(5 /* high_value */, value); }
    public int EncodeFlags
    { get => Accessor.GetInt32(6 /* encode_flags */); set => Accessor.SetInt32(6 /* encode_flags */, value); }
    public int FieldSerializerNameSym
    { get => Accessor.GetInt32(7 /* field_serializer_name_sym */); set => Accessor.SetInt32(7 /* field_serializer_name_sym */, value); }
    public int FieldSerializerVersion
    { get => Accessor.GetInt32(8 /* field_serializer_version */); set => Accessor.SetInt32(8 /* field_serializer_version */, value); }
    public int SendNodeSym
    { get => Accessor.GetInt32(9 /* send_node_sym */); set => Accessor.SetInt32(9 /* send_node_sym */, value); }
    public int VarEncoderSym
    { get => Accessor.GetInt32(10 /* var_encoder_sym */); set => Accessor.SetInt32(10 /* var_encoder_sym */, value); }
    private IProtobufRepeatedFieldSubMessageType<ProtoFlattenedSerializerField_t_polymorphic_field_t>? _PolymorphicTypes;
    public IProtobufRepeatedFieldSubMessageType<ProtoFlattenedSerializerField_t_polymorphic_field_t> PolymorphicTypes
    { get => _PolymorphicTypes ??= new ProtobufRepeatedFieldSubMessageType<ProtoFlattenedSerializerField_t_polymorphic_field_t>(Accessor, 11 /* polymorphic_types */); }
    public int VarSerializerSym
    { get => Accessor.GetInt32(12 /* var_serializer_sym */); set => Accessor.SetInt32(12 /* var_serializer_sym */, value); }
    private ProtoFlattenedSerializerField_t_proto_enum_info_tImpl? _VarEnumInfo;
    public ProtoFlattenedSerializerField_t_proto_enum_info_t VarEnumInfo
    { get { var instance = _VarEnumInfo ??= new ProtoFlattenedSerializerField_t_proto_enum_info_tImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 13 /* var_enum_info */)); return instance; } }
}