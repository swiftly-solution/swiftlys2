using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CUserMessage_DllStatus_CVDiagnosticImpl : TypedProtobuf<CUserMessage_DllStatus_CVDiagnostic>, CUserMessage_DllStatus_CVDiagnostic
{
    public CUserMessage_DllStatus_CVDiagnosticImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public uint Id
    { get => Accessor.GetUInt32(1 /* id */); set => Accessor.SetUInt32(1 /* id */, value); }
    public uint Extended
    { get => Accessor.GetUInt32(2 /* extended */); set => Accessor.SetUInt32(2 /* extended */, value); }
    public ulong Value
    { get => Accessor.GetUInt64(3 /* value */); set => Accessor.SetUInt64(3 /* value */, value); }
    public string StringValue
    { get => Accessor.GetString(4 /* string_value */); set => Accessor.SetString(4 /* string_value */, value); }
}