using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CCSUsrMsg_CloseCaptionDirectImpl : NetMessage<CCSUsrMsg_CloseCaptionDirect>, CCSUsrMsg_CloseCaptionDirect
{
    public CCSUsrMsg_CloseCaptionDirectImpl(nint handle, bool isManuallyAllocated) : base(handle, isManuallyAllocated)
    {
    }

    public uint Hash
    { get => Accessor.GetUInt32(1 /* hash */); set => Accessor.SetUInt32(1 /* hash */, value); }
    public int Duration
    { get => Accessor.GetInt32(2 /* duration */); set => Accessor.SetInt32(2 /* duration */, value); }
    public bool FromPlayer
    { get => Accessor.GetBool(3 /* from_player */); set => Accessor.SetBool(3 /* from_player */, value); }
}