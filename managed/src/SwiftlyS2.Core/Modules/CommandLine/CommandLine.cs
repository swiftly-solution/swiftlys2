using SwiftlyS2.Core.Natives;
using SwiftlyS2.Shared.CommandLine;

namespace SwiftlyS2.Core.CommandLine;

internal sealed class CommandLineService : ICommandLine
{
    private readonly Lazy<string> _commandLine = new(NativeCommandLine.GetCommandLine);
    private readonly Lazy<int> _parameterCount = new(NativeCommandLine.GetParameterCount);

    public int ParameterCount => _parameterCount.Value;

    public string CommandLine => _commandLine.Value;

    public bool HasParameters => ParameterCount > 0;

    public float GetParameterFloat( string paramName, float defaultValue = 0 )
    {
        ArgumentNullException.ThrowIfNull(paramName);
        return NativeCommandLine.GetParameterValueFloat(paramName, defaultValue);
    }

    public int GetParameterInt( string paramName, int defaultValue = 0 )
    {
        ArgumentNullException.ThrowIfNull(paramName);
        return NativeCommandLine.GetParameterValueInt(paramName, defaultValue);
    }

    public string GetParameterString( string paramName, string defaultValue = "" )
    {
        ArgumentNullException.ThrowIfNull(paramName);
        ArgumentNullException.ThrowIfNull(defaultValue);
        return NativeCommandLine.GetParameterValueString(paramName, defaultValue);
    }

    public bool HasParameter( string paramName )
    {
        ArgumentNullException.ThrowIfNull(paramName);
        return NativeCommandLine.HasParameter(paramName);
    }
}
