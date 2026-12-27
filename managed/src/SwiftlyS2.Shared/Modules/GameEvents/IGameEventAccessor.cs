using System.Collections.Concurrent;
using SwiftlyS2.Core.Natives;
using SwiftlyS2.Shared.Misc;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.Players;
using SwiftlyS2.Shared.SchemaDefinitions;

namespace SwiftlyS2.Shared.GameEvents;

/// <summary>
/// A generic accessor to native IGameEvent.
/// </summary>
/// <remarks>
/// Every method comes in two flavors:
/// <list type="bullet">
/// <item><description><c>string key</c>: convenient, but the name is hashed on every call.</description></item>
/// <item><description><c>uint key</c>: takes a key created once with <see cref="CreateKey"/>. Prefer this on hot paths such as events that fire every tick or for every player.</description></item>
/// </list>
/// <example>
/// <code>
/// private static readonly uint HeadshotKey = IGameEventAccessor.CreateKey("headshot");
///
/// // inside a handler
/// var headshot = @event.Accessor.GetBool(HeadshotKey);
/// </code>
/// </example>
/// </remarks>
public interface IGameEventAccessor : INativeHandle
{
    private static readonly ConcurrentDictionary<uint, byte> RegisteredKeyNames = new();

    /// <summary>
    /// Creates the key used by the <c>uint key</c> overloads for a field name.
    /// </summary>
    /// <remarks>
    /// The key is the 32-bit MurmurHash2 of the lowercase field name (seed <c>0x31415926</c>),
    /// the same token the engine uses to look up event fields, so it is not tied to a single event or accessor instance.
    /// Names are case-insensitive. Compute the key once (for example in a <c>static readonly</c> field) and reuse it.
    /// An unknown field name does not throw; reads return the default value.
    /// </remarks>
    /// <param name="name">Field name as it appears in the event definition, for example <c>"userid"</c>.</param>
    /// <returns>Key to pass to the <c>uint key</c> overloads.</returns>
    public static uint CreateKey( string name )
    {
        var hash = MurmurHash2.HashStringLowercase(name);
        if (!string.IsNullOrEmpty(name) && !RegisteredKeyNames.ContainsKey(hash) && RegisteredKeyNames.TryAdd(hash, 0))
        {
            if (!NativeGameEvents.TryRegisterKeyName(hash, name))
            {
                _ = RegisteredKeyNames.TryRemove(hash, out _);
            }
        }
        return hash;
    }

    /// <summary>
    /// When true, the event will not be broadcast to clients.
    /// </summary>
    public bool DontBroadcast { get; set; }

    /// <summary>
    /// Sets a boolean field on the event payload.
    /// </summary>
    /// <param name="key">Field name. Hashed on every call; see <see cref="CreateKey"/> for the faster overload.</param>
    /// <param name="value">Boolean value.</param>
    public void SetBool( string key, bool value );

    /// <summary>
    /// Sets a boolean field on the event payload using a precomputed key.
    /// </summary>
    /// <param name="key">Key created with <see cref="CreateKey"/>.</param>
    /// <param name="value">Boolean value.</param>
    public void SetBool( uint key, bool value );

    /// <summary>
    /// Gets a boolean field from the event payload.
    /// </summary>
    /// <param name="key">Field name. Hashed on every call; see <see cref="CreateKey"/> for the faster overload.</param>
    /// <returns>Boolean value, or <c>false</c> if the field does not exist.</returns>
    public bool GetBool( string key );

    /// <summary>
    /// Gets a boolean field from the event payload using a precomputed key.
    /// </summary>
    /// <param name="key">Key created with <see cref="CreateKey"/>.</param>
    /// <returns>Boolean value, or <c>false</c> if the field does not exist.</returns>
    public bool GetBool( uint key );

    /// <summary>
    /// Sets an integer field on the event payload.
    /// </summary>
    /// <param name="key">Field name. Hashed on every call; see <see cref="CreateKey"/> for the faster overload.</param>
    /// <param name="value">Integer value.</param>
    public void SetInt32( string key, int value );

    /// <summary>
    /// Sets an integer field on the event payload using a precomputed key.
    /// </summary>
    /// <param name="key">Key created with <see cref="CreateKey"/>.</param>
    /// <param name="value">Integer value.</param>
    public void SetInt32( uint key, int value );

    /// <summary>
    /// Gets an integer field from the event payload.
    /// </summary>
    /// <param name="key">Field name. Hashed on every call; see <see cref="CreateKey"/> for the faster overload.</param>
    /// <returns>Integer value, or <c>0</c> if the field does not exist.</returns>
    public int GetInt32( string key );

    /// <summary>
    /// Gets an integer field from the event payload using a precomputed key.
    /// </summary>
    /// <param name="key">Key created with <see cref="CreateKey"/>.</param>
    /// <returns>Integer value, or <c>0</c> if the field does not exist.</returns>
    public int GetInt32( uint key );

    /// <summary>
    /// Sets an unsigned 64-bit integer field on the event payload.
    /// </summary>
    /// <param name="key">Field name. Hashed on every call; see <see cref="CreateKey"/> for the faster overload.</param>
    /// <param name="value">Unsigned 64-bit value.</param>
    public void SetUInt64( string key, ulong value );

    /// <summary>
    /// Sets an unsigned 64-bit integer field on the event payload using a precomputed key.
    /// </summary>
    /// <param name="key">Key created with <see cref="CreateKey"/>.</param>
    /// <param name="value">Unsigned 64-bit value.</param>
    public void SetUInt64( uint key, ulong value );

    /// <summary>
    /// Gets an unsigned 64-bit integer field from the event payload.
    /// </summary>
    /// <param name="key">Field name. Hashed on every call; see <see cref="CreateKey"/> for the faster overload.</param>
    /// <returns>Unsigned 64-bit value, or <c>0</c> if the field does not exist.</returns>
    public ulong GetUInt64( string key );

    /// <summary>
    /// Gets an unsigned 64-bit integer field from the event payload using a precomputed key.
    /// </summary>
    /// <param name="key">Key created with <see cref="CreateKey"/>.</param>
    /// <returns>Unsigned 64-bit value, or <c>0</c> if the field does not exist.</returns>
    public ulong GetUInt64( uint key );

    /// <summary>
    /// Sets a floating-point field on the event payload.
    /// </summary>
    /// <param name="key">Field name. Hashed on every call; see <see cref="CreateKey"/> for the faster overload.</param>
    /// <param name="value">Float value.</param>
    public void SetFloat( string key, float value );

    /// <summary>
    /// Sets a floating-point field on the event payload using a precomputed key.
    /// </summary>
    /// <param name="key">Key created with <see cref="CreateKey"/>.</param>
    /// <param name="value">Float value.</param>
    public void SetFloat( uint key, float value );

    /// <summary>
    /// Gets a floating-point field from the event payload.
    /// </summary>
    /// <param name="key">Field name. Hashed on every call; see <see cref="CreateKey"/> for the faster overload.</param>
    /// <returns>Float value, or <c>0</c> if the field does not exist.</returns>
    public float GetFloat( string key );

    /// <summary>
    /// Gets a floating-point field from the event payload using a precomputed key.
    /// </summary>
    /// <param name="key">Key created with <see cref="CreateKey"/>.</param>
    /// <returns>Float value, or <c>0</c> if the field does not exist.</returns>
    public float GetFloat( uint key );

    /// <summary>
    /// Sets a string field on the event payload.
    /// </summary>
    /// <param name="key">Field name. Hashed on every call; see <see cref="CreateKey"/> for the faster overload.</param>
    /// <param name="value">String value.</param>
    public void SetString( string key, string value );

    /// <summary>
    /// Sets a string field on the event payload using a precomputed key.
    /// </summary>
    /// <param name="key">Key created with <see cref="CreateKey"/>.</param>
    /// <param name="value">String value.</param>
    public void SetString( uint key, string value );

    /// <summary>
    /// Gets a string field from the event payload.
    /// </summary>
    /// <param name="key">Field name. Hashed on every call; see <see cref="CreateKey"/> for the faster overload.</param>
    /// <returns>String value, or an empty string if the field does not exist.</returns>
    public string GetString( string key );

    /// <summary>
    /// Gets a string field from the event payload using a precomputed key.
    /// </summary>
    /// <param name="key">Key created with <see cref="CreateKey"/>.</param>
    /// <returns>String value, or an empty string if the field does not exist.</returns>
    public string GetString( uint key );

    /// <summary>
    /// Sets an entity reference on the event payload.
    /// </summary>
    /// <typeparam name="K">Entity type derived from <see cref="CEntityInstance"/>.</typeparam>
    /// <param name="key">Field name. Hashed on every call; see <see cref="CreateKey"/> for the faster overload.</param>
    /// <param name="value">Entity instance.</param>
    public void SetEntity<K>( string key, K value ) where K : CEntityInstance;

    /// <summary>
    /// Sets an entity reference on the event payload using a precomputed key.
    /// </summary>
    /// <typeparam name="K">Entity type derived from <see cref="CEntityInstance"/>.</typeparam>
    /// <param name="key">Key created with <see cref="CreateKey"/>.</param>
    /// <param name="value">Entity instance.</param>
    public void SetEntity<K>( uint key, K value ) where K : CEntityInstance;

    /// <summary>
    /// Gets an entity reference from the event payload.
    /// </summary>
    /// <typeparam name="K">Entity type derived from <see cref="CEntityInstance"/>.</typeparam>
    /// <param name="key">Field name. Hashed on every call; see <see cref="CreateKey"/> for the faster overload.</param>
    /// <returns>Entity instance.</returns>
    public K GetEntity<K>( string key ) where K : CEntityInstance;

    /// <summary>
    /// Gets an entity reference from the event payload using a precomputed key.
    /// </summary>
    /// <typeparam name="K">Entity type derived from <see cref="CEntityInstance"/>.</typeparam>
    /// <param name="key">Key created with <see cref="CreateKey"/>.</param>
    /// <returns>Entity instance.</returns>
    public K GetEntity<K>( uint key ) where K : CEntityInstance;

    /// <summary>
    /// Sets an entity index field on the event payload.
    /// </summary>
    /// <param name="key">Field name. Hashed on every call; see <see cref="CreateKey"/> for the faster overload.</param>
    /// <param name="value">Entity index.</param>
    public void SetEntityIndex( string key, int value );

    /// <summary>
    /// Sets an entity index field on the event payload using a precomputed key.
    /// </summary>
    /// <param name="key">Key created with <see cref="CreateKey"/>.</param>
    /// <param name="value">Entity index.</param>
    public void SetEntityIndex( uint key, int value );

    /// <summary>
    /// Gets an entity index field from the event payload.
    /// </summary>
    /// <param name="key">Field name. Hashed on every call; see <see cref="CreateKey"/> for the faster overload.</param>
    /// <returns>Entity index, or <c>-1</c> if the field does not exist.</returns>
    public int GetEntityIndex( string key );

    /// <summary>
    /// Gets an entity index field from the event payload using a precomputed key.
    /// </summary>
    /// <param name="key">Key created with <see cref="CreateKey"/>.</param>
    /// <returns>Entity index, or <c>-1</c> if the field does not exist.</returns>
    public int GetEntityIndex( uint key );

    /// <summary>
    /// Sets a player slot field on the event payload.
    /// </summary>
    /// <param name="key">Field name. Hashed on every call; see <see cref="CreateKey"/> for the faster overload.</param>
    /// <param name="value">Player slot.</param>
    public void SetPlayerSlot( string key, int value );

    /// <summary>
    /// Sets a player slot field on the event payload using a precomputed key.
    /// </summary>
    /// <param name="key">Key created with <see cref="CreateKey"/>.</param>
    /// <param name="value">Player slot.</param>
    public void SetPlayerSlot( uint key, int value );

    /// <summary>
    /// Gets a player slot field from the event payload.
    /// </summary>
    /// <param name="key">Field name. Hashed on every call; see <see cref="CreateKey"/> for the faster overload.</param>
    /// <returns>Player slot.</returns>
    public int GetPlayerSlot( string key );

    /// <summary>
    /// Gets a player slot field from the event payload using a precomputed key.
    /// </summary>
    /// <param name="key">Key created with <see cref="CreateKey"/>.</param>
    /// <returns>Player slot.</returns>
    public int GetPlayerSlot( uint key );

    /// <summary>
    /// Gets the player controller referenced by the given field.
    /// </summary>
    /// <param name="key">Field name. Hashed on every call; see <see cref="CreateKey"/> for the faster overload.</param>
    /// <returns>Player controller.</returns>
    public CCSPlayerController GetPlayerController( string key );

    /// <summary>
    /// Gets the player controller referenced by the given field using a precomputed key.
    /// </summary>
    /// <param name="key">Key created with <see cref="CreateKey"/>.</param>
    /// <returns>Player controller.</returns>
    public CCSPlayerController GetPlayerController( uint key );

    /// <summary>
    /// Gets the player pawn referenced by the given field.
    /// </summary>
    /// <param name="key">Field name. Hashed on every call; see <see cref="CreateKey"/> for the faster overload.</param>
    /// <returns>Player pawn.</returns>
    public CCSPlayerPawn GetPlayerPawn( string key );

    /// <summary>
    /// Gets the player pawn referenced by the given field using a precomputed key.
    /// </summary>
    /// <param name="key">Key created with <see cref="CreateKey"/>.</param>
    /// <returns>Player pawn.</returns>
    public CCSPlayerPawn GetPlayerPawn( uint key );

    /// <summary>
    /// Gets the player referenced by the given field.
    /// </summary>
    /// <param name="key">Field name. Hashed on every call; see <see cref="CreateKey"/> for the faster overload.</param>
    /// <returns>Player, or <c>null</c> if no player matches.</returns>
    public IPlayer? GetPlayer( string key );

    /// <summary>
    /// Gets the player referenced by the given field using a precomputed key.
    /// </summary>
    /// <param name="key">Key created with <see cref="CreateKey"/>.</param>
    /// <returns>Player, or <c>null</c> if no player matches.</returns>
    public IPlayer? GetPlayer( uint key );

    /// <summary>
    /// Sets a raw pointer value on the event payload.
    /// </summary>
    /// <param name="key">Field name. Hashed on every call; see <see cref="CreateKey"/> for the faster overload.</param>
    /// <param name="value">Pointer value.</param>
    public void SetPtr( string key, nint value );

    /// <summary>
    /// Sets a raw pointer value on the event payload using a precomputed key.
    /// </summary>
    /// <param name="key">Key created with <see cref="CreateKey"/>.</param>
    /// <param name="value">Pointer value.</param>
    public void SetPtr( uint key, nint value );

    /// <summary>
    /// Gets a raw pointer value from the event payload.
    /// </summary>
    /// <param name="key">Field name. Hashed on every call; see <see cref="CreateKey"/> for the faster overload.</param>
    /// <returns>Pointer value, or <c>0</c> if the field does not exist.</returns>
    public nint GetPtr( string key );

    /// <summary>
    /// Gets a raw pointer value from the event payload using a precomputed key.
    /// </summary>
    /// <param name="key">Key created with <see cref="CreateKey"/>.</param>
    /// <returns>Pointer value, or <c>0</c> if the field does not exist.</returns>
    public nint GetPtr( uint key );

    /// <summary>
    /// Gets the pawn entity index referenced by the given field.
    /// </summary>
    /// <param name="key">Field name. Hashed on every call; see <see cref="CreateKey"/> for the faster overload.</param>
    /// <returns>Pawn entity index.</returns>
    public int GetPawnEntityIndex( string key );

    /// <summary>
    /// Gets the pawn entity index referenced by the given field using a precomputed key.
    /// </summary>
    /// <param name="key">Key created with <see cref="CreateKey"/>.</param>
    /// <returns>Pawn entity index.</returns>
    public int GetPawnEntityIndex( uint key );

    /// <summary>
    /// Indicates whether the event is marked as reliable.
    /// </summary>
    /// <returns>True if reliable.</returns>
    public bool IsReliable();

    /// <summary>
    /// Indicates whether the event is local to this server/client.
    /// </summary>
    /// <returns>True if local.</returns>
    public bool IsLocal();
}
