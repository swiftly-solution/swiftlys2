using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgSource1LegacyGameEvent_key_tImpl : TypedProtobuf<CMsgSource1LegacyGameEvent_key_t>, CMsgSource1LegacyGameEvent_key_t
{
    public CMsgSource1LegacyGameEvent_key_tImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public int Type
    { get => Accessor.GetInt32(1 /* type */); set => Accessor.SetInt32(1 /* type */, value); }
    public string ValString
    { get => Accessor.GetString(2 /* val_string */); set => Accessor.SetString(2 /* val_string */, value); }
    public float ValFloat
    { get => Accessor.GetFloat(3 /* val_float */); set => Accessor.SetFloat(3 /* val_float */, value); }
    public int ValLong
    { get => Accessor.GetInt32(4 /* val_long */); set => Accessor.SetInt32(4 /* val_long */, value); }
    public int ValShort
    { get => Accessor.GetInt32(5 /* val_short */); set => Accessor.SetInt32(5 /* val_short */, value); }
    public int ValByte
    { get => Accessor.GetInt32(6 /* val_byte */); set => Accessor.SetInt32(6 /* val_byte */, value); }
    public bool ValBool
    { get => Accessor.GetBool(7 /* val_bool */); set => Accessor.SetBool(7 /* val_bool */, value); }
    public ulong ValUint64
    { get => Accessor.GetUInt64(8 /* val_uint64 */); set => Accessor.SetUInt64(8 /* val_uint64 */, value); }
}