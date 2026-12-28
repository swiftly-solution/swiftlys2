using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CCSUsrMsg_RoundEndReportDataImpl : NetMessage<CCSUsrMsg_RoundEndReportData>, CCSUsrMsg_RoundEndReportData
{
    public CCSUsrMsg_RoundEndReportDataImpl(nint handle, bool isManuallyAllocated) : base(handle, isManuallyAllocated)
    {
    }

    private CCSUsrMsg_RoundEndReportData_InitialConditionsImpl? _InitConditions;
    public CCSUsrMsg_RoundEndReportData_InitialConditions InitConditions
    { get { var instance = _InitConditions ??= new CCSUsrMsg_RoundEndReportData_InitialConditionsImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 1 /* init_conditions */)); return instance; } }
    private IProtobufRepeatedFieldSubMessageType<CCSUsrMsg_RoundEndReportData_RerEvent>? _AllRerEventData;
    public IProtobufRepeatedFieldSubMessageType<CCSUsrMsg_RoundEndReportData_RerEvent> AllRerEventData
    { get => _AllRerEventData ??= new ProtobufRepeatedFieldSubMessageType<CCSUsrMsg_RoundEndReportData_RerEvent>(Accessor, 2 /* all_rer_event_data */); }
}