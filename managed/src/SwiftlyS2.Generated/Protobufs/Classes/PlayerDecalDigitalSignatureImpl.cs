using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class PlayerDecalDigitalSignatureImpl : TypedProtobuf<PlayerDecalDigitalSignature>, PlayerDecalDigitalSignature
{
    public PlayerDecalDigitalSignatureImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public byte[] Signature
    { get => Accessor.GetBytes(1 /* signature */); set => Accessor.SetBytes(1 /* signature */, value); }
    public uint Accountid
    { get => Accessor.GetUInt32(2 /* accountid */); set => Accessor.SetUInt32(2 /* accountid */, value); }
    public uint Rtime
    { get => Accessor.GetUInt32(3 /* rtime */); set => Accessor.SetUInt32(3 /* rtime */, value); }
    public IProtobufRepeatedFieldValueType<float> Endpos
    { get => new ProtobufRepeatedFieldValueType<float>(Accessor, 4 /* endpos */); }
    public IProtobufRepeatedFieldValueType<float> Startpos
    { get => new ProtobufRepeatedFieldValueType<float>(Accessor, 5 /* startpos */); }
    public IProtobufRepeatedFieldValueType<float> Left
    { get => new ProtobufRepeatedFieldValueType<float>(Accessor, 6 /* left */); }
    public uint TxDefidx
    { get => Accessor.GetUInt32(7 /* tx_defidx */); set => Accessor.SetUInt32(7 /* tx_defidx */, value); }
    public int Entindex
    { get => Accessor.GetInt32(8 /* entindex */); set => Accessor.SetInt32(8 /* entindex */, value); }
    public uint Hitbox
    { get => Accessor.GetUInt32(9 /* hitbox */); set => Accessor.SetUInt32(9 /* hitbox */, value); }
    public float Creationtime
    { get => Accessor.GetFloat(10 /* creationtime */); set => Accessor.SetFloat(10 /* creationtime */, value); }
    public uint Equipslot
    { get => Accessor.GetUInt32(11 /* equipslot */); set => Accessor.SetUInt32(11 /* equipslot */, value); }
    public uint TraceId
    { get => Accessor.GetUInt32(12 /* trace_id */); set => Accessor.SetUInt32(12 /* trace_id */, value); }
    public IProtobufRepeatedFieldValueType<float> Normal
    { get => new ProtobufRepeatedFieldValueType<float>(Accessor, 13 /* normal */); }
    public uint TintId
    { get => Accessor.GetUInt32(14 /* tint_id */); set => Accessor.SetUInt32(14 /* tint_id */, value); }
}