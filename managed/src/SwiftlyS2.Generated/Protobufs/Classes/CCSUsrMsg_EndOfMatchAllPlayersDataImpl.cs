using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CCSUsrMsg_EndOfMatchAllPlayersDataImpl : NetMessage<CCSUsrMsg_EndOfMatchAllPlayersData>, CCSUsrMsg_EndOfMatchAllPlayersData
{
    public CCSUsrMsg_EndOfMatchAllPlayersDataImpl(nint handle, bool isManuallyAllocated) : base(handle, isManuallyAllocated)
    {
    }

    private IProtobufRepeatedFieldSubMessageType<CCSUsrMsg_EndOfMatchAllPlayersData_PlayerData>? _Allplayerdata;
    public IProtobufRepeatedFieldSubMessageType<CCSUsrMsg_EndOfMatchAllPlayersData_PlayerData> Allplayerdata
    { get => _Allplayerdata ??= new ProtobufRepeatedFieldSubMessageType<CCSUsrMsg_EndOfMatchAllPlayersData_PlayerData>(Accessor, 1 /* allplayerdata */); }
    public int Scene
    { get => Accessor.GetInt32(2 /* scene */); set => Accessor.SetInt32(2 /* scene */, value); }
}