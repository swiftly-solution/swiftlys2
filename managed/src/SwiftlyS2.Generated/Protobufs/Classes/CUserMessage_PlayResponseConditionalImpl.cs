using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CUserMessage_PlayResponseConditionalImpl : NetMessage<CUserMessage_PlayResponseConditional>, CUserMessage_PlayResponseConditional
{
    public CUserMessage_PlayResponseConditionalImpl(nint handle, bool isManuallyAllocated) : base(handle, isManuallyAllocated)
    {
    }

    public int EntIndex
    { get => Accessor.GetInt32(1 /* ent_index */); set => Accessor.SetInt32(1 /* ent_index */, value); }
    private IProtobufRepeatedFieldValueType<int>? _PlayerSlots;
    public IProtobufRepeatedFieldValueType<int> PlayerSlots
    { get => _PlayerSlots ??= new ProtobufRepeatedFieldValueType<int>(Accessor, 2 /* player_slots */); }
    public string Response
    { get => Accessor.GetString(3 /* response */); set => Accessor.SetString(3 /* response */, value); }
    public Vector EntOrigin
    { get => Accessor.GetVector(4 /* ent_origin */); set => Accessor.SetVector(4 /* ent_origin */, value); }
    public float PreDelay
    { get => Accessor.GetFloat(5 /* pre_delay */); set => Accessor.SetFloat(5 /* pre_delay */, value); }
    public int MixPriority
    { get => Accessor.GetInt32(6 /* mix_priority */); set => Accessor.SetInt32(6 /* mix_priority */, value); }
}