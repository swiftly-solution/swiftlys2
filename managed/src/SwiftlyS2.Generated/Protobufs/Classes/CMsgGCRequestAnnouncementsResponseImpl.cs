using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgGCRequestAnnouncementsResponseImpl : TypedProtobuf<CMsgGCRequestAnnouncementsResponse>, CMsgGCRequestAnnouncementsResponse
{
    public CMsgGCRequestAnnouncementsResponseImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public string AnnouncementTitle
    { get => Accessor.GetString(1 /* announcement_title */); set => Accessor.SetString(1 /* announcement_title */, value); }
    public string Announcement
    { get => Accessor.GetString(2 /* announcement */); set => Accessor.SetString(2 /* announcement */, value); }
    public string NextmatchTitle
    { get => Accessor.GetString(3 /* nextmatch_title */); set => Accessor.SetString(3 /* nextmatch_title */, value); }
    public string Nextmatch
    { get => Accessor.GetString(4 /* nextmatch */); set => Accessor.SetString(4 /* nextmatch */, value); }
}