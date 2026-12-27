using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CUserMsg_ParticleManagerImpl : NetMessage<CUserMsg_ParticleManager>, CUserMsg_ParticleManager
{
    public CUserMsg_ParticleManagerImpl(nint handle, bool isManuallyAllocated) : base(handle, isManuallyAllocated)
    {
    }

    public PARTICLE_MESSAGE Type
    { get => (PARTICLE_MESSAGE)Accessor.GetInt32(1 /* type */); set => Accessor.SetInt32(1 /* type */, (int)value); }
    public uint Index
    { get => Accessor.GetUInt32(2 /* index */); set => Accessor.SetUInt32(2 /* index */, value); }
    public CUserMsg_ParticleManager_ReleaseParticleIndex ReleaseParticleIndex
    { get => new CUserMsg_ParticleManager_ReleaseParticleIndexImpl(NativeNetMessages.GetNestedMessage(Address, 3 /* release_particle_index */), false); }
    public CUserMsg_ParticleManager_CreateParticle CreateParticle
    { get => new CUserMsg_ParticleManager_CreateParticleImpl(NativeNetMessages.GetNestedMessage(Address, 4 /* create_particle */), false); }
    public CUserMsg_ParticleManager_DestroyParticle DestroyParticle
    { get => new CUserMsg_ParticleManager_DestroyParticleImpl(NativeNetMessages.GetNestedMessage(Address, 5 /* destroy_particle */), false); }
    public CUserMsg_ParticleManager_DestroyParticleInvolving DestroyParticleInvolving
    { get => new CUserMsg_ParticleManager_DestroyParticleInvolvingImpl(NativeNetMessages.GetNestedMessage(Address, 6 /* destroy_particle_involving */), false); }
    public CUserMsg_ParticleManager_UpdateParticle_OBSOLETE UpdateParticle
    { get => new CUserMsg_ParticleManager_UpdateParticle_OBSOLETEImpl(NativeNetMessages.GetNestedMessage(Address, 7 /* update_particle */), false); }
    public CUserMsg_ParticleManager_UpdateParticleFwd_OBSOLETE UpdateParticleFwd
    { get => new CUserMsg_ParticleManager_UpdateParticleFwd_OBSOLETEImpl(NativeNetMessages.GetNestedMessage(Address, 8 /* update_particle_fwd */), false); }
    public CUserMsg_ParticleManager_UpdateParticleOrient_OBSOLETE UpdateParticleOrient
    { get => new CUserMsg_ParticleManager_UpdateParticleOrient_OBSOLETEImpl(NativeNetMessages.GetNestedMessage(Address, 9 /* update_particle_orient */), false); }
    public CUserMsg_ParticleManager_UpdateParticleFallback UpdateParticleFallback
    { get => new CUserMsg_ParticleManager_UpdateParticleFallbackImpl(NativeNetMessages.GetNestedMessage(Address, 10 /* update_particle_fallback */), false); }
    public CUserMsg_ParticleManager_UpdateParticleOffset UpdateParticleOffset
    { get => new CUserMsg_ParticleManager_UpdateParticleOffsetImpl(NativeNetMessages.GetNestedMessage(Address, 11 /* update_particle_offset */), false); }
    public CUserMsg_ParticleManager_UpdateParticleEnt UpdateParticleEnt
    { get => new CUserMsg_ParticleManager_UpdateParticleEntImpl(NativeNetMessages.GetNestedMessage(Address, 12 /* update_particle_ent */), false); }
    public CUserMsg_ParticleManager_UpdateParticleShouldDraw UpdateParticleShouldDraw
    { get => new CUserMsg_ParticleManager_UpdateParticleShouldDrawImpl(NativeNetMessages.GetNestedMessage(Address, 14 /* update_particle_should_draw */), false); }
    public CUserMsg_ParticleManager_UpdateParticleSetFrozen UpdateParticleSetFrozen
    { get => new CUserMsg_ParticleManager_UpdateParticleSetFrozenImpl(NativeNetMessages.GetNestedMessage(Address, 15 /* update_particle_set_frozen */), false); }
    public CUserMsg_ParticleManager_ChangeControlPointAttachment ChangeControlPointAttachment
    { get => new CUserMsg_ParticleManager_ChangeControlPointAttachmentImpl(NativeNetMessages.GetNestedMessage(Address, 16 /* change_control_point_attachment */), false); }
    public CUserMsg_ParticleManager_UpdateEntityPosition UpdateEntityPosition
    { get => new CUserMsg_ParticleManager_UpdateEntityPositionImpl(NativeNetMessages.GetNestedMessage(Address, 17 /* update_entity_position */), false); }
    public CUserMsg_ParticleManager_SetParticleFoWProperties SetParticleFowProperties
    { get => new CUserMsg_ParticleManager_SetParticleFoWPropertiesImpl(NativeNetMessages.GetNestedMessage(Address, 18 /* set_particle_fow_properties */), false); }
    public CUserMsg_ParticleManager_SetParticleText SetParticleText
    { get => new CUserMsg_ParticleManager_SetParticleTextImpl(NativeNetMessages.GetNestedMessage(Address, 19 /* set_particle_text */), false); }
    public CUserMsg_ParticleManager_SetParticleShouldCheckFoW SetParticleShouldCheckFow
    { get => new CUserMsg_ParticleManager_SetParticleShouldCheckFoWImpl(NativeNetMessages.GetNestedMessage(Address, 20 /* set_particle_should_check_fow */), false); }
    public CUserMsg_ParticleManager_SetControlPointModel SetControlPointModel
    { get => new CUserMsg_ParticleManager_SetControlPointModelImpl(NativeNetMessages.GetNestedMessage(Address, 21 /* set_control_point_model */), false); }
    public CUserMsg_ParticleManager_SetControlPointSnapshot SetControlPointSnapshot
    { get => new CUserMsg_ParticleManager_SetControlPointSnapshotImpl(NativeNetMessages.GetNestedMessage(Address, 22 /* set_control_point_snapshot */), false); }
    public CUserMsg_ParticleManager_SetTextureAttribute SetTextureAttribute
    { get => new CUserMsg_ParticleManager_SetTextureAttributeImpl(NativeNetMessages.GetNestedMessage(Address, 23 /* set_texture_attribute */), false); }
    public CUserMsg_ParticleManager_SetSceneObjectGenericFlag SetSceneObjectGenericFlag
    { get => new CUserMsg_ParticleManager_SetSceneObjectGenericFlagImpl(NativeNetMessages.GetNestedMessage(Address, 24 /* set_scene_object_generic_flag */), false); }
    public CUserMsg_ParticleManager_SetSceneObjectTintAndDesat SetSceneObjectTintAndDesat
    { get => new CUserMsg_ParticleManager_SetSceneObjectTintAndDesatImpl(NativeNetMessages.GetNestedMessage(Address, 25 /* set_scene_object_tint_and_desat */), false); }
    public CUserMsg_ParticleManager_DestroyParticleNamed DestroyParticleNamed
    { get => new CUserMsg_ParticleManager_DestroyParticleNamedImpl(NativeNetMessages.GetNestedMessage(Address, 26 /* destroy_particle_named */), false); }
    public CUserMsg_ParticleManager_ParticleSkipToTime ParticleSkipToTime
    { get => new CUserMsg_ParticleManager_ParticleSkipToTimeImpl(NativeNetMessages.GetNestedMessage(Address, 27 /* particle_skip_to_time */), false); }
    public CUserMsg_ParticleManager_ParticleCanFreeze ParticleCanFreeze
    { get => new CUserMsg_ParticleManager_ParticleCanFreezeImpl(NativeNetMessages.GetNestedMessage(Address, 28 /* particle_can_freeze */), false); }
    public CUserMsg_ParticleManager_SetParticleNamedValueContext SetNamedValueContext
    { get => new CUserMsg_ParticleManager_SetParticleNamedValueContextImpl(NativeNetMessages.GetNestedMessage(Address, 29 /* set_named_value_context */), false); }
    public CUserMsg_ParticleManager_UpdateParticleTransform UpdateParticleTransform
    { get => new CUserMsg_ParticleManager_UpdateParticleTransformImpl(NativeNetMessages.GetNestedMessage(Address, 30 /* update_particle_transform */), false); }
    public CUserMsg_ParticleManager_ParticleFreezeTransitionOverride ParticleFreezeTransitionOverride
    { get => new CUserMsg_ParticleManager_ParticleFreezeTransitionOverrideImpl(NativeNetMessages.GetNestedMessage(Address, 31 /* particle_freeze_transition_override */), false); }
    public CUserMsg_ParticleManager_FreezeParticleInvolving FreezeParticleInvolving
    { get => new CUserMsg_ParticleManager_FreezeParticleInvolvingImpl(NativeNetMessages.GetNestedMessage(Address, 32 /* freeze_particle_involving */), false); }
    public CUserMsg_ParticleManager_AddModellistOverrideElement AddModellistOverrideElement
    { get => new CUserMsg_ParticleManager_AddModellistOverrideElementImpl(NativeNetMessages.GetNestedMessage(Address, 33 /* add_modellist_override_element */), false); }
    public CUserMsg_ParticleManager_ClearModellistOverride ClearModellistOverride
    { get => new CUserMsg_ParticleManager_ClearModellistOverrideImpl(NativeNetMessages.GetNestedMessage(Address, 34 /* clear_modellist_override */), false); }
    public CUserMsg_ParticleManager_CreatePhysicsSim CreatePhysicsSim
    { get => new CUserMsg_ParticleManager_CreatePhysicsSimImpl(NativeNetMessages.GetNestedMessage(Address, 35 /* create_physics_sim */), false); }
    public CUserMsg_ParticleManager_DestroyPhysicsSim DestroyPhysicsSim
    { get => new CUserMsg_ParticleManager_DestroyPhysicsSimImpl(NativeNetMessages.GetNestedMessage(Address, 36 /* destroy_physics_sim */), false); }
    public CUserMsg_ParticleManager_SetVData SetVdata
    { get => new CUserMsg_ParticleManager_SetVDataImpl(NativeNetMessages.GetNestedMessage(Address, 37 /* set_vdata */), false); }
    public CUserMsg_ParticleManager_SetMaterialOverride SetMaterialOverride
    { get => new CUserMsg_ParticleManager_SetMaterialOverrideImpl(NativeNetMessages.GetNestedMessage(Address, 38 /* set_material_override */), false); }
    public CUserMsg_ParticleManager_AddFan AddFan
    { get => new CUserMsg_ParticleManager_AddFanImpl(NativeNetMessages.GetNestedMessage(Address, 39 /* add_fan */), false); }
    public CUserMsg_ParticleManager_UpdateFan UpdateFan
    { get => new CUserMsg_ParticleManager_UpdateFanImpl(NativeNetMessages.GetNestedMessage(Address, 40 /* update_fan */), false); }
    public CUserMsg_ParticleManager_SetParticleClusterGrowth SetParticleClusterGrowth
    { get => new CUserMsg_ParticleManager_SetParticleClusterGrowthImpl(NativeNetMessages.GetNestedMessage(Address, 41 /* set_particle_cluster_growth */), false); }
    public CUserMsg_ParticleManager_RemoveFan RemoveFan
    { get => new CUserMsg_ParticleManager_RemoveFanImpl(NativeNetMessages.GetNestedMessage(Address, 42 /* remove_fan */), false); }
    public CUserMsg_ParticleManager_CreateSmokeGrid CreateSmokeGrid
    { get => new CUserMsg_ParticleManager_CreateSmokeGridImpl(NativeNetMessages.GetNestedMessage(Address, 43 /* create_smoke_grid */), false); }
    public CUserMsg_ParticleManager_SetOverrideTexture SetOverrideTexture
    { get => new CUserMsg_ParticleManager_SetOverrideTextureImpl(NativeNetMessages.GetNestedMessage(Address, 44 /* set_override_texture */), false); }
}