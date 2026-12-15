using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Spectre.Console;

namespace SwiftlyS2.Core.Natives;

internal class NativeBinding
{
    [ThreadStatic]
    private static byte t_mainThreadState; // 0 = unknown, 1 = main thread, 2 = non-main thread

    public static bool IsMainThread {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get {
            var state = t_mainThreadState;
            return state != 0 ? state == 1 : ResolveMainThreadState();
        }
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static bool ResolveMainThreadState()
    {
        var isMain = NativeCore.IsMainThread();
        t_mainThreadState = isMain ? (byte)1 : (byte)2;
        return isMain;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void ThrowIfNonMainThread()
    {
        if (!IsMainThread)
        {
            ThrowNonMainThreadException();
        }
    }

    [DoesNotReturn]
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void ThrowNonMainThreadException()
    {
        throw new InvalidOperationException("This method can only be called from the main thread.");
    }

    public static void BindNatives( IntPtr nativeTable, int nativeTableSize )
    {
        t_mainThreadState = 1;
        var currentClassname = "";
        var currentFunctionName = "";

        unsafe
        {
            try
            {
                var pNativeTables = (NativeFunction*)nativeTable;

                for (var i = 0; i < nativeTableSize; i++)
                {
                    var name = Marshal.PtrToStringUTF8(pNativeTables[i].Name)!;

                    var names = name.Split('.');
                    var className = names[0];
                    var funcName = names[1];

                    currentClassname = className;
                    currentFunctionName = funcName;

                    var nativeNameSpace = "SwiftlyS2.Core.Natives.Native" + className;

                    var nativeClass = Type.GetType(nativeNameSpace);
                    if(nativeClass == null)
                    {
                        Console.WriteLine($"Failed to bind native function {funcName} in class {className}. Class not found.");
                        continue;
                    }

                    var nativeStaticField = nativeClass.GetField("_" + funcName,
                        BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);

                    if(nativeStaticField == null)
                    {
                        Console.WriteLine($"Failed to bind native function {funcName} in class {className}. Field not found.");
                        continue;
                    }

                    nativeStaticField.SetValue(null, pNativeTables[i].Function);
                }
            }
            catch (Exception e)
            {
                Console.WriteLine($"Failed to bind native function {currentFunctionName} in class {currentClassname}.");
                AnsiConsole.WriteException(e);
            }
        }
    }
}
