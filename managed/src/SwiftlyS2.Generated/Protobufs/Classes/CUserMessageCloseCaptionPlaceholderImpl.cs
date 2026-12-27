using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CUserMessageCloseCaptionPlaceholderImpl : NetMessage<CUserMessageCloseCaptionPlaceholder>, CUserMessageCloseCaptionPlaceholder
{
    public CUserMessageCloseCaptionPlaceholderImpl(nint handle, bool isManuallyAllocated) : base(handle, isManuallyAllocated)
    {
    }

    public string String
    { get => Accessor.GetString(1 /* string */); set => Accessor.SetString(1 /* string */, value); }
    public float Duration
    { get => Accessor.GetFloat(2 /* duration */); set => Accessor.SetFloat(2 /* duration */, value); }
    public bool FromPlayer
    { get => Accessor.GetBool(3 /* from_player */); set => Accessor.SetBool(3 /* from_player */, value); }
    public int EntIndex
    { get => Accessor.GetInt32(4 /* ent_index */); set => Accessor.SetInt32(4 /* ent_index */, value); }
}