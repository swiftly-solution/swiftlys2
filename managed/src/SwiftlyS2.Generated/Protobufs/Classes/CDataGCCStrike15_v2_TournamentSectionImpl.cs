using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CDataGCCStrike15_v2_TournamentSectionImpl : TypedProtobuf<CDataGCCStrike15_v2_TournamentSection>, CDataGCCStrike15_v2_TournamentSection
{
    public CDataGCCStrike15_v2_TournamentSectionImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public uint Sectionid
    { get => Accessor.GetUInt32(1 /* sectionid */); set => Accessor.SetUInt32(1 /* sectionid */, value); }
    public string Name
    { get => Accessor.GetString(2 /* name */); set => Accessor.SetString(2 /* name */, value); }
    public string Desc
    { get => Accessor.GetString(3 /* desc */); set => Accessor.SetString(3 /* desc */, value); }
    private IProtobufRepeatedFieldSubMessageType<CDataGCCStrike15_v2_TournamentGroup>? _Groups;
    public IProtobufRepeatedFieldSubMessageType<CDataGCCStrike15_v2_TournamentGroup> Groups
    { get => _Groups ??= new ProtobufRepeatedFieldSubMessageType<CDataGCCStrike15_v2_TournamentGroup>(Accessor, 4 /* groups */); }
}