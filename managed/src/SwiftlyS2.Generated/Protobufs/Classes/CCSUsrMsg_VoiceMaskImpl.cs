using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CCSUsrMsg_VoiceMaskImpl : NetMessage<CCSUsrMsg_VoiceMask>, CCSUsrMsg_VoiceMask
{
    public CCSUsrMsg_VoiceMaskImpl(nint handle, bool isManuallyAllocated) : base(handle, isManuallyAllocated)
    {
    }

    private IProtobufRepeatedFieldSubMessageType<CCSUsrMsg_VoiceMask_PlayerMask>? _PlayerMasks;
    public IProtobufRepeatedFieldSubMessageType<CCSUsrMsg_VoiceMask_PlayerMask> PlayerMasks
    { get => _PlayerMasks ??= new ProtobufRepeatedFieldSubMessageType<CCSUsrMsg_VoiceMask_PlayerMask>(Accessor, 1 /* player_masks */); }
    public bool PlayerModEnable
    { get => Accessor.GetBool(2 /* player_mod_enable */); set => Accessor.SetBool(2 /* player_mod_enable */, value); }
}