using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CUIFontFilePackagePBImpl : TypedProtobuf<CUIFontFilePackagePB>, CUIFontFilePackagePB
{
    public CUIFontFilePackagePBImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public uint PackageVersion
    { get => Accessor.GetUInt32(1 /* package_version */); set => Accessor.SetUInt32(1 /* package_version */, value); }
    private IProtobufRepeatedFieldSubMessageType<CUIFontFilePackagePB_CUIEncryptedFontFilePB>? _EncryptedFontFiles;
    public IProtobufRepeatedFieldSubMessageType<CUIFontFilePackagePB_CUIEncryptedFontFilePB> EncryptedFontFiles
    { get => _EncryptedFontFiles ??= new ProtobufRepeatedFieldSubMessageType<CUIFontFilePackagePB_CUIEncryptedFontFilePB>(Accessor, 2 /* encrypted_font_files */); }
}