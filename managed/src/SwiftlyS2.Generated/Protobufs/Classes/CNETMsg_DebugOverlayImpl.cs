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
    private IProtobufRepeatedFieldValueType<Vector>? _Vectors;
    public IProtobufRepeatedFieldValueType<Vector> Vectors
    { get => _Vectors ??= new ProtobufRepeatedFieldValueType<Vector>(Accessor, 2 /* vectors */); }
    private IProtobufRepeatedFieldValueType<Color>? _Colors;
    public IProtobufRepeatedFieldValueType<Color> Colors
    { get => _Colors ??= new ProtobufRepeatedFieldValueType<Color>(Accessor, 3 /* colors */); }
    private IProtobufRepeatedFieldValueType<float>? _Dimensions;
    public IProtobufRepeatedFieldValueType<float> Dimensions
    { get => _Dimensions ??= new ProtobufRepeatedFieldValueType<float>(Accessor, 4 /* dimensions */); }
    private IProtobufRepeatedFieldValueType<float>? _Times;
    public IProtobufRepeatedFieldValueType<float> Times
    { get => _Times ??= new ProtobufRepeatedFieldValueType<float>(Accessor, 5 /* times */); }
    private IProtobufRepeatedFieldValueType<bool>? _Bools;
    public IProtobufRepeatedFieldValueType<bool> Bools
    { get => _Bools ??= new ProtobufRepeatedFieldValueType<bool>(Accessor, 6 /* bools */); }
    private IProtobufRepeatedFieldValueType<ulong>? _Uint64s;
    public IProtobufRepeatedFieldValueType<ulong> Uint64s
    { get => _Uint64s ??= new ProtobufRepeatedFieldValueType<ulong>(Accessor, 7 /* uint64s */); }
    private IProtobufRepeatedFieldValueType<string>? _Strings;
    public IProtobufRepeatedFieldValueType<string> Strings
    { get => _Strings ??= new ProtobufRepeatedFieldValueType<string>(Accessor, 8 /* strings */); }
}