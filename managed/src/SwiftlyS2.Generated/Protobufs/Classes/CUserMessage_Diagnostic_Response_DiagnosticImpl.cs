using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CUserMessage_Diagnostic_Response_DiagnosticImpl : TypedProtobuf<CUserMessage_Diagnostic_Response_Diagnostic>, CUserMessage_Diagnostic_Response_Diagnostic
{
    public CUserMessage_Diagnostic_Response_DiagnosticImpl(nint handle, bool isManuallyAllocated) : base(handle)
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
    public byte[] Detail
    { get => Accessor.GetBytes(5 /* detail */); set => Accessor.SetBytes(5 /* detail */, value); }
    public long Base
    { get => Accessor.GetInt64(6 /* base */); set => Accessor.SetInt64(6 /* base */, value); }
    public long Range
    { get => Accessor.GetInt64(7 /* range */); set => Accessor.SetInt64(7 /* range */, value); }
    public int Type
    { get => Accessor.GetInt32(8 /* type */); set => Accessor.SetInt32(8 /* type */, value); }
    public string Name
    { get => Accessor.GetString(10 /* name */); set => Accessor.SetString(10 /* name */, value); }
    public string Alias
    { get => Accessor.GetString(11 /* alias */); set => Accessor.SetString(11 /* alias */, value); }
    public byte[] Backup
    { get => Accessor.GetBytes(12 /* backup */); set => Accessor.SetBytes(12 /* backup */, value); }
    public int Context
    { get => Accessor.GetInt32(13 /* context */); set => Accessor.SetInt32(13 /* context */, value); }
    public long Control
    { get => Accessor.GetInt64(14 /* control */); set => Accessor.SetInt64(14 /* control */, value); }
    public long Augment
    { get => Accessor.GetInt64(15 /* augment */); set => Accessor.SetInt64(15 /* augment */, value); }
    public long Placebo
    { get => Accessor.GetInt64(16 /* placebo */); set => Accessor.SetInt64(16 /* placebo */, value); }
}