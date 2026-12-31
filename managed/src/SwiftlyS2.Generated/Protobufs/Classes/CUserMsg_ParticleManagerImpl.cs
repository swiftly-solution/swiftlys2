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
    private CUserMsg_ParticleManager_ReleaseParticleIndexImpl? _ReleaseParticleIndex;
    public CUserMsg_ParticleManager_ReleaseParticleIndex ReleaseParticleIndex
    { get { var instance = _ReleaseParticleIndex ??= new CUserMsg_ParticleManager_ReleaseParticleIndexImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 3 /* release_particle_index */)); return instance; } }
    private CUserMsg_ParticleManager_CreateParticleImpl? _CreateParticle;
    public CUserMsg_ParticleManager_CreateParticle CreateParticle
    { get { var instance = _CreateParticle ??= new CUserMsg_ParticleManager_CreateParticleImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 4 /* create_particle */)); return instance; } }
    private CUserMsg_ParticleManager_DestroyParticleImpl? _DestroyParticle;
    public CUserMsg_ParticleManager_DestroyParticle DestroyParticle
    { get { var instance = _DestroyParticle ??= new CUserMsg_ParticleManager_DestroyParticleImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 5 /* destroy_particle */)); return instance; } }
    private CUserMsg_ParticleManager_DestroyParticleInvolvingImpl? _DestroyParticleInvolving;
    public CUserMsg_ParticleManager_DestroyParticleInvolving DestroyParticleInvolving
    { get { var instance = _DestroyParticleInvolving ??= new CUserMsg_ParticleManager_DestroyParticleInvolvingImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 6 /* destroy_particle_involving */)); return instance; } }
    private CUserMsg_ParticleManager_UpdateParticle_OBSOLETEImpl? _UpdateParticle;
    public CUserMsg_ParticleManager_UpdateParticle_OBSOLETE UpdateParticle
    { get { var instance = _UpdateParticle ??= new CUserMsg_ParticleManager_UpdateParticle_OBSOLETEImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 7 /* update_particle */)); return instance; } }
    private CUserMsg_ParticleManager_UpdateParticleFwd_OBSOLETEImpl? _UpdateParticleFwd;
    public CUserMsg_ParticleManager_UpdateParticleFwd_OBSOLETE UpdateParticleFwd
    { get { var instance = _UpdateParticleFwd ??= new CUserMsg_ParticleManager_UpdateParticleFwd_OBSOLETEImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 8 /* update_particle_fwd */)); return instance; } }
    private CUserMsg_ParticleManager_UpdateParticleOrient_OBSOLETEImpl? _UpdateParticleOrient;
    public CUserMsg_ParticleManager_UpdateParticleOrient_OBSOLETE UpdateParticleOrient
    { get { var instance = _UpdateParticleOrient ??= new CUserMsg_ParticleManager_UpdateParticleOrient_OBSOLETEImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 9 /* update_particle_orient */)); return instance; } }
    private CUserMsg_ParticleManager_UpdateParticleFallbackImpl? _UpdateParticleFallback;
    public CUserMsg_ParticleManager_UpdateParticleFallback UpdateParticleFallback
    { get { var instance = _UpdateParticleFallback ??= new CUserMsg_ParticleManager_UpdateParticleFallbackImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 10 /* update_particle_fallback */)); return instance; } }
    private CUserMsg_ParticleManager_UpdateParticleOffsetImpl? _UpdateParticleOffset;
    public CUserMsg_ParticleManager_UpdateParticleOffset UpdateParticleOffset
    { get { var instance = _UpdateParticleOffset ??= new CUserMsg_ParticleManager_UpdateParticleOffsetImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 11 /* update_particle_offset */)); return instance; } }
    private CUserMsg_ParticleManager_UpdateParticleEntImpl? _UpdateParticleEnt;
    public CUserMsg_ParticleManager_UpdateParticleEnt UpdateParticleEnt
    { get { var instance = _UpdateParticleEnt ??= new CUserMsg_ParticleManager_UpdateParticleEntImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 12 /* update_particle_ent */)); return instance; } }
    private CUserMsg_ParticleManager_UpdateParticleShouldDrawImpl? _UpdateParticleShouldDraw;
    public CUserMsg_ParticleManager_UpdateParticleShouldDraw UpdateParticleShouldDraw
    { get { var instance = _UpdateParticleShouldDraw ??= new CUserMsg_ParticleManager_UpdateParticleShouldDrawImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 14 /* update_particle_should_draw */)); return instance; } }
    private CUserMsg_ParticleManager_UpdateParticleSetFrozenImpl? _UpdateParticleSetFrozen;
    public CUserMsg_ParticleManager_UpdateParticleSetFrozen UpdateParticleSetFrozen
    { get { var instance = _UpdateParticleSetFrozen ??= new CUserMsg_ParticleManager_UpdateParticleSetFrozenImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 15 /* update_particle_set_frozen */)); return instance; } }
    private CUserMsg_ParticleManager_ChangeControlPointAttachmentImpl? _ChangeControlPointAttachment;
    public CUserMsg_ParticleManager_ChangeControlPointAttachment ChangeControlPointAttachment
    { get { var instance = _ChangeControlPointAttachment ??= new CUserMsg_ParticleManager_ChangeControlPointAttachmentImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 16 /* change_control_point_attachment */)); return instance; } }
    private CUserMsg_ParticleManager_UpdateEntityPositionImpl? _UpdateEntityPosition;
    public CUserMsg_ParticleManager_UpdateEntityPosition UpdateEntityPosition
    { get { var instance = _UpdateEntityPosition ??= new CUserMsg_ParticleManager_UpdateEntityPositionImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 17 /* update_entity_position */)); return instance; } }
    private CUserMsg_ParticleManager_SetParticleFoWPropertiesImpl? _SetParticleFowProperties;
    public CUserMsg_ParticleManager_SetParticleFoWProperties SetParticleFowProperties
    { get { var instance = _SetParticleFowProperties ??= new CUserMsg_ParticleManager_SetParticleFoWPropertiesImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 18 /* set_particle_fow_properties */)); return instance; } }
    private CUserMsg_ParticleManager_SetParticleTextImpl? _SetParticleText;
    public CUserMsg_ParticleManager_SetParticleText SetParticleText
    { get { var instance = _SetParticleText ??= new CUserMsg_ParticleManager_SetParticleTextImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 19 /* set_particle_text */)); return instance; } }
    private CUserMsg_ParticleManager_SetParticleShouldCheckFoWImpl? _SetParticleShouldCheckFow;
    public CUserMsg_ParticleManager_SetParticleShouldCheckFoW SetParticleShouldCheckFow
    { get { var instance = _SetParticleShouldCheckFow ??= new CUserMsg_ParticleManager_SetParticleShouldCheckFoWImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 20 /* set_particle_should_check_fow */)); return instance; } }
    private CUserMsg_ParticleManager_SetControlPointModelImpl? _SetControlPointModel;
    public CUserMsg_ParticleManager_SetControlPointModel SetControlPointModel
    { get { var instance = _SetControlPointModel ??= new CUserMsg_ParticleManager_SetControlPointModelImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 21 /* set_control_point_model */)); return instance; } }
    private CUserMsg_ParticleManager_SetControlPointSnapshotImpl? _SetControlPointSnapshot;
    public CUserMsg_ParticleManager_SetControlPointSnapshot SetControlPointSnapshot
    { get { var instance = _SetControlPointSnapshot ??= new CUserMsg_ParticleManager_SetControlPointSnapshotImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 22 /* set_control_point_snapshot */)); return instance; } }
    private CUserMsg_ParticleManager_SetTextureAttributeImpl? _SetTextureAttribute;
    public CUserMsg_ParticleManager_SetTextureAttribute SetTextureAttribute
    { get { var instance = _SetTextureAttribute ??= new CUserMsg_ParticleManager_SetTextureAttributeImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 23 /* set_texture_attribute */)); return instance; } }
    private CUserMsg_ParticleManager_SetSceneObjectGenericFlagImpl? _SetSceneObjectGenericFlag;
    public CUserMsg_ParticleManager_SetSceneObjectGenericFlag SetSceneObjectGenericFlag
    { get { var instance = _SetSceneObjectGenericFlag ??= new CUserMsg_ParticleManager_SetSceneObjectGenericFlagImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 24 /* set_scene_object_generic_flag */)); return instance; } }
    private CUserMsg_ParticleManager_SetSceneObjectTintAndDesatImpl? _SetSceneObjectTintAndDesat;
    public CUserMsg_ParticleManager_SetSceneObjectTintAndDesat SetSceneObjectTintAndDesat
    { get { var instance = _SetSceneObjectTintAndDesat ??= new CUserMsg_ParticleManager_SetSceneObjectTintAndDesatImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 25 /* set_scene_object_tint_and_desat */)); return instance; } }
    private CUserMsg_ParticleManager_DestroyParticleNamedImpl? _DestroyParticleNamed;
    public CUserMsg_ParticleManager_DestroyParticleNamed DestroyParticleNamed
    { get { var instance = _DestroyParticleNamed ??= new CUserMsg_ParticleManager_DestroyParticleNamedImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 26 /* destroy_particle_named */)); return instance; } }
    private CUserMsg_ParticleManager_ParticleSkipToTimeImpl? _ParticleSkipToTime;
    public CUserMsg_ParticleManager_ParticleSkipToTime ParticleSkipToTime
    { get { var instance = _ParticleSkipToTime ??= new CUserMsg_ParticleManager_ParticleSkipToTimeImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 27 /* particle_skip_to_time */)); return instance; } }
    private CUserMsg_ParticleManager_ParticleCanFreezeImpl? _ParticleCanFreeze;
    public CUserMsg_ParticleManager_ParticleCanFreeze ParticleCanFreeze
    { get { var instance = _ParticleCanFreeze ??= new CUserMsg_ParticleManager_ParticleCanFreezeImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 28 /* particle_can_freeze */)); return instance; } }
    private CUserMsg_ParticleManager_SetParticleNamedValueContextImpl? _SetNamedValueContext;
    public CUserMsg_ParticleManager_SetParticleNamedValueContext SetNamedValueContext
    { get { var instance = _SetNamedValueContext ??= new CUserMsg_ParticleManager_SetParticleNamedValueContextImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 29 /* set_named_value_context */)); return instance; } }
    private CUserMsg_ParticleManager_UpdateParticleTransformImpl? _UpdateParticleTransform;
    public CUserMsg_ParticleManager_UpdateParticleTransform UpdateParticleTransform
    { get { var instance = _UpdateParticleTransform ??= new CUserMsg_ParticleManager_UpdateParticleTransformImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 30 /* update_particle_transform */)); return instance; } }
    private CUserMsg_ParticleManager_ParticleFreezeTransitionOverrideImpl? _ParticleFreezeTransitionOverride;
    public CUserMsg_ParticleManager_ParticleFreezeTransitionOverride ParticleFreezeTransitionOverride
    { get { var instance = _ParticleFreezeTransitionOverride ??= new CUserMsg_ParticleManager_ParticleFreezeTransitionOverrideImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 31 /* particle_freeze_transition_override */)); return instance; } }
    private CUserMsg_ParticleManager_FreezeParticleInvolvingImpl? _FreezeParticleInvolving;
    public CUserMsg_ParticleManager_FreezeParticleInvolving FreezeParticleInvolving
    { get { var instance = _FreezeParticleInvolving ??= new CUserMsg_ParticleManager_FreezeParticleInvolvingImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 32 /* freeze_particle_involving */)); return instance; } }
    private CUserMsg_ParticleManager_AddModellistOverrideElementImpl? _AddModellistOverrideElement;
    public CUserMsg_ParticleManager_AddModellistOverrideElement AddModellistOverrideElement
    { get { var instance = _AddModellistOverrideElement ??= new CUserMsg_ParticleManager_AddModellistOverrideElementImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 33 /* add_modellist_override_element */)); return instance; } }
    private CUserMsg_ParticleManager_ClearModellistOverrideImpl? _ClearModellistOverride;
    public CUserMsg_ParticleManager_ClearModellistOverride ClearModellistOverride
    { get { var instance = _ClearModellistOverride ??= new CUserMsg_ParticleManager_ClearModellistOverrideImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 34 /* clear_modellist_override */)); return instance; } }
    private CUserMsg_ParticleManager_CreatePhysicsSimImpl? _CreatePhysicsSim;
    public CUserMsg_ParticleManager_CreatePhysicsSim CreatePhysicsSim
    { get { var instance = _CreatePhysicsSim ??= new CUserMsg_ParticleManager_CreatePhysicsSimImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 35 /* create_physics_sim */)); return instance; } }
    private CUserMsg_ParticleManager_DestroyPhysicsSimImpl? _DestroyPhysicsSim;
    public CUserMsg_ParticleManager_DestroyPhysicsSim DestroyPhysicsSim
    { get { var instance = _DestroyPhysicsSim ??= new CUserMsg_ParticleManager_DestroyPhysicsSimImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 36 /* destroy_physics_sim */)); return instance; } }
    private CUserMsg_ParticleManager_SetVDataImpl? _SetVdata;
    public CUserMsg_ParticleManager_SetVData SetVdata
    { get { var instance = _SetVdata ??= new CUserMsg_ParticleManager_SetVDataImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 37 /* set_vdata */)); return instance; } }
    private CUserMsg_ParticleManager_SetMaterialOverrideImpl? _SetMaterialOverride;
    public CUserMsg_ParticleManager_SetMaterialOverride SetMaterialOverride
    { get { var instance = _SetMaterialOverride ??= new CUserMsg_ParticleManager_SetMaterialOverrideImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 38 /* set_material_override */)); return instance; } }
    private CUserMsg_ParticleManager_AddFanImpl? _AddFan;
    public CUserMsg_ParticleManager_AddFan AddFan
    { get { var instance = _AddFan ??= new CUserMsg_ParticleManager_AddFanImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 39 /* add_fan */)); return instance; } }
    private CUserMsg_ParticleManager_UpdateFanImpl? _UpdateFan;
    public CUserMsg_ParticleManager_UpdateFan UpdateFan
    { get { var instance = _UpdateFan ??= new CUserMsg_ParticleManager_UpdateFanImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 40 /* update_fan */)); return instance; } }
    private CUserMsg_ParticleManager_SetParticleClusterGrowthImpl? _SetParticleClusterGrowth;
    public CUserMsg_ParticleManager_SetParticleClusterGrowth SetParticleClusterGrowth
    { get { var instance = _SetParticleClusterGrowth ??= new CUserMsg_ParticleManager_SetParticleClusterGrowthImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 41 /* set_particle_cluster_growth */)); return instance; } }
    private CUserMsg_ParticleManager_RemoveFanImpl? _RemoveFan;
    public CUserMsg_ParticleManager_RemoveFan RemoveFan
    { get { var instance = _RemoveFan ??= new CUserMsg_ParticleManager_RemoveFanImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 42 /* remove_fan */)); return instance; } }
    private CUserMsg_ParticleManager_CreateSmokeGridImpl? _CreateSmokeGrid;
    public CUserMsg_ParticleManager_CreateSmokeGrid CreateSmokeGrid
    { get { var instance = _CreateSmokeGrid ??= new CUserMsg_ParticleManager_CreateSmokeGridImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 43 /* create_smoke_grid */)); return instance; } }
    private CUserMsg_ParticleManager_SetOverrideTextureImpl? _SetOverrideTexture;
    public CUserMsg_ParticleManager_SetOverrideTexture SetOverrideTexture
    { get { var instance = _SetOverrideTexture ??= new CUserMsg_ParticleManager_SetOverrideTextureImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 44 /* set_override_texture */)); return instance; } }
}