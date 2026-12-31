using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CUserMessage_UserSentBugBugImpl : TypedProtobuf<CUserMessage_UserSentBugBug>, CUserMessage_UserSentBugBug
{
    public CUserMessage_UserSentBugBugImpl(nint handle, bool isManuallyAllocated) : base(handle)
    {
    }

    public string CommandLine
    { get => Accessor.GetString(1 /* command_line */); set => Accessor.SetString(1 /* command_line */, value); }
    public string AutoexecCfg
    { get => Accessor.GetString(2 /* autoexec_cfg */); set => Accessor.SetString(2 /* autoexec_cfg */, value); }
    private CMsgSource2SystemSpecsImpl? _SystemSpecs;
    public CMsgSource2SystemSpecs SystemSpecs
    { get { var instance = _SystemSpecs ??= new CMsgSource2SystemSpecsImpl(0, false); instance.DangerouslySetAddress(NativeNetMessages.GetNestedMessage(Address, 3 /* system_specs */)); return instance; } }
    public uint BuildId
    { get => Accessor.GetUInt32(4 /* build_id */); set => Accessor.SetUInt32(4 /* build_id */, value); }
    public int Osversion
    { get => Accessor.GetInt32(5 /* osversion */); set => Accessor.SetInt32(5 /* osversion */, value); }
    public string CommandLogs
    { get => Accessor.GetString(6 /* command_logs */); set => Accessor.SetString(6 /* command_logs */, value); }
    public int BugbugNo
    { get => Accessor.GetInt32(7 /* bugbug_no */); set => Accessor.SetInt32(7 /* bugbug_no */, value); }
}