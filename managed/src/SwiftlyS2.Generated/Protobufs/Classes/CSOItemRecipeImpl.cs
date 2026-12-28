using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CSOItemRecipeImpl : TypedProtobuf<CSOItemRecipe>, CSOItemRecipe
{
    public CSOItemRecipeImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public uint DefIndex
    { get => Accessor.GetUInt32(1 /* def_index */); set => Accessor.SetUInt32(1 /* def_index */, value); }
    public string Name
    { get => Accessor.GetString(2 /* name */); set => Accessor.SetString(2 /* name */, value); }
    public string NA
    { get => Accessor.GetString(3 /* n_a */); set => Accessor.SetString(3 /* n_a */, value); }
    public string DescInputs
    { get => Accessor.GetString(4 /* desc_inputs */); set => Accessor.SetString(4 /* desc_inputs */, value); }
    public string DescOutputs
    { get => Accessor.GetString(5 /* desc_outputs */); set => Accessor.SetString(5 /* desc_outputs */, value); }
    public string DiA
    { get => Accessor.GetString(6 /* di_a */); set => Accessor.SetString(6 /* di_a */, value); }
    public string DiB
    { get => Accessor.GetString(7 /* di_b */); set => Accessor.SetString(7 /* di_b */, value); }
    public string DiC
    { get => Accessor.GetString(8 /* di_c */); set => Accessor.SetString(8 /* di_c */, value); }
    public string DoA
    { get => Accessor.GetString(9 /* do_a */); set => Accessor.SetString(9 /* do_a */, value); }
    public string DoB
    { get => Accessor.GetString(10 /* do_b */); set => Accessor.SetString(10 /* do_b */, value); }
    public string DoC
    { get => Accessor.GetString(11 /* do_c */); set => Accessor.SetString(11 /* do_c */, value); }
    public bool RequiresAllSameClass
    { get => Accessor.GetBool(12 /* requires_all_same_class */); set => Accessor.SetBool(12 /* requires_all_same_class */, value); }
    public bool RequiresAllSameSlot
    { get => Accessor.GetBool(13 /* requires_all_same_slot */); set => Accessor.SetBool(13 /* requires_all_same_slot */, value); }
    public int ClassUsageForOutput
    { get => Accessor.GetInt32(14 /* class_usage_for_output */); set => Accessor.SetInt32(14 /* class_usage_for_output */, value); }
    public int SlotUsageForOutput
    { get => Accessor.GetInt32(15 /* slot_usage_for_output */); set => Accessor.SetInt32(15 /* slot_usage_for_output */, value); }
    public int SetForOutput
    { get => Accessor.GetInt32(16 /* set_for_output */); set => Accessor.SetInt32(16 /* set_for_output */, value); }
    private IProtobufRepeatedFieldSubMessageType<CSOItemCriteria>? _InputItemsCriteria;
    public IProtobufRepeatedFieldSubMessageType<CSOItemCriteria> InputItemsCriteria
    { get => _InputItemsCriteria ??= new ProtobufRepeatedFieldSubMessageType<CSOItemCriteria>(Accessor, 20 /* input_items_criteria */); }
    private IProtobufRepeatedFieldSubMessageType<CSOItemCriteria>? _OutputItemsCriteria;
    public IProtobufRepeatedFieldSubMessageType<CSOItemCriteria> OutputItemsCriteria
    { get => _OutputItemsCriteria ??= new ProtobufRepeatedFieldSubMessageType<CSOItemCriteria>(Accessor, 21 /* output_items_criteria */); }
    private IProtobufRepeatedFieldValueType<uint>? _InputItemDupeCounts;
    public IProtobufRepeatedFieldValueType<uint> InputItemDupeCounts
    { get => _InputItemDupeCounts ??= new ProtobufRepeatedFieldValueType<uint>(Accessor, 22 /* input_item_dupe_counts */); }
}