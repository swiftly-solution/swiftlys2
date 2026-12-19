using System.Runtime.CompilerServices;
using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.Natives.NativeObjects;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.NetMessages;

namespace SwiftlyS2.Core.NetMessages;

internal enum ProtobufValueKind
{
    Int32,
    Int64,
    UInt32,
    UInt64,
    Bool,
    Float,
    Double,
    Vector2D,
    Vector,
    Color,
    QAngle
}

internal class ProtobufAccessor : NativeHandle, IProtobufAccessor
{
    private const int NotRepeated = -1;

    public ProtobufAccessor( nint handle ) : base(handle)
    {
    }

    public bool HasField( int fieldNumber ) => NativeNetMessages.HasField(Address, fieldNumber);

    public bool GetBool( int fieldNumber ) => Read<bool>(fieldNumber, NotRepeated, ProtobufValueKind.Bool);
    public bool GetRepeatedBool( int fieldNumber, int index ) => Read<bool>(fieldNumber, index, ProtobufValueKind.Bool);
    public void SetBool( int fieldNumber, bool value ) => Write(fieldNumber, NotRepeated, ProtobufValueKind.Bool, value);
    public void SetRepeatedBool( int fieldNumber, int index, bool value ) => Write(fieldNumber, index, ProtobufValueKind.Bool, value);
    public void AddBool( int fieldNumber, bool value ) => Append(fieldNumber, ProtobufValueKind.Bool, value);

    public int GetInt32( int fieldNumber ) => Read<int>(fieldNumber, NotRepeated, ProtobufValueKind.Int32);
    public int GetRepeatedInt32( int fieldNumber, int index ) => Read<int>(fieldNumber, index, ProtobufValueKind.Int32);
    public void SetInt32( int fieldNumber, int value ) => Write(fieldNumber, NotRepeated, ProtobufValueKind.Int32, value);
    public void SetRepeatedInt32( int fieldNumber, int index, int value ) => Write(fieldNumber, index, ProtobufValueKind.Int32, value);
    public void AddInt32( int fieldNumber, int value ) => Append(fieldNumber, ProtobufValueKind.Int32, value);

    public uint GetUInt32( int fieldNumber ) => Read<uint>(fieldNumber, NotRepeated, ProtobufValueKind.UInt32);
    public uint GetRepeatedUInt32( int fieldNumber, int index ) => Read<uint>(fieldNumber, index, ProtobufValueKind.UInt32);
    public void SetUInt32( int fieldNumber, uint value ) => Write(fieldNumber, NotRepeated, ProtobufValueKind.UInt32, value);
    public void SetRepeatedUInt32( int fieldNumber, int index, uint value ) => Write(fieldNumber, index, ProtobufValueKind.UInt32, value);
    public void AddUInt32( int fieldNumber, uint value ) => Append(fieldNumber, ProtobufValueKind.UInt32, value);

    public long GetInt64( int fieldNumber ) => Read<long>(fieldNumber, NotRepeated, ProtobufValueKind.Int64);
    public long GetRepeatedInt64( int fieldNumber, int index ) => Read<long>(fieldNumber, index, ProtobufValueKind.Int64);
    public void SetInt64( int fieldNumber, long value ) => Write(fieldNumber, NotRepeated, ProtobufValueKind.Int64, value);
    public void SetRepeatedInt64( int fieldNumber, int index, long value ) => Write(fieldNumber, index, ProtobufValueKind.Int64, value);
    public void AddInt64( int fieldNumber, long value ) => Append(fieldNumber, ProtobufValueKind.Int64, value);

    public ulong GetUInt64( int fieldNumber ) => Read<ulong>(fieldNumber, NotRepeated, ProtobufValueKind.UInt64);
    public ulong GetRepeatedUInt64( int fieldNumber, int index ) => Read<ulong>(fieldNumber, index, ProtobufValueKind.UInt64);
    public void SetUInt64( int fieldNumber, ulong value ) => Write(fieldNumber, NotRepeated, ProtobufValueKind.UInt64, value);
    public void SetRepeatedUInt64( int fieldNumber, int index, ulong value ) => Write(fieldNumber, index, ProtobufValueKind.UInt64, value);
    public void AddUInt64( int fieldNumber, ulong value ) => Append(fieldNumber, ProtobufValueKind.UInt64, value);

    public float GetFloat( int fieldNumber ) => Read<float>(fieldNumber, NotRepeated, ProtobufValueKind.Float);
    public float GetRepeatedFloat( int fieldNumber, int index ) => Read<float>(fieldNumber, index, ProtobufValueKind.Float);
    public void SetFloat( int fieldNumber, float value ) => Write(fieldNumber, NotRepeated, ProtobufValueKind.Float, value);
    public void SetRepeatedFloat( int fieldNumber, int index, float value ) => Write(fieldNumber, index, ProtobufValueKind.Float, value);
    public void AddFloat( int fieldNumber, float value ) => Append(fieldNumber, ProtobufValueKind.Float, value);

    public double GetDouble( int fieldNumber ) => Read<double>(fieldNumber, NotRepeated, ProtobufValueKind.Double);
    public double GetRepeatedDouble( int fieldNumber, int index ) => Read<double>(fieldNumber, index, ProtobufValueKind.Double);
    public void SetDouble( int fieldNumber, double value ) => Write(fieldNumber, NotRepeated, ProtobufValueKind.Double, value);
    public void SetRepeatedDouble( int fieldNumber, int index, double value ) => Write(fieldNumber, index, ProtobufValueKind.Double, value);
    public void AddDouble( int fieldNumber, double value ) => Append(fieldNumber, ProtobufValueKind.Double, value);

    public Vector2D GetVector2D( int fieldNumber ) => Read<Vector2D>(fieldNumber, NotRepeated, ProtobufValueKind.Vector2D);
    public Vector2D GetRepeatedVector2D( int fieldNumber, int index ) => Read<Vector2D>(fieldNumber, index, ProtobufValueKind.Vector2D);
    public void SetVector2D( int fieldNumber, Vector2D value ) => Write(fieldNumber, NotRepeated, ProtobufValueKind.Vector2D, value);
    public void SetRepeatedVector2D( int fieldNumber, int index, Vector2D value ) => Write(fieldNumber, index, ProtobufValueKind.Vector2D, value);
    public void AddVector2D( int fieldNumber, Vector2D value ) => Append(fieldNumber, ProtobufValueKind.Vector2D, value);

    public Vector GetVector( int fieldNumber ) => Read<Vector>(fieldNumber, NotRepeated, ProtobufValueKind.Vector);
    public Vector GetRepeatedVector( int fieldNumber, int index ) => Read<Vector>(fieldNumber, index, ProtobufValueKind.Vector);
    public void SetVector( int fieldNumber, Vector value ) => Write(fieldNumber, NotRepeated, ProtobufValueKind.Vector, value);
    public void SetRepeatedVector( int fieldNumber, int index, Vector value ) => Write(fieldNumber, index, ProtobufValueKind.Vector, value);
    public void AddVector( int fieldNumber, Vector value ) => Append(fieldNumber, ProtobufValueKind.Vector, value);

    public Color GetColor( int fieldNumber ) => Read<Color>(fieldNumber, NotRepeated, ProtobufValueKind.Color);
    public Color GetRepeatedColor( int fieldNumber, int index ) => Read<Color>(fieldNumber, index, ProtobufValueKind.Color);
    public void SetColor( int fieldNumber, Color value ) => Write(fieldNumber, NotRepeated, ProtobufValueKind.Color, value);
    public void SetRepeatedColor( int fieldNumber, int index, Color value ) => Write(fieldNumber, index, ProtobufValueKind.Color, value);
    public void AddColor( int fieldNumber, Color value ) => Append(fieldNumber, ProtobufValueKind.Color, value);

    public QAngle GetQAngle( int fieldNumber ) => Read<QAngle>(fieldNumber, NotRepeated, ProtobufValueKind.QAngle);
    public QAngle GetRepeatedQAngle( int fieldNumber, int index ) => Read<QAngle>(fieldNumber, index, ProtobufValueKind.QAngle);
    public void SetQAngle( int fieldNumber, QAngle value ) => Write(fieldNumber, NotRepeated, ProtobufValueKind.QAngle, value);
    public void SetRepeatedQAngle( int fieldNumber, int index, QAngle value ) => Write(fieldNumber, index, ProtobufValueKind.QAngle, value);
    public void AddQAngle( int fieldNumber, QAngle value ) => Append(fieldNumber, ProtobufValueKind.QAngle, value);

    public string GetString( int fieldNumber ) => NativeNetMessages.GetString(Address, fieldNumber, NotRepeated);
    public string GetRepeatedString( int fieldNumber, int index ) => NativeNetMessages.GetString(Address, fieldNumber, index);
    public void SetString( int fieldNumber, string value ) => NativeNetMessages.SetString(Address, fieldNumber, NotRepeated, value);
    public void SetRepeatedString( int fieldNumber, int index, string value ) => NativeNetMessages.SetString(Address, fieldNumber, index, value);
    public void AddString( int fieldNumber, string value ) => NativeNetMessages.AddString(Address, fieldNumber, value);

    public byte[] GetBytes( int fieldNumber ) => ReadBytes(fieldNumber, NotRepeated);
    public byte[] GetRepeatedBytes( int fieldNumber, int index ) => ReadBytes(fieldNumber, index);
    public void SetBytes( int fieldNumber, byte[] value ) => NativeNetMessages.SetBytes(Address, fieldNumber, NotRepeated, value);
    public void SetRepeatedBytes( int fieldNumber, int index, byte[] value ) => NativeNetMessages.SetBytes(Address, fieldNumber, index, value);
    public void AddBytes( int fieldNumber, byte[] value ) => NativeNetMessages.AddBytes(Address, fieldNumber, value);

    public unsafe nint GetNestedMessage( int fieldNumber ) => NativeNetMessages.GetNestedMessage(Address, fieldNumber);
    public unsafe nint GetRepeatedNestedMessage( int fieldNumber, int index ) => NativeNetMessages.GetRepeatedNestedMessage(Address, fieldNumber, index);
    public unsafe nint AddNestedMessage( int fieldNumber ) => NativeNetMessages.AddNestedMessage(Address, fieldNumber);

    public int GetRepeatedFieldSize( int fieldNumber ) => NativeNetMessages.GetRepeatedFieldSize(Address, fieldNumber);

    public void ClearRepeatedField( int fieldNumber ) => NativeNetMessages.ClearRepeatedField(Address, fieldNumber);

    public void Clear() => NativeNetMessages.Clear(Address);

    public T Get<T>( int fieldNumber ) => ReadAny<T>(fieldNumber, NotRepeated);

    public T GetRepeated<T>( int fieldNumber, int index ) => ReadAny<T>(fieldNumber, index);

    public void Set<T>( int fieldNumber, T value ) => WriteAny(fieldNumber, NotRepeated, value);

    public void SetRepeated<T>( int fieldNumber, int index, T value ) => WriteAny(fieldNumber, index, value);

    public void Add<T>( int fieldNumber, T value )
    {
        if (value is string text)
        {
            AddString(fieldNumber, text);
        }
        else if (value is byte[] bytes)
        {
            AddBytes(fieldNumber, bytes);
        }
        else
        {
            Append(fieldNumber, KindOf<T>(), value);
        }
    }

    public int FindFieldIndexByName( string fieldName ) => NativeNetMessages.FindFieldIndexByName(Address, fieldName);

    // string overloads: one extra native call to resolve the name; generated code passes the field number directly
    public bool HasField( string fieldName ) => HasField(FindFieldIndexByName(fieldName));
    public bool GetBool( string fieldName ) => GetBool(FindFieldIndexByName(fieldName));
    public bool GetRepeatedBool( string fieldName, int index ) => GetRepeatedBool(FindFieldIndexByName(fieldName), index);
    public void SetBool( string fieldName, bool value ) => SetBool(FindFieldIndexByName(fieldName), value);
    public void SetRepeatedBool( string fieldName, int index, bool value ) => SetRepeatedBool(FindFieldIndexByName(fieldName), index, value);
    public void AddBool( string fieldName, bool value ) => AddBool(FindFieldIndexByName(fieldName), value);
    public int GetInt32( string fieldName ) => GetInt32(FindFieldIndexByName(fieldName));
    public int GetRepeatedInt32( string fieldName, int index ) => GetRepeatedInt32(FindFieldIndexByName(fieldName), index);
    public void SetInt32( string fieldName, int value ) => SetInt32(FindFieldIndexByName(fieldName), value);
    public void SetRepeatedInt32( string fieldName, int index, int value ) => SetRepeatedInt32(FindFieldIndexByName(fieldName), index, value);
    public void AddInt32( string fieldName, int value ) => AddInt32(FindFieldIndexByName(fieldName), value);
    public uint GetUInt32( string fieldName ) => GetUInt32(FindFieldIndexByName(fieldName));
    public uint GetRepeatedUInt32( string fieldName, int index ) => GetRepeatedUInt32(FindFieldIndexByName(fieldName), index);
    public void SetUInt32( string fieldName, uint value ) => SetUInt32(FindFieldIndexByName(fieldName), value);
    public void SetRepeatedUInt32( string fieldName, int index, uint value ) => SetRepeatedUInt32(FindFieldIndexByName(fieldName), index, value);
    public void AddUInt32( string fieldName, uint value ) => AddUInt32(FindFieldIndexByName(fieldName), value);
    public long GetInt64( string fieldName ) => GetInt64(FindFieldIndexByName(fieldName));
    public long GetRepeatedInt64( string fieldName, int index ) => GetRepeatedInt64(FindFieldIndexByName(fieldName), index);
    public void SetInt64( string fieldName, long value ) => SetInt64(FindFieldIndexByName(fieldName), value);
    public void SetRepeatedInt64( string fieldName, int index, long value ) => SetRepeatedInt64(FindFieldIndexByName(fieldName), index, value);
    public void AddInt64( string fieldName, long value ) => AddInt64(FindFieldIndexByName(fieldName), value);
    public ulong GetUInt64( string fieldName ) => GetUInt64(FindFieldIndexByName(fieldName));
    public ulong GetRepeatedUInt64( string fieldName, int index ) => GetRepeatedUInt64(FindFieldIndexByName(fieldName), index);
    public void SetUInt64( string fieldName, ulong value ) => SetUInt64(FindFieldIndexByName(fieldName), value);
    public void SetRepeatedUInt64( string fieldName, int index, ulong value ) => SetRepeatedUInt64(FindFieldIndexByName(fieldName), index, value);
    public void AddUInt64( string fieldName, ulong value ) => AddUInt64(FindFieldIndexByName(fieldName), value);
    public float GetFloat( string fieldName ) => GetFloat(FindFieldIndexByName(fieldName));
    public float GetRepeatedFloat( string fieldName, int index ) => GetRepeatedFloat(FindFieldIndexByName(fieldName), index);
    public void SetFloat( string fieldName, float value ) => SetFloat(FindFieldIndexByName(fieldName), value);
    public void SetRepeatedFloat( string fieldName, int index, float value ) => SetRepeatedFloat(FindFieldIndexByName(fieldName), index, value);
    public void AddFloat( string fieldName, float value ) => AddFloat(FindFieldIndexByName(fieldName), value);
    public double GetDouble( string fieldName ) => GetDouble(FindFieldIndexByName(fieldName));
    public double GetRepeatedDouble( string fieldName, int index ) => GetRepeatedDouble(FindFieldIndexByName(fieldName), index);
    public void SetDouble( string fieldName, double value ) => SetDouble(FindFieldIndexByName(fieldName), value);
    public void SetRepeatedDouble( string fieldName, int index, double value ) => SetRepeatedDouble(FindFieldIndexByName(fieldName), index, value);
    public void AddDouble( string fieldName, double value ) => AddDouble(FindFieldIndexByName(fieldName), value);
    public Vector2D GetVector2D( string fieldName ) => GetVector2D(FindFieldIndexByName(fieldName));
    public Vector2D GetRepeatedVector2D( string fieldName, int index ) => GetRepeatedVector2D(FindFieldIndexByName(fieldName), index);
    public void SetVector2D( string fieldName, Vector2D value ) => SetVector2D(FindFieldIndexByName(fieldName), value);
    public void SetRepeatedVector2D( string fieldName, int index, Vector2D value ) => SetRepeatedVector2D(FindFieldIndexByName(fieldName), index, value);
    public void AddVector2D( string fieldName, Vector2D value ) => AddVector2D(FindFieldIndexByName(fieldName), value);
    public Vector GetVector( string fieldName ) => GetVector(FindFieldIndexByName(fieldName));
    public Vector GetRepeatedVector( string fieldName, int index ) => GetRepeatedVector(FindFieldIndexByName(fieldName), index);
    public void SetVector( string fieldName, Vector value ) => SetVector(FindFieldIndexByName(fieldName), value);
    public void SetRepeatedVector( string fieldName, int index, Vector value ) => SetRepeatedVector(FindFieldIndexByName(fieldName), index, value);
    public void AddVector( string fieldName, Vector value ) => AddVector(FindFieldIndexByName(fieldName), value);
    public Color GetColor( string fieldName ) => GetColor(FindFieldIndexByName(fieldName));
    public Color GetRepeatedColor( string fieldName, int index ) => GetRepeatedColor(FindFieldIndexByName(fieldName), index);
    public void SetColor( string fieldName, Color value ) => SetColor(FindFieldIndexByName(fieldName), value);
    public void SetRepeatedColor( string fieldName, int index, Color value ) => SetRepeatedColor(FindFieldIndexByName(fieldName), index, value);
    public void AddColor( string fieldName, Color value ) => AddColor(FindFieldIndexByName(fieldName), value);
    public QAngle GetQAngle( string fieldName ) => GetQAngle(FindFieldIndexByName(fieldName));
    public QAngle GetRepeatedQAngle( string fieldName, int index ) => GetRepeatedQAngle(FindFieldIndexByName(fieldName), index);
    public void SetQAngle( string fieldName, QAngle value ) => SetQAngle(FindFieldIndexByName(fieldName), value);
    public void SetRepeatedQAngle( string fieldName, int index, QAngle value ) => SetRepeatedQAngle(FindFieldIndexByName(fieldName), index, value);
    public void AddQAngle( string fieldName, QAngle value ) => AddQAngle(FindFieldIndexByName(fieldName), value);
    public string GetString( string fieldName ) => GetString(FindFieldIndexByName(fieldName));
    public string GetRepeatedString( string fieldName, int index ) => GetRepeatedString(FindFieldIndexByName(fieldName), index);
    public void SetString( string fieldName, string value ) => SetString(FindFieldIndexByName(fieldName), value);
    public void SetRepeatedString( string fieldName, int index, string value ) => SetRepeatedString(FindFieldIndexByName(fieldName), index, value);
    public void AddString( string fieldName, string value ) => AddString(FindFieldIndexByName(fieldName), value);
    public byte[] GetBytes( string fieldName ) => GetBytes(FindFieldIndexByName(fieldName));
    public byte[] GetRepeatedBytes( string fieldName, int index ) => GetRepeatedBytes(FindFieldIndexByName(fieldName), index);
    public void SetBytes( string fieldName, byte[] value ) => SetBytes(FindFieldIndexByName(fieldName), value);
    public void SetRepeatedBytes( string fieldName, int index, byte[] value ) => SetRepeatedBytes(FindFieldIndexByName(fieldName), index, value);
    public void AddBytes( string fieldName, byte[] value ) => AddBytes(FindFieldIndexByName(fieldName), value);
    public unsafe nint GetNestedMessage( string fieldName ) => GetNestedMessage(FindFieldIndexByName(fieldName));
    public unsafe nint GetRepeatedNestedMessage( string fieldName, int index ) => GetRepeatedNestedMessage(FindFieldIndexByName(fieldName), index);
    public unsafe nint AddNestedMessage( string fieldName ) => AddNestedMessage(FindFieldIndexByName(fieldName));
    public int GetRepeatedFieldSize( string fieldName ) => GetRepeatedFieldSize(FindFieldIndexByName(fieldName));
    public void ClearRepeatedField( string fieldName ) => ClearRepeatedField(FindFieldIndexByName(fieldName));
    public T Get<T>( string fieldName ) => Get<T>(FindFieldIndexByName(fieldName));
    public T GetRepeated<T>( string fieldName, int index ) => GetRepeated<T>(FindFieldIndexByName(fieldName), index);
    public void Set<T>( string fieldName, T value ) => Set<T>(FindFieldIndexByName(fieldName), value);
    public void SetRepeated<T>( string fieldName, int index, T value ) => SetRepeated<T>(FindFieldIndexByName(fieldName), index, value);
    public void Add<T>( string fieldName, T value ) => Add<T>(FindFieldIndexByName(fieldName), value);

    private T ReadAny<T>( int fieldNumber, int index )
    {
        if (typeof(T) == typeof(string))
        {
            return (T)(object)NativeNetMessages.GetString(Address, fieldNumber, index);
        }

        if (typeof(T) == typeof(byte[]))
        {
            return (T)(object)ReadBytes(fieldNumber, index);
        }

        return Read<T>(fieldNumber, index, KindOf<T>());
    }

    private unsafe byte[] ReadBytes( int fieldNumber, int index )
    {
        const int StackCapacity = 256;
        byte* stackBuf = stackalloc byte[StackCapacity];
        var len = NativeNetMessages.GetBytesFast((nint)stackBuf, StackCapacity, Address, fieldNumber, index);
        if (len <= 0)
        {
            return [];
        }

        var retBytes = GC.AllocateUninitializedArray<byte>(len);
        if (len <= StackCapacity)
        {
            new ReadOnlySpan<byte>(stackBuf, len).CopyTo(retBytes);
            return retBytes;
        }

        fixed (byte* retBytesPtr = retBytes)
        {
            _ = NativeNetMessages.GetBytesFast((nint)retBytesPtr, len, Address, fieldNumber, index);
        }
        return retBytes;
    }

    private void WriteAny<T>( int fieldNumber, int index, T value )
    {
        if (value is string text)
        {
            NativeNetMessages.SetString(Address, fieldNumber, index, text);
        }
        else if (value is byte[] bytes)
        {
            NativeNetMessages.SetBytes(Address, fieldNumber, index, bytes);
        }
        else
        {
            Write(fieldNumber, index, KindOf<T>(), value);
        }
    }

    private unsafe T Read<T>( int fieldNumber, int index, ProtobufValueKind kind )
    {
        T value = default!;
        _ = NativeNetMessages.GetValue(Address, fieldNumber, index, (int)kind, (nint)Unsafe.AsPointer(ref value));
        return value;
    }

    private unsafe void Write<T>( int fieldNumber, int index, ProtobufValueKind kind, T value )
    {
        _ = NativeNetMessages.SetValue(Address, fieldNumber, index, (int)kind, (nint)Unsafe.AsPointer(ref value));
    }

    private unsafe void Append<T>( int fieldNumber, ProtobufValueKind kind, T value )
    {
        _ = NativeNetMessages.AddValue(Address, fieldNumber, (int)kind, (nint)Unsafe.AsPointer(ref value));
    }

    private static ProtobufValueKind KindOf<T>()
    {
        if (typeof(T) == typeof(bool)) return ProtobufValueKind.Bool;
        if (typeof(T) == typeof(int)) return ProtobufValueKind.Int32;
        if (typeof(T) == typeof(uint)) return ProtobufValueKind.UInt32;
        if (typeof(T) == typeof(long)) return ProtobufValueKind.Int64;
        if (typeof(T) == typeof(ulong)) return ProtobufValueKind.UInt64;
        if (typeof(T) == typeof(float)) return ProtobufValueKind.Float;
        if (typeof(T) == typeof(double)) return ProtobufValueKind.Double;
        if (typeof(T) == typeof(Vector2D)) return ProtobufValueKind.Vector2D;
        if (typeof(T) == typeof(Vector)) return ProtobufValueKind.Vector;
        if (typeof(T) == typeof(Color)) return ProtobufValueKind.Color;
        if (typeof(T) == typeof(QAngle)) return ProtobufValueKind.QAngle;

        throw new InvalidOperationException($"Invalid type: {typeof(T)}");
    }
}
