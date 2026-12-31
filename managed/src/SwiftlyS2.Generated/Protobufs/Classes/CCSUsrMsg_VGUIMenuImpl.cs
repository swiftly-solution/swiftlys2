using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CCSUsrMsg_VGUIMenuImpl : NetMessage<CCSUsrMsg_VGUIMenu>, CCSUsrMsg_VGUIMenu
{
    public CCSUsrMsg_VGUIMenuImpl(nint handle, bool isManuallyAllocated) : base(handle, isManuallyAllocated)
    {
    }

    public string Name
    { get => Accessor.GetString(1 /* name */); set => Accessor.SetString(1 /* name */, value); }
    public bool Show
    { get => Accessor.GetBool(2 /* show */); set => Accessor.SetBool(2 /* show */, value); }
    private IProtobufRepeatedFieldSubMessageType<CCSUsrMsg_VGUIMenu_Keys>? _Keys;
    public IProtobufRepeatedFieldSubMessageType<CCSUsrMsg_VGUIMenu_Keys> Keys
    { get => _Keys ??= new ProtobufRepeatedFieldSubMessageType<CCSUsrMsg_VGUIMenu_Keys>(Accessor, 3 /* keys */); }
}