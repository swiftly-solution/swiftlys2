using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CWorkshop_SetItemPaymentRules_RequestImpl : TypedProtobuf<CWorkshop_SetItemPaymentRules_Request>, CWorkshop_SetItemPaymentRules_Request
{
    public CWorkshop_SetItemPaymentRules_RequestImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public uint Appid
    { get => Accessor.GetUInt32(1 /* appid */); set => Accessor.SetUInt32(1 /* appid */, value); }
    public uint Gameitemid
    { get => Accessor.GetUInt32(2 /* gameitemid */); set => Accessor.SetUInt32(2 /* gameitemid */, value); }
    private IProtobufRepeatedFieldSubMessageType<CWorkshop_SetItemPaymentRules_Request_WorkshopItemPaymentRule>? _AssociatedWorkshopFiles;
    public IProtobufRepeatedFieldSubMessageType<CWorkshop_SetItemPaymentRules_Request_WorkshopItemPaymentRule> AssociatedWorkshopFiles
    { get => _AssociatedWorkshopFiles ??= new ProtobufRepeatedFieldSubMessageType<CWorkshop_SetItemPaymentRules_Request_WorkshopItemPaymentRule>(Accessor, 3 /* associated_workshop_files */); }
    private IProtobufRepeatedFieldSubMessageType<CWorkshop_SetItemPaymentRules_Request_PartnerItemPaymentRule>? _PartnerAccounts;
    public IProtobufRepeatedFieldSubMessageType<CWorkshop_SetItemPaymentRules_Request_PartnerItemPaymentRule> PartnerAccounts
    { get => _PartnerAccounts ??= new ProtobufRepeatedFieldSubMessageType<CWorkshop_SetItemPaymentRules_Request_PartnerItemPaymentRule>(Accessor, 4 /* partner_accounts */); }
    public bool ValidateOnly
    { get => Accessor.GetBool(5 /* validate_only */); set => Accessor.SetBool(5 /* validate_only */, value); }
    public bool MakeWorkshopFilesSubscribable
    { get => Accessor.GetBool(6 /* make_workshop_files_subscribable */); set => Accessor.SetBool(6 /* make_workshop_files_subscribable */, value); }
    private CWorkshop_SetItemPaymentRules_Request_WorkshopDirectPaymentRuleImpl? _AssociatedWorkshopFileForDirectPayments;
    public CWorkshop_SetItemPaymentRules_Request_WorkshopDirectPaymentRule AssociatedWorkshopFileForDirectPayments
    { get { var instance = _AssociatedWorkshopFileForDirectPayments ??= new CWorkshop_SetItemPaymentRules_Request_WorkshopDirectPaymentRuleImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 7 /* associated_workshop_file_for_direct_payments */)); return instance; } }
}