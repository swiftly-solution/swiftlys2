using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CSVCMsg_TempEntitiesImpl : TypedProtobuf<CSVCMsg_TempEntities>, CSVCMsg_TempEntities
{
    public CSVCMsg_TempEntitiesImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public bool Reliable
    { get => Accessor.GetBool(1 /* reliable */); set => Accessor.SetBool(1 /* reliable */, value); }
    public int NumEntries
    { get => Accessor.GetInt32(2 /* num_entries */); set => Accessor.SetInt32(2 /* num_entries */, value); }
    public byte[] EntityData
    { get => Accessor.GetBytes(3 /* entity_data */); set => Accessor.SetBytes(3 /* entity_data */, value); }
}