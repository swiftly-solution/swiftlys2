using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CDemoFileInfoImpl : TypedProtobuf<CDemoFileInfo>, CDemoFileInfo
{
    public CDemoFileInfoImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public float PlaybackTime
    { get => Accessor.GetFloat(1 /* playback_time */); set => Accessor.SetFloat(1 /* playback_time */, value); }
    public int PlaybackTicks
    { get => Accessor.GetInt32(2 /* playback_ticks */); set => Accessor.SetInt32(2 /* playback_ticks */, value); }
    public int PlaybackFrames
    { get => Accessor.GetInt32(3 /* playback_frames */); set => Accessor.SetInt32(3 /* playback_frames */, value); }
    private CGameInfoImpl? _GameInfo;
    public CGameInfo GameInfo
    { get { var instance = _GameInfo ??= new CGameInfoImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 4 /* game_info */)); return instance; } }
}