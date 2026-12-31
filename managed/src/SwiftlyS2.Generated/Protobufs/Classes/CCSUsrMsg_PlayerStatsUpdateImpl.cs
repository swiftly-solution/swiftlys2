using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CCSUsrMsg_PlayerStatsUpdateImpl : NetMessage<CCSUsrMsg_PlayerStatsUpdate>, CCSUsrMsg_PlayerStatsUpdate
{
    public CCSUsrMsg_PlayerStatsUpdateImpl(nint handle, bool isManuallyAllocated) : base(handle, isManuallyAllocated)
    {
    }

    public int Version
    { get => Accessor.GetInt32(1 /* version */); set => Accessor.SetInt32(1 /* version */, value); }
    private IProtobufRepeatedFieldSubMessageType<CCSUsrMsg_PlayerStatsUpdate_Stat>? _Stats;
    public IProtobufRepeatedFieldSubMessageType<CCSUsrMsg_PlayerStatsUpdate_Stat> Stats
    { get => _Stats ??= new ProtobufRepeatedFieldSubMessageType<CCSUsrMsg_PlayerStatsUpdate_Stat>(Accessor, 4 /* stats */); }
    public uint Ehandle
    { get => Accessor.GetUInt32(5 /* ehandle */); set => Accessor.SetUInt32(5 /* ehandle */, value); }
    public int Crc
    { get => Accessor.GetInt32(6 /* crc */); set => Accessor.SetInt32(6 /* crc */, value); }
}