using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CNETMsg_DebugOverlayImpl : NetMessage<CNETMsg_DebugOverlay>, CNETMsg_DebugOverlay
{
    public CNETMsg_DebugOverlayImpl(nint handle, bool isManuallyAllocated) : base(handle, isManuallyAllocated)
    {
    }

    public int Etype
    { get => Accessor.GetInt32(1 /* etype */); set => Accessor.SetInt32(1 /* etype */, value); }
    public IProtobufRepeatedFieldValueType<Vector> Vectors
    { get => new ProtobufRepeatedFieldValueType<Vector>(Accessor, 2 /* vectors */); }
    public IProtobufRepeatedFieldValueType<Color> Colors
    { get => new ProtobufRepeatedFieldValueType<Color>(Accessor, 3 /* colors */); }
    public IProtobufRepeatedFieldValueType<float> Dimensions
    { get => new ProtobufRepeatedFieldValueType<float>(Accessor, 4 /* dimensions */); }
    public IProtobufRepeatedFieldValueType<float> Times
    { get => new ProtobufRepeatedFieldValueType<float>(Accessor, 5 /* times */); }
    public IProtobufRepeatedFieldValueType<bool> Bools
    { get => new ProtobufRepeatedFieldValueType<bool>(Accessor, 6 /* bools */); }
    public IProtobufRepeatedFieldValueType<ulong> Uint64s
    { get => new ProtobufRepeatedFieldValueType<ulong>(Accessor, 7 /* uint64s */); }
    public IProtobufRepeatedFieldValueType<string> Strings
    { get => new ProtobufRepeatedFieldValueType<string>(Accessor, 8 /* strings */); }
}