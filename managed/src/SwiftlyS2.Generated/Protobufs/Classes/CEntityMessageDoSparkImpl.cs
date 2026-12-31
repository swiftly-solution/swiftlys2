using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CEntityMessageDoSparkImpl : TypedProtobuf<CEntityMessageDoSpark>, CEntityMessageDoSpark
{
    public CEntityMessageDoSparkImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public Vector Origin
    { get => Accessor.GetVector(1 /* origin */); set => Accessor.SetVector(1 /* origin */, value); }
    public int Entityindex
    { get => Accessor.GetInt32(2 /* entityindex */); set => Accessor.SetInt32(2 /* entityindex */, value); }
    public float Radius
    { get => Accessor.GetFloat(3 /* radius */); set => Accessor.SetFloat(3 /* radius */, value); }
    public uint Color
    { get => Accessor.GetUInt32(4 /* color */); set => Accessor.SetUInt32(4 /* color */, value); }
    public uint Beams
    { get => Accessor.GetUInt32(5 /* beams */); set => Accessor.SetUInt32(5 /* beams */, value); }
    public float Thick
    { get => Accessor.GetFloat(6 /* thick */); set => Accessor.SetFloat(6 /* thick */, value); }
    public float Duration
    { get => Accessor.GetFloat(7 /* duration */); set => Accessor.SetFloat(7 /* duration */, value); }
    private CEntityMsgImpl? _EntityMsg;
    public CEntityMsg EntityMsg
    { get { var instance = _EntityMsg ??= new CEntityMsgImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 8 /* entity_msg */)); return instance; } }
}