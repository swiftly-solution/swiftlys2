#pragma warning disable CS0649
#pragma warning disable CS0169

using System.Buffers;
using System.Text;
using System.Threading;
using SwiftlyS2.Shared.Natives;

namespace SwiftlyS2.Core.Natives;

internal static class NativeNetMessages
{

    private unsafe static delegate* unmanaged<int, nint> _AllocateNetMessageByID;

    public unsafe static nint AllocateNetMessageByID(int msgid)
    {
        var ret = _AllocateNetMessageByID(msgid);
        return ret;
    }

    private unsafe static delegate* unmanaged<nint, void> _DeallocateNetMessage;

    public unsafe static void DeallocateNetMessage(nint netmsg)
    {
        _DeallocateNetMessage(netmsg);
    }

    private unsafe static delegate* unmanaged<nint, byte*, int> _FindFieldIndexByName;

    /// <summary>
    /// returns the protobuf field number for the name, -1 if unknown; every other field native takes that number
    /// </summary>
    public unsafe static int FindFieldIndexByName(nint netmsg, string fieldName)
    {
        using var fieldNameStr = new ScopedCString(fieldName);
        fixed (byte* fieldNameBufferPtr = fieldNameStr)
        {
            var ret = _FindFieldIndexByName(netmsg, fieldNameBufferPtr);
            return ret;
        }
    }

    private unsafe static delegate* unmanaged<nint, int, byte> _HasField;

    public unsafe static bool HasField(nint netmsg, int fieldNumber)
    {
        var ret = _HasField(netmsg, fieldNumber);
        return ret == 1;
    }

    private unsafe static delegate* unmanaged<nint, int, int, int, nint, byte> _GetValue;

    public unsafe static bool GetValue(nint netmsg, int fieldNumber, int index, int kind, nint value)
    {
        var ret = _GetValue(netmsg, fieldNumber, index, kind, value);
        return ret == 1;
    }

    private unsafe static delegate* unmanaged<nint, int, int, int, nint, byte> _SetValue;

    public unsafe static bool SetValue(nint netmsg, int fieldNumber, int index, int kind, nint value)
    {
        var ret = _SetValue(netmsg, fieldNumber, index, kind, value);
        return ret == 1;
    }

    private unsafe static delegate* unmanaged<nint, int, int, nint, byte> _AddValue;

    public unsafe static bool AddValue(nint netmsg, int fieldNumber, int kind, nint value)
    {
        var ret = _AddValue(netmsg, fieldNumber, kind, value);
        return ret == 1;
    }

    private unsafe static delegate* unmanaged<int*, nint, int, int, byte*> _GetString;

    public unsafe static string GetString(nint netmsg, int fieldNumber, int index)
    {
        var length = 0;
        var returnedPtr = _GetString(&length, netmsg, fieldNumber, index);
        var outString = StringAlloc.CreateCSharpString((nint)returnedPtr, length);
        NativeAllocator.Free((nint)returnedPtr);
        return outString;
    }

    private unsafe static delegate* unmanaged<nint, int, int, byte*, void> _SetString;

    public unsafe static void SetString(nint netmsg, int fieldNumber, int index, string value)
    {
        using var valueStr = new ScopedCString(value);
        fixed (byte* valueBufferPtr = valueStr)
        {
            _SetString(netmsg, fieldNumber, index, valueBufferPtr);
        }
    }

    private unsafe static delegate* unmanaged<nint, int, byte*, void> _AddString;

    public unsafe static void AddString(nint netmsg, int fieldNumber, string value)
    {
        using var valueStr = new ScopedCString(value);
        fixed (byte* valueBufferPtr = valueStr)
        {
            _AddString(netmsg, fieldNumber, valueBufferPtr);
        }
    }

    private unsafe static delegate* unmanaged<byte*, nint, int, int, int> _GetBytes;

    public unsafe static byte[] GetBytes(nint netmsg, int fieldNumber, int index)
    {
        var ret = _GetBytes(null, netmsg, fieldNumber, index);
        var pool = ArrayPool<byte>.Shared;
        var retBuffer = pool.Rent(ret + 1);
        fixed (byte* retBufferPtr = retBuffer)
        {
            ret = _GetBytes(retBufferPtr, netmsg, fieldNumber, index);
            var retBytes = new byte[ret];
            for (int i = 0; i < ret; i++) retBytes[i] = retBufferPtr[i];
            pool.Return(retBuffer);
            return retBytes;
        }
    }

    private unsafe static delegate* unmanaged<nint, int, nint, int, int, int> _GetBytesFast;

    public unsafe static int GetBytesFast(nint outBuffer, int capacity, nint netmsg, int fieldNumber, int index)
    {
        var ret = _GetBytesFast(outBuffer, capacity, netmsg, fieldNumber, index);
        return ret;
    }

    private unsafe static delegate* unmanaged<nint, int, int, byte*, int, void> _SetBytes;

    public unsafe static void SetBytes(nint netmsg, int fieldNumber, int index, byte[] value)
    {
        var valueLength = value.Length;
        fixed (byte* valueBufferPtr = value)
        {
            _SetBytes(netmsg, fieldNumber, index, valueBufferPtr, valueLength);
        }
    }

    private unsafe static delegate* unmanaged<nint, int, byte*, int, void> _AddBytes;

    public unsafe static void AddBytes(nint netmsg, int fieldNumber, byte[] value)
    {
        var valueLength = value.Length;
        fixed (byte* valueBufferPtr = value)
        {
            _AddBytes(netmsg, fieldNumber, valueBufferPtr, valueLength);
        }
    }

    private unsafe static delegate* unmanaged<nint, int, nint> _GetNestedMessage;

    public unsafe static nint GetNestedMessage(nint netmsg, int fieldNumber)
    {
        var ret = _GetNestedMessage(netmsg, fieldNumber);
        return ret;
    }

    private unsafe static delegate* unmanaged<nint, int, int, nint> _GetRepeatedNestedMessage;

    public unsafe static nint GetRepeatedNestedMessage(nint netmsg, int fieldNumber, int index)
    {
        var ret = _GetRepeatedNestedMessage(netmsg, fieldNumber, index);
        return ret;
    }

    private unsafe static delegate* unmanaged<nint, int, nint> _AddNestedMessage;

    public unsafe static nint AddNestedMessage(nint netmsg, int fieldNumber)
    {
        var ret = _AddNestedMessage(netmsg, fieldNumber);
        return ret;
    }

    private unsafe static delegate* unmanaged<nint, int, int> _GetRepeatedFieldSize;

    public unsafe static int GetRepeatedFieldSize(nint netmsg, int fieldNumber)
    {
        var ret = _GetRepeatedFieldSize(netmsg, fieldNumber);
        return ret;
    }

    private unsafe static delegate* unmanaged<nint, int, void> _ClearRepeatedField;

    public unsafe static void ClearRepeatedField(nint netmsg, int fieldNumber)
    {
        _ClearRepeatedField(netmsg, fieldNumber);
    }

    private unsafe static delegate* unmanaged<nint, void> _Clear;

    public unsafe static void Clear(nint netmsg)
    {
        _Clear(netmsg);
    }

    private unsafe static delegate* unmanaged<nint, int, ulong, void> _SendMessageToPlayers;

    /// <summary>
    /// each bit in player_mask represents a playerid
    /// </summary>
    public unsafe static void SendMessageToPlayers(nint netmsg, int msgid, ulong playermask)
    {
        NativeBinding.ThrowIfNonMainThread();
        _SendMessageToPlayers(netmsg, msgid, playermask);
    }

    private unsafe static delegate* unmanaged<int, int, void> _RegisterMessageHook;

    /// <summary>
    /// hookType: 0 = server, 1 = client, 2 = server internal, only registered messages are sent to the hooks
    /// </summary>
    public unsafe static void RegisterMessageHook(int hookType, int messageid)
    {
        _RegisterMessageHook(hookType, messageid);
    }

    private unsafe static delegate* unmanaged<int, int, void> _UnregisterMessageHook;

    public unsafe static void UnregisterMessageHook(int hookType, int messageid)
    {
        _UnregisterMessageHook(hookType, messageid);
    }

    private unsafe static delegate* unmanaged<nint, void> _SetNetMessageServerHook;

    /// <summary>
    /// the callback should receive the following: uint64* playermask_ptr, int netmessage_id, void* netmsg, return HookResult int
    /// </summary>
    public unsafe static void SetNetMessageServerHook(nint callback)
    {
        _SetNetMessageServerHook(callback);
    }

    private unsafe static delegate* unmanaged<nint, void> _SetNetMessageClientHook;

    /// <summary>
    /// the callback should receive the following: int32 playerid, int netmessage_id, void* netmsg, return HookResult int
    /// </summary>
    public unsafe static void SetNetMessageClientHook(nint callback)
    {
        _SetNetMessageClientHook(callback);
    }

    private unsafe static delegate* unmanaged<nint, void> _SetNetMessageServerHookInternal;

    /// <summary>
    /// callback should receive the following: int32 playerid, int netmessage_id, void* netmsg, return HookResult int
    /// </summary>
    public unsafe static void SetNetMessageServerHookInternal(nint callback)
    {
        _SetNetMessageServerHookInternal(callback);
    }
}