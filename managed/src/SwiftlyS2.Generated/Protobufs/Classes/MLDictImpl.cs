using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class MLDictImpl : TypedProtobuf<MLDict>, MLDict
{
    public MLDictImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public string Key
    { get => Accessor.GetString(1 /* key */); set => Accessor.SetString(1 /* key */, value); }
    public string ValString
    { get => Accessor.GetString(2 /* val_string */); set => Accessor.SetString(2 /* val_string */, value); }
    public int ValInt
    { get => Accessor.GetInt32(3 /* val_int */); set => Accessor.SetInt32(3 /* val_int */, value); }
    public float ValFloat
    { get => Accessor.GetFloat(4 /* val_float */); set => Accessor.SetFloat(4 /* val_float */, value); }
}