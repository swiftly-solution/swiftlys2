using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CUserMessage_NotifyResponseFoundImpl : NetMessage<CUserMessage_NotifyResponseFound>, CUserMessage_NotifyResponseFound
{
    public CUserMessage_NotifyResponseFoundImpl(nint handle, bool isManuallyAllocated) : base(handle, isManuallyAllocated)
    {
    }

    public int EntIndex
    { get => Accessor.GetInt32(1 /* ent_index */); set => Accessor.SetInt32(1 /* ent_index */, value); }
    public string RuleName
    { get => Accessor.GetString(2 /* rule_name */); set => Accessor.SetString(2 /* rule_name */, value); }
    public string ResponseValue
    { get => Accessor.GetString(3 /* response_value */); set => Accessor.SetString(3 /* response_value */, value); }
    public string ResponseConcept
    { get => Accessor.GetString(4 /* response_concept */); set => Accessor.SetString(4 /* response_concept */, value); }
    private IProtobufRepeatedFieldSubMessageType<CUserMessage_NotifyResponseFound_Criteria>? _Criteria;
    public IProtobufRepeatedFieldSubMessageType<CUserMessage_NotifyResponseFound_Criteria> Criteria
    { get => _Criteria ??= new ProtobufRepeatedFieldSubMessageType<CUserMessage_NotifyResponseFound_Criteria>(Accessor, 5 /* criteria */); }
    private IProtobufRepeatedFieldValueType<uint>? _IntCriteriaNames;
    public IProtobufRepeatedFieldValueType<uint> IntCriteriaNames
    { get => _IntCriteriaNames ??= new ProtobufRepeatedFieldValueType<uint>(Accessor, 6 /* int_criteria_names */); }
    private IProtobufRepeatedFieldValueType<int>? _IntCriteriaValues;
    public IProtobufRepeatedFieldValueType<int> IntCriteriaValues
    { get => _IntCriteriaValues ??= new ProtobufRepeatedFieldValueType<int>(Accessor, 7 /* int_criteria_values */); }
    private IProtobufRepeatedFieldValueType<uint>? _FloatCriteriaNames;
    public IProtobufRepeatedFieldValueType<uint> FloatCriteriaNames
    { get => _FloatCriteriaNames ??= new ProtobufRepeatedFieldValueType<uint>(Accessor, 8 /* float_criteria_names */); }
    private IProtobufRepeatedFieldValueType<float>? _FloatCriteriaValues;
    public IProtobufRepeatedFieldValueType<float> FloatCriteriaValues
    { get => _FloatCriteriaValues ??= new ProtobufRepeatedFieldValueType<float>(Accessor, 9 /* float_criteria_values */); }
    private IProtobufRepeatedFieldValueType<uint>? _SymbolCriteriaNames;
    public IProtobufRepeatedFieldValueType<uint> SymbolCriteriaNames
    { get => _SymbolCriteriaNames ??= new ProtobufRepeatedFieldValueType<uint>(Accessor, 10 /* symbol_criteria_names */); }
    private IProtobufRepeatedFieldValueType<uint>? _SymbolCriteriaValues;
    public IProtobufRepeatedFieldValueType<uint> SymbolCriteriaValues
    { get => _SymbolCriteriaValues ??= new ProtobufRepeatedFieldValueType<uint>(Accessor, 11 /* symbol_criteria_values */); }
    public int SpeakResult
    { get => Accessor.GetInt32(12 /* speak_result */); set => Accessor.SetInt32(12 /* speak_result */, value); }
}