using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CPreMatchInfoDataImpl : TypedProtobuf<CPreMatchInfoData>, CPreMatchInfoData
{
    public CPreMatchInfoDataImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public int PredictionsPct
    { get => Accessor.GetInt32(1 /* predictions_pct */); set => Accessor.SetInt32(1 /* predictions_pct */, value); }
    private CDataGCCStrike15_v2_TournamentMatchDraftImpl? _Draft;
    public CDataGCCStrike15_v2_TournamentMatchDraft Draft
    { get { var instance = _Draft ??= new CDataGCCStrike15_v2_TournamentMatchDraftImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 4 /* draft */)); return instance; } }
    private IProtobufRepeatedFieldSubMessageType<CPreMatchInfoData_TeamStats>? _Stats;
    public IProtobufRepeatedFieldSubMessageType<CPreMatchInfoData_TeamStats> Stats
    { get => _Stats ??= new ProtobufRepeatedFieldSubMessageType<CPreMatchInfoData_TeamStats>(Accessor, 5 /* stats */); }
    private IProtobufRepeatedFieldValueType<int>? _Wins;
    public IProtobufRepeatedFieldValueType<int> Wins
    { get => _Wins ??= new ProtobufRepeatedFieldValueType<int>(Accessor, 6 /* wins */); }
}