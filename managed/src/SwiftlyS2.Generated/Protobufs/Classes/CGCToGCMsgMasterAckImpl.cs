using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CGCToGCMsgMasterAckImpl : TypedProtobuf<CGCToGCMsgMasterAck>, CGCToGCMsgMasterAck
{
    public CGCToGCMsgMasterAckImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public uint DirIndex
    { get => Accessor.GetUInt32(1 /* dir_index */); set => Accessor.SetUInt32(1 /* dir_index */, value); }
    public uint GcType
    { get => Accessor.GetUInt32(2 /* gc_type */); set => Accessor.SetUInt32(2 /* gc_type */, value); }
}