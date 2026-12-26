using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CMsgPlayerBulletHitImpl : TypedProtobuf<CMsgPlayerBulletHit>, CMsgPlayerBulletHit
{
    public CMsgPlayerBulletHitImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public int AttackerSlot
    { get => Accessor.GetInt32(1 /* attacker_slot */); set => Accessor.SetInt32(1 /* attacker_slot */, value); }
    public int VictimSlot
    { get => Accessor.GetInt32(2 /* victim_slot */); set => Accessor.SetInt32(2 /* victim_slot */, value); }
    public Vector VictimPos
    { get => Accessor.GetVector(3 /* victim_pos */); set => Accessor.SetVector(3 /* victim_pos */, value); }
    public int HitGroup
    { get => Accessor.GetInt32(4 /* hit_group */); set => Accessor.SetInt32(4 /* hit_group */, value); }
    public int Damage
    { get => Accessor.GetInt32(5 /* damage */); set => Accessor.SetInt32(5 /* damage */, value); }
    public int PenetrationCount
    { get => Accessor.GetInt32(6 /* penetration_count */); set => Accessor.SetInt32(6 /* penetration_count */, value); }
    public bool IsKill
    { get => Accessor.GetBool(7 /* is_kill */); set => Accessor.SetBool(7 /* is_kill */, value); }
    public bool ThroughSmoke
    { get => Accessor.GetBool(8 /* through_smoke */); set => Accessor.SetBool(8 /* through_smoke */, value); }
}