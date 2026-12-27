using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CCSUsrMsg_SurvivalStatsImpl : NetMessage<CCSUsrMsg_SurvivalStats>, CCSUsrMsg_SurvivalStats
{
    public CCSUsrMsg_SurvivalStatsImpl(nint handle, bool isManuallyAllocated) : base(handle, isManuallyAllocated)
    {
    }

    public ulong Xuid
    { get => Accessor.GetUInt64(1 /* xuid */); set => Accessor.SetUInt64(1 /* xuid */, value); }
    public IProtobufRepeatedFieldSubMessageType<CCSUsrMsg_SurvivalStats_Fact> Facts
    { get => new ProtobufRepeatedFieldSubMessageType<CCSUsrMsg_SurvivalStats_Fact>(Accessor, 2 /* facts */); }
    public IProtobufRepeatedFieldSubMessageType<CCSUsrMsg_SurvivalStats_Placement> Users
    { get => new ProtobufRepeatedFieldSubMessageType<CCSUsrMsg_SurvivalStats_Placement>(Accessor, 3 /* users */); }
    public IProtobufRepeatedFieldSubMessageType<CCSUsrMsg_SurvivalStats_Damage> Damages
    { get => new ProtobufRepeatedFieldSubMessageType<CCSUsrMsg_SurvivalStats_Damage>(Accessor, 5 /* damages */); }
    public int Ticknumber
    { get => Accessor.GetInt32(4 /* ticknumber */); set => Accessor.SetInt32(4 /* ticknumber */, value); }
}