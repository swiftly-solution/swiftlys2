using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CUserMessageRequestDiagnosticImpl : NetMessage<CUserMessageRequestDiagnostic>, CUserMessageRequestDiagnostic
{
    public CUserMessageRequestDiagnosticImpl(nint handle, bool isManuallyAllocated) : base(handle, isManuallyAllocated)
    {
    }

    private IProtobufRepeatedFieldSubMessageType<CUserMessageRequestDiagnostic_Diagnostic>? _Diagnostics;
    public IProtobufRepeatedFieldSubMessageType<CUserMessageRequestDiagnostic_Diagnostic> Diagnostics
    { get => _Diagnostics ??= new ProtobufRepeatedFieldSubMessageType<CUserMessageRequestDiagnostic_Diagnostic>(Accessor, 1 /* diagnostics */); }
}