using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CUserMessageSayText2Impl : NetMessage<CUserMessageSayText2>, CUserMessageSayText2
{
    public CUserMessageSayText2Impl(nint handle, bool isManuallyAllocated) : base(handle, isManuallyAllocated)
    {
    }

    public int Entityindex
    { get => Accessor.GetInt32(1 /* entityindex */); set => Accessor.SetInt32(1 /* entityindex */, value); }
    public bool Chat
    { get => Accessor.GetBool(2 /* chat */); set => Accessor.SetBool(2 /* chat */, value); }
    public string Messagename
    { get => Accessor.GetString(3 /* messagename */); set => Accessor.SetString(3 /* messagename */, value); }
    public string Param1
    { get => Accessor.GetString(4 /* param1 */); set => Accessor.SetString(4 /* param1 */, value); }
    public string Param2
    { get => Accessor.GetString(5 /* param2 */); set => Accessor.SetString(5 /* param2 */, value); }
    public string Param3
    { get => Accessor.GetString(6 /* param3 */); set => Accessor.SetString(6 /* param3 */, value); }
    public string Param4
    { get => Accessor.GetString(7 /* param4 */); set => Accessor.SetString(7 /* param4 */, value); }
    public bool Textallchat
    { get => Accessor.GetBool(8 /* textallchat */); set => Accessor.SetBool(8 /* textallchat */, value); }
}