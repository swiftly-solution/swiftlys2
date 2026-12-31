using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CCSUsrMsg_RadioTextImpl : NetMessage<CCSUsrMsg_RadioText>, CCSUsrMsg_RadioText
{
    public CCSUsrMsg_RadioTextImpl(nint handle, bool isManuallyAllocated) : base(handle, isManuallyAllocated)
    {
    }

    public int MsgDst
    { get => Accessor.GetInt32(1 /* msg_dst */); set => Accessor.SetInt32(1 /* msg_dst */, value); }
    public int Client
    { get => Accessor.GetInt32(2 /* client */); set => Accessor.SetInt32(2 /* client */, value); }
    public string MsgName
    { get => Accessor.GetString(3 /* msg_name */); set => Accessor.SetString(3 /* msg_name */, value); }
    private IProtobufRepeatedFieldValueType<string>? _Params;
    public IProtobufRepeatedFieldValueType<string> Params
    { get => _Params ??= new ProtobufRepeatedFieldValueType<string>(Accessor, 4 /* params */); }
}