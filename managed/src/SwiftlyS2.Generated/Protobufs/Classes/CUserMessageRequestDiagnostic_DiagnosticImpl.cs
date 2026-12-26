using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CUserMessageRequestDiagnostic_DiagnosticImpl : TypedProtobuf<CUserMessageRequestDiagnostic_Diagnostic>, CUserMessageRequestDiagnostic_Diagnostic
{
    public CUserMessageRequestDiagnostic_DiagnosticImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public int Index
    { get => Accessor.GetInt32(1 /* index */); set => Accessor.SetInt32(1 /* index */, value); }
    public long Offset
    { get => Accessor.GetInt64(2 /* offset */); set => Accessor.SetInt64(2 /* offset */, value); }
    public int Param
    { get => Accessor.GetInt32(3 /* param */); set => Accessor.SetInt32(3 /* param */, value); }
    public int Length
    { get => Accessor.GetInt32(4 /* length */); set => Accessor.SetInt32(4 /* length */, value); }
    public int Type
    { get => Accessor.GetInt32(5 /* type */); set => Accessor.SetInt32(5 /* type */, value); }
    public long Base
    { get => Accessor.GetInt64(6 /* base */); set => Accessor.SetInt64(6 /* base */, value); }
    public long Range
    { get => Accessor.GetInt64(7 /* range */); set => Accessor.SetInt64(7 /* range */, value); }
    public long Extent
    { get => Accessor.GetInt64(8 /* extent */); set => Accessor.SetInt64(8 /* extent */, value); }
    public long Detail
    { get => Accessor.GetInt64(9 /* detail */); set => Accessor.SetInt64(9 /* detail */, value); }
    public string Name
    { get => Accessor.GetString(10 /* name */); set => Accessor.SetString(10 /* name */, value); }
    public string Alias
    { get => Accessor.GetString(11 /* alias */); set => Accessor.SetString(11 /* alias */, value); }
    public byte[] Vardetail
    { get => Accessor.GetBytes(12 /* vardetail */); set => Accessor.SetBytes(12 /* vardetail */, value); }
    public int Context
    { get => Accessor.GetInt32(13 /* context */); set => Accessor.SetInt32(13 /* context */, value); }
}