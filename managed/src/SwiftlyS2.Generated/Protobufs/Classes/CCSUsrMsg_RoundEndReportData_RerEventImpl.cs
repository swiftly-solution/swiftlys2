using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CCSUsrMsg_RoundEndReportData_RerEventImpl : TypedProtobuf<CCSUsrMsg_RoundEndReportData_RerEvent>, CCSUsrMsg_RoundEndReportData_RerEvent
{
    public CCSUsrMsg_RoundEndReportData_RerEventImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public float Timestamp
    { get => Accessor.GetFloat(1 /* timestamp */); set => Accessor.SetFloat(1 /* timestamp */, value); }
    public int TerroristOdds
    { get => Accessor.GetInt32(2 /* terrorist_odds */); set => Accessor.SetInt32(2 /* terrorist_odds */, value); }
    public int CtAlive
    { get => Accessor.GetInt32(3 /* ct_alive */); set => Accessor.SetInt32(3 /* ct_alive */, value); }
    public int TAlive
    { get => Accessor.GetInt32(4 /* t_alive */); set => Accessor.SetInt32(4 /* t_alive */, value); }
    private CCSUsrMsg_RoundEndReportData_RerEvent_VictimImpl? _VictimData;
    public CCSUsrMsg_RoundEndReportData_RerEvent_Victim VictimData
    { get { var instance = _VictimData ??= new CCSUsrMsg_RoundEndReportData_RerEvent_VictimImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 5 /* victim_data */)); return instance; } }
    private CCSUsrMsg_RoundEndReportData_RerEvent_ObjectiveImpl? _ObjectiveData;
    public CCSUsrMsg_RoundEndReportData_RerEvent_Objective ObjectiveData
    { get { var instance = _ObjectiveData ??= new CCSUsrMsg_RoundEndReportData_RerEvent_ObjectiveImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 6 /* objective_data */)); return instance; } }
    private IProtobufRepeatedFieldSubMessageType<CCSUsrMsg_RoundEndReportData_RerEvent_Damage>? _AllDamageData;
    public IProtobufRepeatedFieldSubMessageType<CCSUsrMsg_RoundEndReportData_RerEvent_Damage> AllDamageData
    { get => _AllDamageData ??= new ProtobufRepeatedFieldSubMessageType<CCSUsrMsg_RoundEndReportData_RerEvent_Damage>(Accessor, 7 /* all_damage_data */); }
}