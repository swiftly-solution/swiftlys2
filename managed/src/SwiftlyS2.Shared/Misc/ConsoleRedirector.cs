using System.Text;
using SwiftlyS2.Core.Natives;

namespace SwiftlyS2.Shared.Misc;

internal class ConsoleRedirector : TextWriter
{
    private readonly TextWriter originalOut;
    private readonly Lock writeLock = new();
    [ThreadStatic]
    private static bool isRedirecting;
    private volatile bool closed;

    public ConsoleRedirector()
    {
        originalOut = Console.Out;
    }

    public override Encoding Encoding => originalOut.Encoding;

    public void CloseRedirector()
    {
        lock (writeLock)
        {
            closed = true;
        }
    }

    public override void WriteLine( string? value )
    {
        if (isRedirecting || closed)
            return;

        var v = value ?? "(null)";
        if (!v.EndsWith('\n'))
        {
            v += "\n";
        }

        WriteCore(v);
    }

    public override void Write( string? value )
    {
        if (isRedirecting || closed)
            return;

        WriteCore(value ?? "(null)");
    }

    private void WriteCore( string v )
    {
        lock (writeLock)
        {
            if (closed)
                return;

            isRedirecting = true;
            try
            {
                if (v.Length > 512) // maximum console output length per message
                {
                    var offset = 0;
                    while (offset < v.Length)
                    {
                        var len = Math.Min(512, v.Length - offset);
                        if (offset + len < v.Length && len > 1 && char.IsHighSurrogate(v[offset + len - 1]))
                        {
                            len--;
                        }

                        NativeEngineHelpers.SendMessageToConsole(v.Substring(offset, len));
                        offset += len;
                    }
                }
                else
                {
                    NativeEngineHelpers.SendMessageToConsole(v);
                }
            }
            finally
            {
                isRedirecting = false;
            }
        }
    }
}
