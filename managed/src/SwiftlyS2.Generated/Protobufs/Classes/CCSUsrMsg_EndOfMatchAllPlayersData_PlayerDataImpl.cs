using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CCSUsrMsg_EndOfMatchAllPlayersData_PlayerDataImpl : TypedProtobuf<CCSUsrMsg_EndOfMatchAllPlayersData_PlayerData>, CCSUsrMsg_EndOfMatchAllPlayersData_PlayerData
{
    public CCSUsrMsg_EndOfMatchAllPlayersData_PlayerDataImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public int Slot
    { get => Accessor.GetInt32(1 /* slot */); set => Accessor.SetInt32(1 /* slot */, value); }
    public ulong Xuid
    { get => Accessor.GetUInt64(2 /* xuid */); set => Accessor.SetUInt64(2 /* xuid */, value); }
    public string Name
    { get => Accessor.GetString(3 /* name */); set => Accessor.SetString(3 /* name */, value); }
    public int Teamnumber
    { get => Accessor.GetInt32(4 /* teamnumber */); set => Accessor.SetInt32(4 /* teamnumber */, value); }
    private CCSUsrMsg_EndOfMatchAllPlayersData_AccoladeImpl? _Nomination;
    public CCSUsrMsg_EndOfMatchAllPlayersData_Accolade Nomination
    { get { var instance = _Nomination ??= new CCSUsrMsg_EndOfMatchAllPlayersData_AccoladeImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 5 /* nomination */)); return instance; } }
    private IProtobufRepeatedFieldSubMessageType<CEconItemPreviewDataBlock>? _Items;
    public IProtobufRepeatedFieldSubMessageType<CEconItemPreviewDataBlock> Items
    { get => _Items ??= new ProtobufRepeatedFieldSubMessageType<CEconItemPreviewDataBlock>(Accessor, 6 /* items */); }
    public int Playercolor
    { get => Accessor.GetInt32(7 /* playercolor */); set => Accessor.SetInt32(7 /* playercolor */, value); }
    public bool Isbot
    { get => Accessor.GetBool(8 /* isbot */); set => Accessor.SetBool(8 /* isbot */, value); }
}