using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgGCCStrike15_v2_ServerVarValueNotificationInfoImpl : TypedProtobuf<CMsgGCCStrike15_v2_ServerVarValueNotificationInfo>, CMsgGCCStrike15_v2_ServerVarValueNotificationInfo
{
    public CMsgGCCStrike15_v2_ServerVarValueNotificationInfoImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public uint Accountid
    { get => Accessor.GetUInt32(1 /* accountid */); set => Accessor.SetUInt32(1 /* accountid */, value); }
    private IProtobufRepeatedFieldValueType<uint>? _Viewangles;
    public IProtobufRepeatedFieldValueType<uint> Viewangles
    { get => _Viewangles ??= new ProtobufRepeatedFieldValueType<uint>(Accessor, 2 /* viewangles */); }
    public uint Type
    { get => Accessor.GetUInt32(3 /* type */); set => Accessor.SetUInt32(3 /* type */, value); }
    private IProtobufRepeatedFieldValueType<uint>? _Userdata;
    public IProtobufRepeatedFieldValueType<uint> Userdata
    { get => _Userdata ??= new ProtobufRepeatedFieldValueType<uint>(Accessor, 4 /* userdata */); }
}