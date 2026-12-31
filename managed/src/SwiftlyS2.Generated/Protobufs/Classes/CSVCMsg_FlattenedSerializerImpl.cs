using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CSVCMsg_FlattenedSerializerImpl : NetMessage<CSVCMsg_FlattenedSerializer>, CSVCMsg_FlattenedSerializer
{
    public CSVCMsg_FlattenedSerializerImpl(nint handle, bool isManuallyAllocated) : base(handle, isManuallyAllocated)
    {
    }

    private IProtobufRepeatedFieldSubMessageType<ProtoFlattenedSerializer_t>? _Serializers;
    public IProtobufRepeatedFieldSubMessageType<ProtoFlattenedSerializer_t> Serializers
    { get => _Serializers ??= new ProtobufRepeatedFieldSubMessageType<ProtoFlattenedSerializer_t>(Accessor, 1 /* serializers */); }
    private IProtobufRepeatedFieldValueType<string>? _Symbols;
    public IProtobufRepeatedFieldValueType<string> Symbols
    { get => _Symbols ??= new ProtobufRepeatedFieldValueType<string>(Accessor, 2 /* symbols */); }
    private IProtobufRepeatedFieldSubMessageType<ProtoFlattenedSerializerField_t>? _Fields;
    public IProtobufRepeatedFieldSubMessageType<ProtoFlattenedSerializerField_t> Fields
    { get => _Fields ??= new ProtobufRepeatedFieldSubMessageType<ProtoFlattenedSerializerField_t>(Accessor, 3 /* fields */); }
    private ProtoCoordSizeParams_tImpl? _CoordSizeParams;
    public ProtoCoordSizeParams_t CoordSizeParams
    { get { var instance = _CoordSizeParams ??= new ProtoCoordSizeParams_tImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 4 /* coord_size_params */)); return instance; } }
}