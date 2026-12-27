using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CUIFontFilePBImpl : TypedProtobuf<CUIFontFilePB>, CUIFontFilePB
{
    public CUIFontFilePBImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public string FontFileName
    { get => Accessor.GetString(1 /* font_file_name */); set => Accessor.SetString(1 /* font_file_name */, value); }
    public byte[] OpentypeFontData
    { get => Accessor.GetBytes(2 /* opentype_font_data */); set => Accessor.SetBytes(2 /* opentype_font_data */, value); }
}