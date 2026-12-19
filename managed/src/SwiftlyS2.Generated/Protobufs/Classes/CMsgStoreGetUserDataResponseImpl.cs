using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgStoreGetUserDataResponseImpl : TypedProtobuf<CMsgStoreGetUserDataResponse>, CMsgStoreGetUserDataResponse
{
    public CMsgStoreGetUserDataResponseImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public int Result
    { get => Accessor.GetInt32(1 /* result */); set => Accessor.SetInt32(1 /* result */, value); }
    public int CurrencyDeprecated
    { get => Accessor.GetInt32(2 /* currency_deprecated */); set => Accessor.SetInt32(2 /* currency_deprecated */, value); }
    public string CountryDeprecated
    { get => Accessor.GetString(3 /* country_deprecated */); set => Accessor.SetString(3 /* country_deprecated */, value); }
    public uint PriceSheetVersion
    { get => Accessor.GetUInt32(4 /* price_sheet_version */); set => Accessor.SetUInt32(4 /* price_sheet_version */, value); }
    public byte[] PriceSheet
    { get => Accessor.GetBytes(8 /* price_sheet */); set => Accessor.SetBytes(8 /* price_sheet */, value); }
}