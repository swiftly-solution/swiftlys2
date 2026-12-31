using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CSOItemCriteriaImpl : TypedProtobuf<CSOItemCriteria>, CSOItemCriteria
{
    public CSOItemCriteriaImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public uint ItemLevel
    { get => Accessor.GetUInt32(1 /* item_level */); set => Accessor.SetUInt32(1 /* item_level */, value); }
    public int ItemQuality
    { get => Accessor.GetInt32(2 /* item_quality */); set => Accessor.SetInt32(2 /* item_quality */, value); }
    public bool ItemLevelSet
    { get => Accessor.GetBool(3 /* item_level_set */); set => Accessor.SetBool(3 /* item_level_set */, value); }
    public bool ItemQualitySet
    { get => Accessor.GetBool(4 /* item_quality_set */); set => Accessor.SetBool(4 /* item_quality_set */, value); }
    public uint InitialInventory
    { get => Accessor.GetUInt32(5 /* initial_inventory */); set => Accessor.SetUInt32(5 /* initial_inventory */, value); }
    public uint InitialQuantity
    { get => Accessor.GetUInt32(6 /* initial_quantity */); set => Accessor.SetUInt32(6 /* initial_quantity */, value); }
    public bool IgnoreEnabledFlag
    { get => Accessor.GetBool(8 /* ignore_enabled_flag */); set => Accessor.SetBool(8 /* ignore_enabled_flag */, value); }
    private IProtobufRepeatedFieldSubMessageType<CSOItemCriteriaCondition>? _Conditions;
    public IProtobufRepeatedFieldSubMessageType<CSOItemCriteriaCondition> Conditions
    { get => _Conditions ??= new ProtobufRepeatedFieldSubMessageType<CSOItemCriteriaCondition>(Accessor, 9 /* conditions */); }
    public int ItemRarity
    { get => Accessor.GetInt32(10 /* item_rarity */); set => Accessor.SetInt32(10 /* item_rarity */, value); }
    public bool ItemRaritySet
    { get => Accessor.GetBool(11 /* item_rarity_set */); set => Accessor.SetBool(11 /* item_rarity_set */, value); }
    public bool RecentOnly
    { get => Accessor.GetBool(12 /* recent_only */); set => Accessor.SetBool(12 /* recent_only */, value); }
}