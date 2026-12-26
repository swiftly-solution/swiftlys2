using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CUserMessageHudMsgImpl : NetMessage<CUserMessageHudMsg>, CUserMessageHudMsg
{
    public CUserMessageHudMsgImpl(nint handle, bool isManuallyAllocated) : base(handle, isManuallyAllocated)
    {
    }

    public uint Channel
    { get => Accessor.GetUInt32(1 /* channel */); set => Accessor.SetUInt32(1 /* channel */, value); }
    public float X
    { get => Accessor.GetFloat(2 /* x */); set => Accessor.SetFloat(2 /* x */, value); }
    public float Y
    { get => Accessor.GetFloat(3 /* y */); set => Accessor.SetFloat(3 /* y */, value); }
    public uint Color1
    { get => Accessor.GetUInt32(4 /* color1 */); set => Accessor.SetUInt32(4 /* color1 */, value); }
    public uint Color2
    { get => Accessor.GetUInt32(5 /* color2 */); set => Accessor.SetUInt32(5 /* color2 */, value); }
    public uint Effect
    { get => Accessor.GetUInt32(6 /* effect */); set => Accessor.SetUInt32(6 /* effect */, value); }
    public string Message
    { get => Accessor.GetString(11 /* message */); set => Accessor.SetString(11 /* message */, value); }
}