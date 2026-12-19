using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CCSUsrMsg_XRankUpdImpl : NetMessage<CCSUsrMsg_XRankUpd>, CCSUsrMsg_XRankUpd
{
    public CCSUsrMsg_XRankUpdImpl(nint handle, bool isManuallyAllocated) : base(handle, isManuallyAllocated)
    {
    }

    public int ModeIdx
    { get => Accessor.GetInt32(1 /* mode_idx */); set => Accessor.SetInt32(1 /* mode_idx */, value); }
    public int Controller
    { get => Accessor.GetInt32(2 /* controller */); set => Accessor.SetInt32(2 /* controller */, value); }
    public int Ranking
    { get => Accessor.GetInt32(3 /* ranking */); set => Accessor.SetInt32(3 /* ranking */, value); }
}