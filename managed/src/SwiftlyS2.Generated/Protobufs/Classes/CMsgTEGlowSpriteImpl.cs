using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgTEGlowSpriteImpl : NetMessage<CMsgTEGlowSprite>, CMsgTEGlowSprite
{
    public CMsgTEGlowSpriteImpl(nint handle, bool isManuallyAllocated) : base(handle, isManuallyAllocated)
    {
    }

    public Vector Origin
    { get => Accessor.GetVector(1 /* origin */); set => Accessor.SetVector(1 /* origin */, value); }
    public float Scale
    { get => Accessor.GetFloat(2 /* scale */); set => Accessor.SetFloat(2 /* scale */, value); }
    public float Life
    { get => Accessor.GetFloat(3 /* life */); set => Accessor.SetFloat(3 /* life */, value); }
    public uint Brightness
    { get => Accessor.GetUInt32(4 /* brightness */); set => Accessor.SetUInt32(4 /* brightness */, value); }
}