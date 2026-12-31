using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CCSUsrMsg_KeyHintTextImpl : NetMessage<CCSUsrMsg_KeyHintText>, CCSUsrMsg_KeyHintText
{
    public CCSUsrMsg_KeyHintTextImpl(nint handle, bool isManuallyAllocated) : base(handle, isManuallyAllocated)
    {
    }

    private IProtobufRepeatedFieldValueType<string>? _Messages;
    public IProtobufRepeatedFieldValueType<string> Messages
    { get => _Messages ??= new ProtobufRepeatedFieldValueType<string>(Accessor, 1 /* messages */); }
}