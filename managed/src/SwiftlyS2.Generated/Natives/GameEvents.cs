#pragma warning disable CS0649
#pragma warning disable CS0169

using System.Buffers;
using System.Text;
using System.Threading;
using SwiftlyS2.Shared.Natives;

namespace SwiftlyS2.Core.Natives;

internal static class NativeGameEvents
{

    private unsafe static delegate* unmanaged<nint, uint, int, nint, byte> _GetValue;

    public unsafe static bool GetValue(nint _event, uint key, int kind, nint value)
    {
        var ret = _GetValue(_event, key, kind, value);
        return ret == 1;
    }

    private unsafe static delegate* unmanaged<nint, uint, int, nint, byte> _SetValue;

    public unsafe static bool SetValue(nint _event, uint key, int kind, nint value)
    {
        var ret = _SetValue(_event, key, kind, value);
        return ret == 1;
    }

    private unsafe static delegate* unmanaged<int*, nint, uint, byte*> _GetString;

    public unsafe static string GetString(nint _event, uint key)
    {
        var length = 0;
        var returnedPtr = _GetString(&length, _event, key);
        var outString = StringAlloc.CreateCSharpString((nint)returnedPtr, length);
        NativeAllocator.Free((nint)returnedPtr);
        return outString;
    }

    private unsafe static delegate* unmanaged<nint, uint, byte*, void> _SetString;

    public unsafe static void SetString(nint _event, uint key, string value)
    {
        using var valueStr = new ScopedCString(value);
        fixed (byte* valueBufferPtr = valueStr)
        {
            _SetString(_event, key, valueBufferPtr);
        }
    }

    private unsafe static delegate* unmanaged<uint, byte*, void> _RegisterKeyName;

    public unsafe static void RegisterKeyName(uint hash, string keyName)
    {
        using var keyNameStr = new ScopedCString(keyName);
        fixed (byte* keyNameBufferPtr = keyNameStr)
        {
            _RegisterKeyName(hash, keyNameBufferPtr);
        }
    }

    internal unsafe static bool TryRegisterKeyName(uint hash, string keyName)
    {
        if (_RegisterKeyName == null)
        {
            return false;
        }

        RegisterKeyName(hash, keyName);
        return true;
    }

    private unsafe static delegate* unmanaged<nint, byte> _IsReliable;

    public unsafe static bool IsReliable(nint _event)
    {
        var ret = _IsReliable(_event);
        return ret == 1;
    }

    private unsafe static delegate* unmanaged<nint, byte> _IsLocal;

    public unsafe static bool IsLocal(nint _event)
    {
        var ret = _IsLocal(_event);
        return ret == 1;
    }

    private unsafe static delegate* unmanaged<byte*, void> _RegisterListener;

    public unsafe static void RegisterListener(string eventName)
    {
        using var eventNameStr = new ScopedCString(eventName);
        fixed (byte* eventNameBufferPtr = eventNameStr)
        {
            _RegisterListener(eventNameBufferPtr);
        }
    }

    private unsafe static delegate* unmanaged<byte*, void> _UnregisterListener;

    public unsafe static void UnregisterListener(string eventName)
    {
        using var eventNameStr = new ScopedCString(eventName);
        fixed (byte* eventNameBufferPtr = eventNameStr)
        {
            _UnregisterListener(eventNameBufferPtr);
        }
    }

    private unsafe static delegate* unmanaged<uint, uint, void> _SetEventHookMask;

    public unsafe static void SetEventHookMask(uint hash, uint mask)
    {
        _SetEventHookMask(hash, mask);
    }

    private unsafe static delegate* unmanaged<nint, void> _SetListenerPreHandler;

    /// <summary>
    /// the callback should receive the following: uint32 eventNameHash, IntPtr gameEvent, bool* dontBroadcast, return HookResult int
    /// </summary>
    public unsafe static void SetListenerPreHandler(nint callback)
    {
        _SetListenerPreHandler(callback);
    }

    private unsafe static delegate* unmanaged<nint, void> _SetListenerPostHandler;

    /// <summary>
    /// the callback should receive the following: uint32 eventNameHash, IntPtr gameEvent, bool* dontBroadcast, return HookResult int
    /// </summary>
    public unsafe static void SetListenerPostHandler(nint callback)
    {
        _SetListenerPostHandler(callback);
    }

    private unsafe static delegate* unmanaged<byte*, nint> _CreateEvent;

    public unsafe static nint CreateEvent(string eventName)
    {
        using var eventNameStr = new ScopedCString(eventName);
        fixed (byte* eventNameBufferPtr = eventNameStr)
        {
            var ret = _CreateEvent(eventNameBufferPtr);
            return ret;
        }
    }

    private unsafe static delegate* unmanaged<nint, void> _FreeEvent;

    public unsafe static void FreeEvent(nint _event)
    {
        _FreeEvent(_event);
    }

    private unsafe static delegate* unmanaged<nint, byte, void> _FireEvent;

    public unsafe static void FireEvent(nint _event, bool dontBroadcast)
    {
        NativeBinding.ThrowIfNonMainThread();
        _FireEvent(_event, dontBroadcast ? (byte)1 : (byte)0);
    }

    private unsafe static delegate* unmanaged<nint, int, void> _FireEventToClient;

    public unsafe static void FireEventToClient(nint _event, int playerid)
    {
        NativeBinding.ThrowIfNonMainThread();
        _FireEventToClient(_event, playerid);
    }

    private unsafe static delegate* unmanaged<nint, ulong, void> _FireEventToClients;

    public unsafe static void FireEventToClients(nint _event, ulong playerMask)
    {
        NativeBinding.ThrowIfNonMainThread();
        _FireEventToClients(_event, playerMask);
    }

    private unsafe static delegate* unmanaged<int, byte*, byte> _IsPlayerListeningToEventName;

    public unsafe static bool IsPlayerListeningToEventName(int playerid, string eventName)
    {
        using var eventNameStr = new ScopedCString(eventName);
        fixed (byte* eventNameBufferPtr = eventNameStr)
        {
            var ret = _IsPlayerListeningToEventName(playerid, eventNameBufferPtr);
            return ret == 1;
        }
    }
}