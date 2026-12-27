using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgGCCStrike15_v2_Party_RegisterImpl : TypedProtobuf<CMsgGCCStrike15_v2_Party_Register>, CMsgGCCStrike15_v2_Party_Register
{
    public CMsgGCCStrike15_v2_Party_RegisterImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public uint Id
    { get => Accessor.GetUInt32(1 /* id */); set => Accessor.SetUInt32(1 /* id */, value); }
    public uint Ver
    { get => Accessor.GetUInt32(2 /* ver */); set => Accessor.SetUInt32(2 /* ver */, value); }
    public uint Apr
    { get => Accessor.GetUInt32(3 /* apr */); set => Accessor.SetUInt32(3 /* apr */, value); }
    public uint Ark
    { get => Accessor.GetUInt32(4 /* ark */); set => Accessor.SetUInt32(4 /* ark */, value); }
    public uint Nby
    { get => Accessor.GetUInt32(5 /* nby */); set => Accessor.SetUInt32(5 /* nby */, value); }
    public uint Grp
    { get => Accessor.GetUInt32(6 /* grp */); set => Accessor.SetUInt32(6 /* grp */, value); }
    public uint Slots
    { get => Accessor.GetUInt32(7 /* slots */); set => Accessor.SetUInt32(7 /* slots */, value); }
    public uint Launcher
    { get => Accessor.GetUInt32(8 /* launcher */); set => Accessor.SetUInt32(8 /* launcher */, value); }
    public uint GameType
    { get => Accessor.GetUInt32(9 /* game_type */); set => Accessor.SetUInt32(9 /* game_type */, value); }
}