using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgTEPhysicsPropImpl : NetMessage<CMsgTEPhysicsProp>, CMsgTEPhysicsProp
{
    public CMsgTEPhysicsPropImpl(nint handle, bool isManuallyAllocated) : base(handle, isManuallyAllocated)
    {
    }

    public Vector Origin
    { get => Accessor.GetVector(1 /* origin */); set => Accessor.SetVector(1 /* origin */, value); }
    public Vector Velocity
    { get => Accessor.GetVector(2 /* velocity */); set => Accessor.SetVector(2 /* velocity */, value); }
    public QAngle Angles
    { get => Accessor.GetQAngle(3 /* angles */); set => Accessor.SetQAngle(3 /* angles */, value); }
    public uint Skin
    { get => Accessor.GetUInt32(4 /* skin */); set => Accessor.SetUInt32(4 /* skin */, value); }
    public uint Flags
    { get => Accessor.GetUInt32(5 /* flags */); set => Accessor.SetUInt32(5 /* flags */, value); }
    public uint Effects
    { get => Accessor.GetUInt32(6 /* effects */); set => Accessor.SetUInt32(6 /* effects */, value); }
    public uint Color
    { get => Accessor.GetUInt32(7 /* color */); set => Accessor.SetUInt32(7 /* color */, value); }
    public ulong Modelindex
    { get => Accessor.GetUInt64(8 /* modelindex */); set => Accessor.SetUInt64(8 /* modelindex */, value); }
    public uint UnusedBreakmodelsnottomake
    { get => Accessor.GetUInt32(9 /* unused_breakmodelsnottomake */); set => Accessor.SetUInt32(9 /* unused_breakmodelsnottomake */, value); }
    public float Scale
    { get => Accessor.GetFloat(10 /* scale */); set => Accessor.SetFloat(10 /* scale */, value); }
    public Vector Dmgpos
    { get => Accessor.GetVector(11 /* dmgpos */); set => Accessor.SetVector(11 /* dmgpos */, value); }
    public Vector Dmgdir
    { get => Accessor.GetVector(12 /* dmgdir */); set => Accessor.SetVector(12 /* dmgdir */, value); }
    public int Dmgtype
    { get => Accessor.GetInt32(13 /* dmgtype */); set => Accessor.SetInt32(13 /* dmgtype */, value); }
}