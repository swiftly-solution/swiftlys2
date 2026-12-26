using SwiftlyS2.Core.GameEvents;
using SwiftlyS2.Shared.GameEvents;
using SwiftlyS2.Shared.SchemaDefinitions;
using SwiftlyS2.Shared.GameEventDefinitions;
using SwiftlyS2.Shared.Players;

namespace SwiftlyS2.Core.GameEventDefinitions;

// generated
/// <summary>
/// Event "instructor_server_hint_create"
/// create a hint using data supplied entirely by the server/map. Intended for hints to smooth playtests before content is ready to make the hint unneccessary. NOT INTENDED AS A SHIPPABLE CRUTCH
/// </summary>
internal class EventInstructorServerHintCreateImpl : GameEvent<EventInstructorServerHintCreate>, EventInstructorServerHintCreate
{

    public EventInstructorServerHintCreateImpl(nint address) : base(address)
    {
    }

    // user ID of the player that triggered the hint
    public CCSPlayerController UserIdController
    { get => Accessor.GetPlayerController(0x3E7B804Bu /* userid */); }

    // user ID of the player that triggered the hint
    public CCSPlayerPawn UserIdPawn
    { get => Accessor.GetPlayerPawn(0x3E7B804Bu /* userid */); }

    // user ID of the player that triggered the hint
    public IPlayer? UserIdPlayer
    { get => Accessor.GetPlayer(0x3E7B804Bu /* userid */); }

    // user ID of the player that triggered the hint
    public int UserId
    { get => Accessor.GetInt32(0x3E7B804Bu /* userid */); set => Accessor.SetInt32(0x3E7B804Bu /* userid */, value); }

    // entity id of the env_instructor_hint that fired the event
    public int HintEntindex
    { get => Accessor.GetInt32(0xF3DA5083u /* hint_entindex */); set => Accessor.SetInt32(0xF3DA5083u /* hint_entindex */, value); }

    // what to name the hint. For referencing it again later (e.g. a kill command for the hint instead of a timeout)
    public string HintName
    { get => Accessor.GetString(0x6B890399u /* hint_name */); set => Accessor.SetString(0x6B890399u /* hint_name */, value); }

    // type name so that messages of the same type will replace each other
    public string HintReplaceKey
    { get => Accessor.GetString(0xFA0C397Au /* hint_replace_key */); set => Accessor.SetString(0xFA0C397Au /* hint_replace_key */, value); }

    // entity id that the hint should display at
    public int HintTarget
    { get => Accessor.GetInt32(0x3FA85B8Eu /* hint_target */); set => Accessor.SetInt32(0x3FA85B8Eu /* hint_target */, value); }

    // playerslot of the activator
    public CCSPlayerController HintActivatorUseridController
    { get => Accessor.GetPlayerController(0xAC88F882u /* hint_activator_userid */); }

    // playerslot of the activator
    public CCSPlayerPawn HintActivatorUseridPawn
    { get => Accessor.GetPlayerPawn(0xAC88F882u /* hint_activator_userid */); }

    // playerslot of the activator
    public IPlayer? HintActivatorUseridPlayer
    { get => Accessor.GetPlayer(0xAC88F882u /* hint_activator_userid */); }

    // playerslot of the activator
    public int HintActivatorUserid
    { get => Accessor.GetInt32(0xAC88F882u /* hint_activator_userid */); set => Accessor.SetInt32(0xAC88F882u /* hint_activator_userid */, value); }

    // how long in seconds until the hint automatically times out, 0 = never
    public short HintTimeout
    { get => (short)Accessor.GetInt32(0x7DF70542u /* hint_timeout */); set => Accessor.SetInt32(0x7DF70542u /* hint_timeout */, value); }

    // the hint icon to use when the hint is onscreen. e.g. "icon_alert_red"
    public string HintIconOnscreen
    { get => Accessor.GetString(0x3B9B7B92u /* hint_icon_onscreen */); set => Accessor.SetString(0x3B9B7B92u /* hint_icon_onscreen */, value); }

    // the hint icon to use when the hint is offscreen. e.g. "icon_alert"
    public string HintIconOffscreen
    { get => Accessor.GetString(0xEBD625B1u /* hint_icon_offscreen */); set => Accessor.SetString(0xEBD625B1u /* hint_icon_offscreen */, value); }

    // the hint caption. e.g. "#ThisIsDangerous"
    public string HintCaption
    { get => Accessor.GetString(0x5CD0F777u /* hint_caption */); set => Accessor.SetString(0x5CD0F777u /* hint_caption */, value); }

    // the hint caption that only the activator sees e.g. "#YouPushedItGood"
    public string HintActivatorCaption
    { get => Accessor.GetString(0xF058103Cu /* hint_activator_caption */); set => Accessor.SetString(0xF058103Cu /* hint_activator_caption */, value); }

    // the hint color in "r,g,b" format where each component is 0-255
    public string HintColor
    { get => Accessor.GetString(0x55AF71AAu /* hint_color */); set => Accessor.SetString(0x55AF71AAu /* hint_color */, value); }

    // how far on the z axis to offset the hint from entity origin
    public float HintIconOffset
    { get => Accessor.GetFloat(0xE97186B1u /* hint_icon_offset */); set => Accessor.SetFloat(0xE97186B1u /* hint_icon_offset */, value); }

    // range before the hint is culled
    public float HintRange
    { get => Accessor.GetFloat(0xCCCD36D7u /* hint_range */); set => Accessor.SetFloat(0xCCCD36D7u /* hint_range */, value); }

    // hint flags
    public int HintFlags
    { get => Accessor.GetInt32(0xA3E2E2E2u /* hint_flags */); set => Accessor.SetInt32(0xA3E2E2E2u /* hint_flags */, value); }

    // bindings to use when use_binding is the onscreen icon
    public string HintBinding
    { get => Accessor.GetString(0xBDA05BC4u /* hint_binding */); set => Accessor.SetString(0xBDA05BC4u /* hint_binding */, value); }

    // if false, the hint will dissappear if the target entity is invisible
    public bool HintAllowNodrawTarget
    { get => Accessor.GetBool(0x10A54AF3u /* hint_allow_nodraw_target */); set => Accessor.SetBool(0x10A54AF3u /* hint_allow_nodraw_target */, value); }

    // if true, the hint will not show when outside the player view
    public bool HintNooffscreen
    { get => Accessor.GetBool(0x30BAC1F6u /* hint_nooffscreen */); set => Accessor.SetBool(0x30BAC1F6u /* hint_nooffscreen */, value); }

    // if true, the hint caption will show even if the hint is occluded
    public bool HintForcecaption
    { get => Accessor.GetBool(0x8CDAF1CAu /* hint_forcecaption */); set => Accessor.SetBool(0x8CDAF1CAu /* hint_forcecaption */, value); }

    // if true, only the local player will see the hint
    public bool HintLocalPlayerOnly
    { get => Accessor.GetBool(0x224D216Cu /* hint_local_player_only */); set => Accessor.SetBool(0x224D216Cu /* hint_local_player_only */, value); }

    // Game sound to play
    public string HintStartSound
    { get => Accessor.GetString(0x1513E8B0u /* hint_start_sound */); set => Accessor.SetString(0x1513E8B0u /* hint_start_sound */, value); }

    // Path for Panorama layout file
    public string HintLayoutfile
    { get => Accessor.GetString(0x22A1CEB1u /* hint_layoutfile */); set => Accessor.SetString(0x22A1CEB1u /* hint_layoutfile */, value); }

    // Attachment type for the Panorama panel
    public short HintVrPanelType
    { get => (short)Accessor.GetInt32(0x5D0F1EA8u /* hint_vr_panel_type */); set => Accessor.SetInt32(0x5D0F1EA8u /* hint_vr_panel_type */, value); }

    // Height offset for attached panels
    public float HintVrHeightOffset
    { get => Accessor.GetFloat(0x4C460DC8u /* hint_vr_height_offset */); set => Accessor.SetFloat(0x4C460DC8u /* hint_vr_height_offset */, value); }

    // offset for attached panels
    public float HintVrOffsetX
    { get => Accessor.GetFloat(0xE6116840u /* hint_vr_offset_x */); set => Accessor.SetFloat(0xE6116840u /* hint_vr_offset_x */, value); }

    // offset for attached panels
    public float HintVrOffsetY
    { get => Accessor.GetFloat(0x2E89970Eu /* hint_vr_offset_y */); set => Accessor.SetFloat(0x2E89970Eu /* hint_vr_offset_y */, value); }

    // offset for attached panels
    public float HintVrOffsetZ
    { get => Accessor.GetFloat(0xD2B0C0E0u /* hint_vr_offset_z */); set => Accessor.SetFloat(0xD2B0C0E0u /* hint_vr_offset_z */, value); }

    // gamepad bindings to use when use_binding is the onscreen icon
    public string HintGamepadBinding
    { get => Accessor.GetString(0x6E09A77Eu /* hint_gamepad_binding */); set => Accessor.SetString(0x6E09A77Eu /* hint_gamepad_binding */, value); }
}
