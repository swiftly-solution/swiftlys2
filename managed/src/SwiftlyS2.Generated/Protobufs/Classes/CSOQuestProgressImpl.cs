using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CSOQuestProgressImpl : TypedProtobuf<CSOQuestProgress>, CSOQuestProgress
{
    public CSOQuestProgressImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public uint Questid
    { get => Accessor.GetUInt32(1 /* questid */); set => Accessor.SetUInt32(1 /* questid */, value); }
    public uint PointsRemaining
    { get => Accessor.GetUInt32(2 /* points_remaining */); set => Accessor.SetUInt32(2 /* points_remaining */, value); }
    public uint BonusPoints
    { get => Accessor.GetUInt32(3 /* bonus_points */); set => Accessor.SetUInt32(3 /* bonus_points */, value); }
}