using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CUserMessage_DllStatusImpl : TypedProtobuf<CUserMessage_DllStatus>, CUserMessage_DllStatus
{
    public CUserMessage_DllStatusImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public string FileReport
    { get => Accessor.GetString(1 /* file_report */); set => Accessor.SetString(1 /* file_report */, value); }
    public string CommandLine
    { get => Accessor.GetString(2 /* command_line */); set => Accessor.SetString(2 /* command_line */, value); }
    public uint TotalFiles
    { get => Accessor.GetUInt32(3 /* total_files */); set => Accessor.SetUInt32(3 /* total_files */, value); }
    public uint ProcessId
    { get => Accessor.GetUInt32(4 /* process_id */); set => Accessor.SetUInt32(4 /* process_id */, value); }
    public int Osversion
    { get => Accessor.GetInt32(5 /* osversion */); set => Accessor.SetInt32(5 /* osversion */, value); }
    public ulong ClientTime
    { get => Accessor.GetUInt64(6 /* client_time */); set => Accessor.SetUInt64(6 /* client_time */, value); }
    private IProtobufRepeatedFieldSubMessageType<CUserMessage_DllStatus_CVDiagnostic>? _Diagnostics;
    public IProtobufRepeatedFieldSubMessageType<CUserMessage_DllStatus_CVDiagnostic> Diagnostics
    { get => _Diagnostics ??= new ProtobufRepeatedFieldSubMessageType<CUserMessage_DllStatus_CVDiagnostic>(Accessor, 7 /* diagnostics */); }
    private IProtobufRepeatedFieldSubMessageType<CUserMessage_DllStatus_CModule>? _Modules;
    public IProtobufRepeatedFieldSubMessageType<CUserMessage_DllStatus_CModule> Modules
    { get => _Modules ??= new ProtobufRepeatedFieldSubMessageType<CUserMessage_DllStatus_CModule>(Accessor, 8 /* modules */); }
}