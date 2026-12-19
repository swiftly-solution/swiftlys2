using SwiftlyS2.Core.GameEvents;
using SwiftlyS2.Shared.GameEvents;
using SwiftlyS2.Shared.SchemaDefinitions;
using SwiftlyS2.Shared.GameEventDefinitions;
using SwiftlyS2.Shared.Players;

namespace SwiftlyS2.Core.GameEventDefinitions;

// generated
/// <summary>
/// Event "add_bullet_hit_marker"
/// </summary>
internal class EventAddBulletHitMarkerImpl : GameEvent<EventAddBulletHitMarker>, EventAddBulletHitMarker
{

    public EventAddBulletHitMarkerImpl(nint address) : base(address)
    {
    }

    public CCSPlayerController UserIdController
    { get => Accessor.GetPlayerController(0x3E7B804Bu /* userid */); }

    public CCSPlayerPawn UserIdPawn
    { get => Accessor.GetPlayerPawn(0x3E7B804Bu /* userid */); }

    public IPlayer? UserIdPlayer
    { get => Accessor.GetPlayer(0x3E7B804Bu /* userid */); }

    public int UserId
    { get => Accessor.GetInt32(0x3E7B804Bu /* userid */); set => Accessor.SetInt32(0x3E7B804Bu /* userid */, value); }

    public short Bone
    { get => (short)Accessor.GetInt32(0xE9D3BDDFu /* bone */); set => Accessor.SetInt32(0xE9D3BDDFu /* bone */, value); }

    public short PosX
    { get => (short)Accessor.GetInt32(0x99B9F5EAu /* pos_x */); set => Accessor.SetInt32(0x99B9F5EAu /* pos_x */, value); }

    public short PosY
    { get => (short)Accessor.GetInt32(0x13F5D999u /* pos_y */); set => Accessor.SetInt32(0x13F5D999u /* pos_y */, value); }

    public short PosZ
    { get => (short)Accessor.GetInt32(0xE77EF8FDu /* pos_z */); set => Accessor.SetInt32(0xE77EF8FDu /* pos_z */, value); }

    public short AngX
    { get => (short)Accessor.GetInt32(0x4983C19Fu /* ang_x */); set => Accessor.SetInt32(0x4983C19Fu /* ang_x */, value); }

    public short AngY
    { get => (short)Accessor.GetInt32(0x624F6212u /* ang_y */); set => Accessor.SetInt32(0x624F6212u /* ang_y */, value); }

    public short AngZ
    { get => (short)Accessor.GetInt32(0xF077F2FAu /* ang_z */); set => Accessor.SetInt32(0xF077F2FAu /* ang_z */, value); }

    public short StartX
    { get => (short)Accessor.GetInt32(0x1FF262BFu /* start_x */); set => Accessor.SetInt32(0x1FF262BFu /* start_x */, value); }

    public short StartY
    { get => (short)Accessor.GetInt32(0x30285613u /* start_y */); set => Accessor.SetInt32(0x30285613u /* start_y */, value); }

    public short StartZ
    { get => (short)Accessor.GetInt32(0xE5C46F60u /* start_z */); set => Accessor.SetInt32(0xE5C46F60u /* start_z */, value); }

    public bool Hit
    { get => Accessor.GetBool(0xE7BF19ADu /* hit */); set => Accessor.SetBool(0xE7BF19ADu /* hit */, value); }
}
