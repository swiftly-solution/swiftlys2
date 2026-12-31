using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgGCCStrike15_v2_Party_SearchImpl : TypedProtobuf<CMsgGCCStrike15_v2_Party_Search>, CMsgGCCStrike15_v2_Party_Search
{
    public CMsgGCCStrike15_v2_Party_SearchImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public uint Ver
    { get => Accessor.GetUInt32(1 /* ver */); set => Accessor.SetUInt32(1 /* ver */, value); }
    public uint Apr
    { get => Accessor.GetUInt32(2 /* apr */); set => Accessor.SetUInt32(2 /* apr */, value); }
    public uint Ark
    { get => Accessor.GetUInt32(3 /* ark */); set => Accessor.SetUInt32(3 /* ark */, value); }
    private IProtobufRepeatedFieldValueType<uint>? _Grps;
    public IProtobufRepeatedFieldValueType<uint> Grps
    { get => _Grps ??= new ProtobufRepeatedFieldValueType<uint>(Accessor, 4 /* grps */); }
    public uint Launcher
    { get => Accessor.GetUInt32(5 /* launcher */); set => Accessor.SetUInt32(5 /* launcher */, value); }
    public uint GameType
    { get => Accessor.GetUInt32(6 /* game_type */); set => Accessor.SetUInt32(6 /* game_type */, value); }
}