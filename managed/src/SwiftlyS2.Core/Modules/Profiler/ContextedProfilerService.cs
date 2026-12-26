using System.Runtime.CompilerServices;
using SwiftlyS2.Core.Misc;
using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.Services;
using SwiftlyS2.Shared.Profiler;

namespace SwiftlyS2.Core.Profiler;

internal sealed class ContextedProfilerService : IContextedProfilerService
{
    private static readonly bool _Enabled = GlobalState.ProfilerLevel >= 0;

    private string _Name { get; init; }

    public ContextedProfilerService( CoreContext context )
    {
        _Name = context.Name;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void StartRecording( string name )
    {
        if (!_Enabled) return;
        NativeTracer.CustomBegin(name, _Name);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void StopRecording( string name )
    {
        if (!_Enabled) return;
        NativeTracer.CustomEnd(name);
    }
}
