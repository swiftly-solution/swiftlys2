using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CUserMessageShowMenuImpl : NetMessage<CUserMessageShowMenu>, CUserMessageShowMenu
{
    public CUserMessageShowMenuImpl(nint handle, bool isManuallyAllocated) : base(handle, isManuallyAllocated)
    {
    }

    public uint Validslots
    { get => Accessor.GetUInt32(1 /* validslots */); set => Accessor.SetUInt32(1 /* validslots */, value); }
    public uint Displaytime
    { get => Accessor.GetUInt32(2 /* displaytime */); set => Accessor.SetUInt32(2 /* displaytime */, value); }
    public bool Needmore
    { get => Accessor.GetBool(3 /* needmore */); set => Accessor.SetBool(3 /* needmore */, value); }
    public string Menustring
    { get => Accessor.GetString(4 /* menustring */); set => Accessor.SetString(4 /* menustring */, value); }
}