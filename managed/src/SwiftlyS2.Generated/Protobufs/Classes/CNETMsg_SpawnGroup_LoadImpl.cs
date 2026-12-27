using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.NetMessages;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.ProtobufDefinitions;

internal class CNETMsg_SpawnGroup_LoadImpl : NetMessage<CNETMsg_SpawnGroup_Load>, CNETMsg_SpawnGroup_Load
{
    public CNETMsg_SpawnGroup_LoadImpl(nint handle, bool isManuallyAllocated) : base(handle, isManuallyAllocated)
    {
    }

    public string Worldname
    { get => Accessor.GetString(1 /* worldname */); set => Accessor.SetString(1 /* worldname */, value); }
    public string Entitylumpname
    { get => Accessor.GetString(2 /* entitylumpname */); set => Accessor.SetString(2 /* entitylumpname */, value); }
    public string Entityfiltername
    { get => Accessor.GetString(3 /* entityfiltername */); set => Accessor.SetString(3 /* entityfiltername */, value); }
    public uint Spawngrouphandle
    { get => Accessor.GetUInt32(4 /* spawngrouphandle */); set => Accessor.SetUInt32(4 /* spawngrouphandle */, value); }
    public uint Spawngroupownerhandle
    { get => Accessor.GetUInt32(5 /* spawngroupownerhandle */); set => Accessor.SetUInt32(5 /* spawngroupownerhandle */, value); }
    public Vector WorldOffsetPos
    { get => Accessor.GetVector(6 /* world_offset_pos */); set => Accessor.SetVector(6 /* world_offset_pos */, value); }
    public QAngle WorldOffsetAngle
    { get => Accessor.GetQAngle(7 /* world_offset_angle */); set => Accessor.SetQAngle(7 /* world_offset_angle */, value); }
    public byte[] Spawngroupmanifest
    { get => Accessor.GetBytes(8 /* spawngroupmanifest */); set => Accessor.SetBytes(8 /* spawngroupmanifest */, value); }
    public uint Flags
    { get => Accessor.GetUInt32(9 /* flags */); set => Accessor.SetUInt32(9 /* flags */, value); }
    public int Tickcount
    { get => Accessor.GetInt32(10 /* tickcount */); set => Accessor.SetInt32(10 /* tickcount */, value); }
    public bool Manifestincomplete
    { get => Accessor.GetBool(11 /* manifestincomplete */); set => Accessor.SetBool(11 /* manifestincomplete */, value); }
    public string Localnamefixup
    { get => Accessor.GetString(12 /* localnamefixup */); set => Accessor.SetString(12 /* localnamefixup */, value); }
    public string Parentnamefixup
    { get => Accessor.GetString(13 /* parentnamefixup */); set => Accessor.SetString(13 /* parentnamefixup */, value); }
    public int Manifestloadpriority
    { get => Accessor.GetInt32(14 /* manifestloadpriority */); set => Accessor.SetInt32(14 /* manifestloadpriority */, value); }
    public uint Worldgroupid
    { get => Accessor.GetUInt32(15 /* worldgroupid */); set => Accessor.SetUInt32(15 /* worldgroupid */, value); }
    public uint Creationsequence
    { get => Accessor.GetUInt32(16 /* creationsequence */); set => Accessor.SetUInt32(16 /* creationsequence */, value); }
    public string Savegamefilename
    { get => Accessor.GetString(17 /* savegamefilename */); set => Accessor.SetString(17 /* savegamefilename */, value); }
    public uint Spawngroupparenthandle
    { get => Accessor.GetUInt32(18 /* spawngroupparenthandle */); set => Accessor.SetUInt32(18 /* spawngroupparenthandle */, value); }
    public bool Leveltransition
    { get => Accessor.GetBool(19 /* leveltransition */); set => Accessor.SetBool(19 /* leveltransition */, value); }
    public string Worldgroupname
    { get => Accessor.GetString(20 /* worldgroupname */); set => Accessor.SetString(20 /* worldgroupname */, value); }
}