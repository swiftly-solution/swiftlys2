using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class OperationalVarValueImpl : TypedProtobuf<OperationalVarValue>, OperationalVarValue
{
    public OperationalVarValueImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public string Name
    { get => Accessor.GetString(1 /* name */); set => Accessor.SetString(1 /* name */, value); }
    public int Ivalue
    { get => Accessor.GetInt32(2 /* ivalue */); set => Accessor.SetInt32(2 /* ivalue */, value); }
    public float Fvalue
    { get => Accessor.GetFloat(3 /* fvalue */); set => Accessor.SetFloat(3 /* fvalue */, value); }
    public byte[] Svalue
    { get => Accessor.GetBytes(4 /* svalue */); set => Accessor.SetBytes(4 /* svalue */, value); }
}