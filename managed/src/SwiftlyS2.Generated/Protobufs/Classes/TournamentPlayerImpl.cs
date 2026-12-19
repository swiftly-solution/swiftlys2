using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class TournamentPlayerImpl : TypedProtobuf<TournamentPlayer>, TournamentPlayer
{
    public TournamentPlayerImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public uint AccountId
    { get => Accessor.GetUInt32(1 /* account_id */); set => Accessor.SetUInt32(1 /* account_id */, value); }
    public string PlayerNick
    { get => Accessor.GetString(2 /* player_nick */); set => Accessor.SetString(2 /* player_nick */, value); }
    public string PlayerName
    { get => Accessor.GetString(3 /* player_name */); set => Accessor.SetString(3 /* player_name */, value); }
    public uint PlayerDob
    { get => Accessor.GetUInt32(4 /* player_dob */); set => Accessor.SetUInt32(4 /* player_dob */, value); }
    public string PlayerFlag
    { get => Accessor.GetString(5 /* player_flag */); set => Accessor.SetString(5 /* player_flag */, value); }
    public string PlayerLocation
    { get => Accessor.GetString(6 /* player_location */); set => Accessor.SetString(6 /* player_location */, value); }
    public string PlayerDesc
    { get => Accessor.GetString(7 /* player_desc */); set => Accessor.SetString(7 /* player_desc */, value); }
}