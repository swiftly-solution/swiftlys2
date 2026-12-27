using System.Runtime.InteropServices;

namespace SwiftlyS2.Core.Misc;

internal static class RuntimeInfo
{
    public static bool IsWindows = RuntimeInformation.IsOSPlatform(OSPlatform.Windows);
    public static OSPlatform Platform = IsWindows ? OSPlatform.Windows : OSPlatform.Linux;
}
