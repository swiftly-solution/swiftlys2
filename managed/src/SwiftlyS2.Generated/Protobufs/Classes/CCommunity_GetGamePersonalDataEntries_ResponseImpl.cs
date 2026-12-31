using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CCommunity_GetGamePersonalDataEntries_ResponseImpl : TypedProtobuf<CCommunity_GetGamePersonalDataEntries_Response>, CCommunity_GetGamePersonalDataEntries_Response
{
    public CCommunity_GetGamePersonalDataEntries_ResponseImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public uint Gceresult
    { get => Accessor.GetUInt32(1 /* gceresult */); set => Accessor.SetUInt32(1 /* gceresult */, value); }
    private IProtobufRepeatedFieldValueType<string>? _Entries;
    public IProtobufRepeatedFieldValueType<string> Entries
    { get => _Entries ??= new ProtobufRepeatedFieldValueType<string>(Accessor, 2 /* entries */); }
    public string ContinueToken
    { get => Accessor.GetString(3 /* continue_token */); set => Accessor.SetString(3 /* continue_token */, value); }
    public string ContinueText
    { get => Accessor.GetString(4 /* continue_text */); set => Accessor.SetString(4 /* continue_text */, value); }
}