using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CUserMessage_Diagnostic_ResponseImpl : TypedProtobuf<CUserMessage_Diagnostic_Response>, CUserMessage_Diagnostic_Response
{
    public CUserMessage_Diagnostic_ResponseImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    private IProtobufRepeatedFieldSubMessageType<CUserMessage_Diagnostic_Response_Diagnostic>? _Diagnostics;
    public IProtobufRepeatedFieldSubMessageType<CUserMessage_Diagnostic_Response_Diagnostic> Diagnostics
    { get => _Diagnostics ??= new ProtobufRepeatedFieldSubMessageType<CUserMessage_Diagnostic_Response_Diagnostic>(Accessor, 1 /* diagnostics */); }
    public int BuildVersion
    { get => Accessor.GetInt32(2 /* build_version */); set => Accessor.SetInt32(2 /* build_version */, value); }
    public int Instance
    { get => Accessor.GetInt32(3 /* instance */); set => Accessor.SetInt32(3 /* instance */, value); }
    public long StartTime
    { get => Accessor.GetInt64(4 /* start_time */); set => Accessor.SetInt64(4 /* start_time */, value); }
    public int Osversion
    { get => Accessor.GetInt32(5 /* osversion */); set => Accessor.SetInt32(5 /* osversion */, value); }
    public int Platform
    { get => Accessor.GetInt32(6 /* platform */); set => Accessor.SetInt32(6 /* platform */, value); }
}