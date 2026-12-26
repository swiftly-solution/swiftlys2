using SwiftlyS2.Shared.Natives;

namespace SwiftlyS2.Shared.NetMessages;

/// <summary>
/// A generic accessor to a native protobuf message.
/// </summary>
/// <remarks>
/// Every field method comes in two flavors:
/// <list type="bullet">
/// <item><description><c>string fieldName</c>: convenient, but the name is resolved on every call, which costs an extra native call.</description></item>
/// <item><description><c>int fieldNumber</c>: takes the protobuf field number, so nothing is looked up by name. Get it once with <see cref="FindFieldIndexByName"/> and reuse it.</description></item>
/// </list>
/// A field number belongs to one message type: the same name can have a different number in another message, so only reuse a number on accessors of the same message type.
/// <example>
/// <code>
/// // resolve once per message type, then reuse
/// var kills = accessor.FindFieldIndexByName("kills");
/// var value = accessor.GetInt32(kills);
/// </code>
/// </example>
/// </remarks>
public interface IProtobufAccessor : INativeHandle
{
    /// <summary>
    /// Resolves a field name to its protobuf field number, the key taken by every <c>int fieldNumber</c> overload.
    /// </summary>
    /// <remarks>
    /// Despite the name this is the field number declared in the <c>.proto</c> file, not the position of the field in the message.
    /// It is stable for a given message type, so compute it once (for example in a <c>static readonly</c> field) and reuse it.
    /// </remarks>
    /// <param name="fieldName">Field name as declared in the <c>.proto</c> file, for example <c>"kills"</c>. Case-sensitive.</param>
    /// <returns>The field number, or <c>-1</c> if this message has no such field. Using <c>-1</c> as a key reads default values and ignores writes.</returns>
    public int FindFieldIndexByName( string fieldName );
    public bool HasField( string fieldName );
    public bool HasField( int fieldNumber );
    public void SetBool( string fieldName, bool value );
    public void SetBool( int fieldNumber, bool value );
    public void AddBool( string fieldName, bool value );
    public void AddBool( int fieldNumber, bool value );
    public void SetRepeatedBool( string fieldName, int index, bool value );
    public void SetRepeatedBool( int fieldNumber, int index, bool value );
    public bool GetRepeatedBool( string fieldName, int index );
    public bool GetRepeatedBool( int fieldNumber, int index );
    public bool GetBool( string fieldName );
    public bool GetBool( int fieldNumber );

    public void SetInt32( string fieldName, int value );
    public void SetInt32( int fieldNumber, int value );
    public void AddInt32( string fieldName, int value );
    public void AddInt32( int fieldNumber, int value );
    public void SetRepeatedInt32( string fieldName, int index, int value );
    public void SetRepeatedInt32( int fieldNumber, int index, int value );
    public int GetRepeatedInt32( string fieldName, int index );
    public int GetRepeatedInt32( int fieldNumber, int index );
    public int GetInt32( string fieldName );
    public int GetInt32( int fieldNumber );

    public void SetUInt32( string fieldName, uint value );
    public void SetUInt32( int fieldNumber, uint value );
    public void AddUInt32( string fieldName, uint value );
    public void AddUInt32( int fieldNumber, uint value );
    public void SetRepeatedUInt32( string fieldName, int index, uint value );
    public void SetRepeatedUInt32( int fieldNumber, int index, uint value );
    public uint GetRepeatedUInt32( string fieldName, int index );
    public uint GetRepeatedUInt32( int fieldNumber, int index );
    public uint GetUInt32( string fieldName );
    public uint GetUInt32( int fieldNumber );

    public void SetInt64( string fieldName, long value );
    public void SetInt64( int fieldNumber, long value );
    public void AddInt64( string fieldName, long value );
    public void AddInt64( int fieldNumber, long value );
    public void SetRepeatedInt64( string fieldName, int index, long value );
    public void SetRepeatedInt64( int fieldNumber, int index, long value );
    public long GetRepeatedInt64( string fieldName, int index );
    public long GetRepeatedInt64( int fieldNumber, int index );
    public long GetInt64( string fieldName );
    public long GetInt64( int fieldNumber );

    public void SetUInt64( string fieldName, ulong value );
    public void SetUInt64( int fieldNumber, ulong value );
    public void AddUInt64( string fieldName, ulong value );
    public void AddUInt64( int fieldNumber, ulong value );
    public void SetRepeatedUInt64( string fieldName, int index, ulong value );
    public void SetRepeatedUInt64( int fieldNumber, int index, ulong value );
    public ulong GetRepeatedUInt64( string fieldName, int index );
    public ulong GetRepeatedUInt64( int fieldNumber, int index );
    public ulong GetUInt64( string fieldName );
    public ulong GetUInt64( int fieldNumber );

    public void SetFloat( string fieldName, float value );
    public void SetFloat( int fieldNumber, float value );
    public void AddFloat( string fieldName, float value );
    public void AddFloat( int fieldNumber, float value );
    public void SetRepeatedFloat( string fieldName, int index, float value );
    public void SetRepeatedFloat( int fieldNumber, int index, float value );
    public float GetRepeatedFloat( string fieldName, int index );
    public float GetRepeatedFloat( int fieldNumber, int index );
    public float GetFloat( string fieldName );
    public float GetFloat( int fieldNumber );

    public void SetDouble( string fieldName, double value );
    public void SetDouble( int fieldNumber, double value );
    public void AddDouble( string fieldName, double value );
    public void AddDouble( int fieldNumber, double value );
    public void SetRepeatedDouble( string fieldName, int index, double value );
    public void SetRepeatedDouble( int fieldNumber, int index, double value );
    public double GetRepeatedDouble( string fieldName, int index );
    public double GetRepeatedDouble( int fieldNumber, int index );
    public double GetDouble( string fieldName );
    public double GetDouble( int fieldNumber );

    public void SetString( string fieldName, string value );
    public void SetString( int fieldNumber, string value );
    public void AddString( string fieldName, string value );
    public void AddString( int fieldNumber, string value );
    public void SetRepeatedString( string fieldName, int index, string value );
    public void SetRepeatedString( int fieldNumber, int index, string value );
    public string GetRepeatedString( string fieldName, int index );
    public string GetRepeatedString( int fieldNumber, int index );
    public string GetString( string fieldName );
    public string GetString( int fieldNumber );

    public void SetBytes( string fieldName, byte[] value );
    public void SetBytes( int fieldNumber, byte[] value );
    public void AddBytes( string fieldName, byte[] value );
    public void AddBytes( int fieldNumber, byte[] value );
    public void SetRepeatedBytes( string fieldName, int index, byte[] value );
    public void SetRepeatedBytes( int fieldNumber, int index, byte[] value );
    public byte[] GetRepeatedBytes( string fieldName, int index );
    public byte[] GetRepeatedBytes( int fieldNumber, int index );
    public byte[] GetBytes( string fieldName );
    public byte[] GetBytes( int fieldNumber );

    public void SetVector2D( string fieldName, Vector2D value );
    public void SetVector2D( int fieldNumber, Vector2D value );
    public void AddVector2D( string fieldName, Vector2D value );
    public void AddVector2D( int fieldNumber, Vector2D value );
    public void SetRepeatedVector2D( string fieldName, int index, Vector2D value );
    public void SetRepeatedVector2D( int fieldNumber, int index, Vector2D value );
    public Vector2D GetRepeatedVector2D( string fieldName, int index );
    public Vector2D GetRepeatedVector2D( int fieldNumber, int index );
    public Vector2D GetVector2D( string fieldName );
    public Vector2D GetVector2D( int fieldNumber );

    public void SetVector( string fieldName, Vector value );
    public void SetVector( int fieldNumber, Vector value );
    public void AddVector( string fieldName, Vector value );
    public void AddVector( int fieldNumber, Vector value );
    public void SetRepeatedVector( string fieldName, int index, Vector value );
    public void SetRepeatedVector( int fieldNumber, int index, Vector value );
    public Vector GetRepeatedVector( string fieldName, int index );
    public Vector GetRepeatedVector( int fieldNumber, int index );
    public Vector GetVector( string fieldName );
    public Vector GetVector( int fieldNumber );

    public void SetColor( string fieldName, Color value );
    public void SetColor( int fieldNumber, Color value );
    public void AddColor( string fieldName, Color value );
    public void AddColor( int fieldNumber, Color value );
    public void SetRepeatedColor( string fieldName, int index, Color value );
    public void SetRepeatedColor( int fieldNumber, int index, Color value );
    public Color GetRepeatedColor( string fieldName, int index );
    public Color GetRepeatedColor( int fieldNumber, int index );
    public Color GetColor( string fieldName );
    public Color GetColor( int fieldNumber );

    public void SetQAngle( string fieldName, QAngle value );
    public void SetQAngle( int fieldNumber, QAngle value );
    public void AddQAngle( string fieldName, QAngle value );
    public void AddQAngle( int fieldNumber, QAngle value );
    public void SetRepeatedQAngle( string fieldName, int index, QAngle value );
    public void SetRepeatedQAngle( int fieldNumber, int index, QAngle value );
    public QAngle GetRepeatedQAngle( string fieldName, int index );
    public QAngle GetRepeatedQAngle( int fieldNumber, int index );
    public QAngle GetQAngle( string fieldName );
    public QAngle GetQAngle( int fieldNumber );

    public unsafe nint GetNestedMessage( string fieldName );
    public unsafe nint GetNestedMessage( int fieldNumber );
    public unsafe nint GetRepeatedNestedMessage( string fieldName, int index );
    public unsafe nint GetRepeatedNestedMessage( int fieldNumber, int index );
    public unsafe nint AddNestedMessage( string fieldName );
    public unsafe nint AddNestedMessage( int fieldNumber );

    public int GetRepeatedFieldSize( string fieldName );
    public int GetRepeatedFieldSize( int fieldNumber );
    public void ClearRepeatedField( string fieldName );
    public void ClearRepeatedField( int fieldNumber );
    public void Clear();

    public void Set<T>( string fieldName, T value );
    public void Set<T>( int fieldNumber, T value );
    public void Add<T>( string fieldName, T value );
    public void Add<T>( int fieldNumber, T value );
    public void SetRepeated<T>( string fieldName, int index, T value );
    public void SetRepeated<T>( int fieldNumber, int index, T value );
    public T GetRepeated<T>( string fieldName, int index );
    public T GetRepeated<T>( int fieldNumber, int index );
    public T Get<T>( string fieldName );
    public T Get<T>( int fieldNumber );
}