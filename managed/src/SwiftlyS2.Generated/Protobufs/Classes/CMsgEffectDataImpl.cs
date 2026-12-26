using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgEffectDataImpl : TypedProtobuf<CMsgEffectData>, CMsgEffectData
{
    public CMsgEffectDataImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public Vector Origin
    { get => Accessor.GetVector(1 /* origin */); set => Accessor.SetVector(1 /* origin */, value); }
    public Vector Start
    { get => Accessor.GetVector(2 /* start */); set => Accessor.SetVector(2 /* start */, value); }
    public Vector Normal
    { get => Accessor.GetVector(3 /* normal */); set => Accessor.SetVector(3 /* normal */, value); }
    public QAngle Angles
    { get => Accessor.GetQAngle(4 /* angles */); set => Accessor.SetQAngle(4 /* angles */, value); }
    public uint Entity
    { get => Accessor.GetUInt32(5 /* entity */); set => Accessor.SetUInt32(5 /* entity */, value); }
    public uint Otherentity
    { get => Accessor.GetUInt32(6 /* otherentity */); set => Accessor.SetUInt32(6 /* otherentity */, value); }
    public float Scale
    { get => Accessor.GetFloat(7 /* scale */); set => Accessor.SetFloat(7 /* scale */, value); }
    public float Magnitude
    { get => Accessor.GetFloat(8 /* magnitude */); set => Accessor.SetFloat(8 /* magnitude */, value); }
    public float Radius
    { get => Accessor.GetFloat(9 /* radius */); set => Accessor.SetFloat(9 /* radius */, value); }
    public uint Surfaceprop
    { get => Accessor.GetUInt32(10 /* surfaceprop */); set => Accessor.SetUInt32(10 /* surfaceprop */, value); }
    public ulong Effectindex
    { get => Accessor.GetUInt64(11 /* effectindex */); set => Accessor.SetUInt64(11 /* effectindex */, value); }
    public uint Damagetype
    { get => Accessor.GetUInt32(12 /* damagetype */); set => Accessor.SetUInt32(12 /* damagetype */, value); }
    public uint Material
    { get => Accessor.GetUInt32(13 /* material */); set => Accessor.SetUInt32(13 /* material */, value); }
    public uint Hitbox
    { get => Accessor.GetUInt32(14 /* hitbox */); set => Accessor.SetUInt32(14 /* hitbox */, value); }
    public uint Color
    { get => Accessor.GetUInt32(15 /* color */); set => Accessor.SetUInt32(15 /* color */, value); }
    public uint Flags
    { get => Accessor.GetUInt32(16 /* flags */); set => Accessor.SetUInt32(16 /* flags */, value); }
    public int Attachmentindex
    { get => Accessor.GetInt32(17 /* attachmentindex */); set => Accessor.SetInt32(17 /* attachmentindex */, value); }
    public uint Effectname
    { get => Accessor.GetUInt32(18 /* effectname */); set => Accessor.SetUInt32(18 /* effectname */, value); }
    public uint Attachmentname
    { get => Accessor.GetUInt32(19 /* attachmentname */); set => Accessor.SetUInt32(19 /* attachmentname */, value); }
}