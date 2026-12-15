using System.Collections.Concurrent;
using System.Collections.ObjectModel;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SwiftlyS2.Core.Models;
using SwiftlyS2.Shared.Permissions;

namespace SwiftlyS2.Core.Permissions;

internal class PermissionManager : IPermissionManager
{
    private Dictionary<ulong, HashSet<string>> _playerPermissions = [];
    private readonly Dictionary<ulong, HashSet<string>> _temporaryPlayerPermissions = [];
    private Dictionary<string, string[]> _subPermissions = new(StringComparer.Ordinal);
    private readonly Dictionary<string, HashSet<string>> _temporarySubPermissions = new(StringComparer.Ordinal);
    private string[] _defaultPermissions = [];
    private volatile CacheState _cache = new(CreateCustomPlayersMap());
    private readonly Lock _lock = new();

    public PermissionManager( IOptionsMonitor<PermissionConfig> options, ILogger<PermissionManager> logger )
    {
        LoadPermissions(options.CurrentValue);

        _ = options.OnChange(( config ) =>
        {
            try
            {
                logger.LogInformation("Permission config changed, reloading...");
                LoadPermissions(config);
                logger.LogInformation("Permission config reloaded.");
            }
            catch (Exception e)
            {
                logger.LogError(e, "Error reloading permission config.");
            }
        });
    }

    private static ConcurrentDictionary<ulong, byte> CreateCustomPlayersMap( int capacity = 4 )
    {
        // All writes are serialized under _lock; readers use lock-free lookups.
        return new ConcurrentDictionary<ulong, byte>(concurrencyLevel: 1, capacity: Math.Max(4, capacity));
    }

    private void LoadPermissions( PermissionConfig config )
    {
        lock (_lock)
        {
            var seenPlayers = new HashSet<ulong>(config.Players.Count);
            var nextPlayers = new Dictionary<ulong, HashSet<string>>(config.Players.Count);
            foreach (var (key, perms) in config.Players)
            {
                var playerId = ulong.Parse(key);
                if (!seenPlayers.Add(playerId))
                {
                    throw new ArgumentException($"An item with the same key has already been added. Key: {playerId}", nameof(config));
                }

                if (perms.Count > 0)
                {
                    nextPlayers[playerId] = new HashSet<string>(perms);
                }
            }

            var nextDefault = config.PermissionGroups.TryGetValue("__default", out var defaultGroup) && defaultGroup.Count > 0
                ? defaultGroup.ToArray()
                : [];

            // Copy into an owned Ordinal dictionary so expansion matches prior GetSubPermissions()
            // semantics regardless of config comparer and is isolated from external mutation.
            var nextSubPermissions = new Dictionary<string, string[]>(config.PermissionGroups.Count, StringComparer.Ordinal);
            foreach (var (group, subs) in config.PermissionGroups)
            {
                if (subs.Count > 0)
                {
                    nextSubPermissions[group] = [.. subs];
                }
            }

            var customPlayers = CreateCustomPlayersMap(nextPlayers.Count + _temporaryPlayerPermissions.Count);
            foreach (var playerId in nextPlayers.Keys)
            {
                _ = customPlayers.TryAdd(playerId, 0);
            }
            foreach (var playerId in _temporaryPlayerPermissions.Keys)
            {
                _ = customPlayers.TryAdd(playerId, 0);
            }

            _defaultPermissions = nextDefault;
            _playerPermissions = nextPlayers;
            _subPermissions = nextSubPermissions;
            _cache = new CacheState(customPlayers);
        }
    }

    private ResolvedPermissions GetResolvedPermissions( ulong playerId )
    {
        var cache = _cache;
        if (cache.Players is { } players && players.TryGetValue(playerId, out var cached))
        {
            return cached;
        }

        // Read Default first: once cache.Default is non-null, any subsequent graph mutation
        // replaces _cache, so confirming ReferenceEquals(_cache, cache) after ContainsKey
        // ensures defaultCached was active at the instant playerId had no custom entries.
        if (cache.Default is { } defaultCached
            && !cache.CustomPlayers.ContainsKey(playerId)
            && ReferenceEquals(_cache, cache))
        {
            return defaultCached;
        }

        lock (_lock)
        {
            cache = _cache;
            var hasBase = _playerPermissions.TryGetValue(playerId, out var basePerms);
            var hasTemp = _temporaryPlayerPermissions.TryGetValue(playerId, out var tempPerms);
            if (!hasBase && !hasTemp)
            {
                return cache.Default ??= BuildResolvedPermissions(null, null);
            }

            players = cache.Players;
            if (players is null)
            {
                players = new ConcurrentDictionary<ulong, ResolvedPermissions>(concurrencyLevel: 1, capacity: 4);
                cache.Players = players;
            }
            else if (players.TryGetValue(playerId, out cached))
            {
                return cached;
            }

            var resolved = BuildResolvedPermissions(basePerms, tempPerms);
            players[playerId] = resolved;
            return resolved;
        }
    }

    private ResolvedPermissions BuildResolvedPermissions( HashSet<string>? basePerms, HashSet<string>? tempPerms )
    {
        var seedCount = (basePerms?.Count ?? 0) + (tempPerms?.Count ?? 0) + _defaultPermissions.Length;
        if (seedCount == 0)
        {
            return ResolvedPermissions.Empty;
        }

        var visited = new HashSet<string>();
        var expanded = new List<string>();

        if (basePerms is not null)
        {
            foreach (var perm in basePerms)
            {
                if (visited.Add(perm))
                {
                    expanded.Add(perm);
                }
            }
        }

        if (tempPerms is not null)
        {
            foreach (var perm in tempPerms)
            {
                if (visited.Add(perm))
                {
                    expanded.Add(perm);
                }
            }
        }

        foreach (var perm in _defaultPermissions)
        {
            if (visited.Add(perm))
            {
                expanded.Add(perm);
            }
        }

        if (_subPermissions.Count > 0 || _temporarySubPermissions.Count > 0)
        {
            for (var i = 0; i < expanded.Count; i++)
            {
                var current = expanded[i];
                if (_subPermissions.TryGetValue(current, out var baseSubs))
                {
                    foreach (var sub in baseSubs)
                    {
                        if (visited.Add(sub))
                        {
                            expanded.Add(sub);
                        }
                    }
                }

                if (_temporarySubPermissions.TryGetValue(current, out var tempSubs))
                {
                    foreach (var sub in tempSubs)
                    {
                        if (visited.Add(sub))
                        {
                            expanded.Add(sub);
                        }
                    }
                }
            }
        }

        expanded.TrimExcess();
        return ResolvedPermissions.Create(expanded);
    }

    private void SyncPlayerCacheLocked( ulong playerId, bool addedNewTempBucket )
    {
        var cache = _cache;
        var hasBase = _playerPermissions.ContainsKey(playerId);
        var hasCustom = hasBase || _temporaryPlayerPermissions.ContainsKey(playerId);

        // When transitioning default -> custom, record membership before evicting any snapshot.
        // When transitioning custom -> default, evict the snapshot before clearing membership.
        if (addedNewTempBucket && !hasBase)
        {
            _ = cache.CustomPlayers.TryAdd(playerId, 0);
        }

        // ContainsKey avoids acquiring ConcurrentDictionary's internal write lock on misses;
        // safe because all writes to cache.Players are serialized under _lock.
        if (cache.Players is { } players && players.ContainsKey(playerId))
        {
            _ = players.TryRemove(playerId, out _);
        }

        if (!hasCustom)
        {
            _ = cache.CustomPlayers.TryRemove(playerId, out _);
        }
    }

    private void InvalidateAllCachesLocked()
    {
        var cache = _cache;
        if (cache.Default is not null || (cache.Players is { } players && !players.IsEmpty))
        {
            _cache = new CacheState(cache.CustomPlayers);
        }
    }

    public bool PlayerHasPermissions( ulong playerId, IEnumerable<string> permissions )
    {
        foreach (var permission in permissions)
        {
            if (!PlayerHasPermission(playerId, permission))
            {
                return false;
            }
        }

        return true;
    }

    public bool PlayerHasPermission( ulong playerId, string permission )
    {
        return GetResolvedPermissions(playerId).Contains(permission);
    }

    public void AddPermission( ulong playerId, string permission )
    {
        lock (_lock)
        {
            var created = false;
            if (!_temporaryPlayerPermissions.TryGetValue(playerId, out var permissions))
            {
                permissions = [];
                _temporaryPlayerPermissions[playerId] = permissions;
                created = true;
            }

            if (!permissions.Add(permission))
            {
                return;
            }

            SyncPlayerCacheLocked(playerId, addedNewTempBucket: created);
        }
    }

    public void RemovePermission( ulong playerId, string permission )
    {
        lock (_lock)
        {
            var removed = false;
            if (_temporaryPlayerPermissions.TryGetValue(playerId, out var tempPermissions) && tempPermissions.Remove(permission))
            {
                removed = true;
                if (tempPermissions.Count == 0)
                {
                    _ = _temporaryPlayerPermissions.Remove(playerId);
                }
            }

            if (_playerPermissions.TryGetValue(playerId, out var basePermissions) && basePermissions.Remove(permission))
            {
                removed = true;
                if (basePermissions.Count == 0)
                {
                    _ = _playerPermissions.Remove(playerId);
                }
            }

            if (!removed)
            {
                return;
            }

            SyncPlayerCacheLocked(playerId, addedNewTempBucket: false);
        }
    }

    public void AddSubPermission( string permission, string subPermission )
    {
        lock (_lock)
        {
            if (!_temporarySubPermissions.TryGetValue(permission, out var subPermissions))
            {
                subPermissions = [];
                _temporarySubPermissions[permission] = subPermissions;
            }

            if (!subPermissions.Add(subPermission))
            {
                return;
            }

            InvalidateAllCachesLocked();
        }
    }

    public void RemoveSubPermission( string permission, string subPermission )
    {
        lock (_lock)
        {
            if (!_temporarySubPermissions.TryGetValue(permission, out var subPermissions) || !subPermissions.Remove(subPermission))
            {
                return;
            }

            if (subPermissions.Count == 0)
            {
                _ = _temporarySubPermissions.Remove(permission);
            }

            InvalidateAllCachesLocked();
        }
    }

    public void ClearPermissions( ulong playerId )
    {
        lock (_lock)
        {
            var removed = _temporaryPlayerPermissions.Remove(playerId);
            removed |= _playerPermissions.Remove(playerId);
            if (!removed)
            {
                return;
            }

            SyncPlayerCacheLocked(playerId, addedNewTempBucket: false);
        }
    }

    IEnumerable<string> IPermissionManager.GetPlayerPermissions( ulong steamId )
    {
        return GetResolvedPermissions(steamId).AllPermissions;
    }

    private sealed class CacheState( ConcurrentDictionary<ulong, byte> customPlayers )
    {
        public readonly ConcurrentDictionary<ulong, byte> CustomPlayers = customPlayers;
        public volatile ConcurrentDictionary<ulong, ResolvedPermissions>? Players;
        public volatile ResolvedPermissions? Default;
    }

    private sealed class DotPrefixNode
    {
        public bool IsTerminal;
        public Dictionary<string, DotPrefixNode>? Children;
    }

    private sealed class ResolvedPermissions
    {
        public static readonly ResolvedPermissions Empty = new(ReadOnlyCollection<string>.Empty, false, null, null, null, [], false);

        private readonly bool _hasWildcardAll;
        private readonly HashSet<string>? _exact;
        private readonly string? _singleDotPrefix;
        private readonly DotPrefixNode? _dotTrie;
        private readonly string[] _otherPrefixes;
        private readonly bool _otherPrefixesSorted;

        public ReadOnlyCollection<string> AllPermissions { get; }

        private ResolvedPermissions(
            ReadOnlyCollection<string> allPermissions,
            bool hasWildcardAll,
            HashSet<string>? exact,
            string? singleDotPrefix,
            DotPrefixNode? dotTrie,
            string[] otherPrefixes,
            bool otherPrefixesSorted )
        {
            AllPermissions = allPermissions;
            _hasWildcardAll = hasWildcardAll;
            _exact = exact;
            _singleDotPrefix = singleDotPrefix;
            _dotTrie = dotTrie;
            _otherPrefixes = otherPrefixes;
            _otherPrefixesSorted = otherPrefixesSorted;
        }

        public static ResolvedPermissions Create( List<string> expanded )
        {
            if (expanded.Count == 0)
            {
                return Empty;
            }

            var all = expanded.AsReadOnly();
            var hasWildcardAll = false;
            var hasTrailingHighSurrogate = false;
            HashSet<string>? exact = null;
            string? singleDotPrefix = null;
            DotPrefixNode? dotTrie = null;
            List<string>? otherPrefixes = null;

            for (var i = 0; i < expanded.Count; i++)
            {
                var perm = expanded[i];
                if (perm == "*")
                {
                    hasWildcardAll = true;
                    break;
                }

                if (!perm.Contains('*'))
                {
                    exact ??= new HashSet<string>(expanded.Count - i, StringComparer.OrdinalIgnoreCase);
                    _ = exact.Add(perm);
                    continue;
                }

                if (perm.EndsWith(".*", StringComparison.Ordinal))
                {
                    var prefix = perm[..^2];
                    if (dotTrie is not null)
                    {
                        InsertDotPrefix(dotTrie, prefix);
                    }
                    else if (singleDotPrefix is null)
                    {
                        singleDotPrefix = prefix;
                    }
                    else if (!string.Equals(singleDotPrefix, prefix, StringComparison.OrdinalIgnoreCase))
                    {
                        dotTrie = new DotPrefixNode();
                        InsertDotPrefix(dotTrie, singleDotPrefix);
                        InsertDotPrefix(dotTrie, prefix);
                        singleDotPrefix = null;
                    }

                    continue;
                }

                // Preserve existing prefix rule for non-".*" wildcard patterns (perm[..^2]).
                if (perm.Length <= 2)
                {
                    hasWildcardAll = true;
                    break;
                }

                var otherPrefix = perm[..^2];
                if (char.IsHighSurrogate(otherPrefix[^1]))
                {
                    hasTrailingHighSurrogate = true;
                }

                otherPrefixes ??= [];
                otherPrefixes.Add(otherPrefix);
            }

            if (hasWildcardAll)
            {
                return new ResolvedPermissions(all, true, null, null, null, [], false);
            }

            if (otherPrefixes is null)
            {
                return new ResolvedPermissions(all, false, exact, singleDotPrefix, dotTrie, [], false);
            }

            // A trailing lone high surrogate produced by perm[..^2] breaks StartsWith monotonicity
            // under OrdinalIgnoreCase code-point ordering (ICU orders supplementary pairs after U+E000),
            // so fall back to linear StartsWith matching without prefix pruning.
            var sorted = !hasTrailingHighSurrogate;
            var normalizedOther = sorted ? NormalizePrefixes(otherPrefixes) : DeduplicatePrefixes(otherPrefixes);
            return new ResolvedPermissions(all, false, exact, singleDotPrefix, dotTrie, normalizedOther, sorted);
        }

        public bool Contains( string permission )
        {
            if (_hasWildcardAll)
            {
                return true;
            }

            if (_exact is not null && _exact.Contains(permission))
            {
                return true;
            }

            if (_singleDotPrefix is not null && MatchesDotPrefixString(_singleDotPrefix, permission))
            {
                return true;
            }

            if (_dotTrie is not null && MatchesDotPrefix(_dotTrie, permission))
            {
                return true;
            }

            return _otherPrefixes.Length > 0 && (_otherPrefixesSorted
                ? MatchesOtherPrefixSorted(_otherPrefixes, permission)
                : MatchesOtherPrefixLinear(_otherPrefixes, permission));
        }

        private static bool MatchesDotPrefixString( string prefix, string target )
        {
            return target.Equals(prefix, StringComparison.OrdinalIgnoreCase)
                || (target.Length > prefix.Length
                    && target[prefix.Length] == '.'
                    && target.StartsWith(prefix, StringComparison.OrdinalIgnoreCase));
        }

        private static void InsertDotPrefix( DotPrefixNode root, ReadOnlySpan<char> prefix )
        {
            var node = root;
            var offset = 0;
            while (true)
            {
                if (node.IsTerminal)
                {
                    return;
                }

                var dot = prefix[offset..].IndexOf('.');
                var segment = dot < 0 ? prefix[offset..] : prefix.Slice(offset, dot);

                node.Children ??= new Dictionary<string, DotPrefixNode>(StringComparer.OrdinalIgnoreCase);
                var lookup = node.Children.GetAlternateLookup<ReadOnlySpan<char>>();
                if (!lookup.TryGetValue(segment, out var child))
                {
                    child = new DotPrefixNode();
                    lookup[segment] = child;
                }

                node = child;
                if (dot < 0)
                {
                    node.IsTerminal = true;
                    node.Children = null;
                    return;
                }

                offset += dot + 1;
            }
        }

        private static bool MatchesDotPrefix( DotPrefixNode root, ReadOnlySpan<char> target )
        {
            var node = root;
            var offset = 0;
            while (true)
            {
                if (node.Children is null)
                {
                    return false;
                }

                var dot = target[offset..].IndexOf('.');
                var segment = dot < 0 ? target[offset..] : target.Slice(offset, dot);

                var lookup = node.Children.GetAlternateLookup<ReadOnlySpan<char>>();
                if (!lookup.TryGetValue(segment, out var child))
                {
                    return false;
                }

                if (child.IsTerminal)
                {
                    return true;
                }

                if (dot < 0)
                {
                    return false;
                }

                node = child;
                offset += dot + 1;
            }
        }

        private static string[] NormalizePrefixes( List<string> prefixes )
        {
            if (prefixes.Count == 1)
            {
                return [prefixes[0]];
            }

            prefixes.Sort(StringComparer.OrdinalIgnoreCase);
            var kept = 0;
            for (var i = 0; i < prefixes.Count; i++)
            {
                var candidate = prefixes[i];
                if (kept > 0 && candidate.StartsWith(prefixes[kept - 1], StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                prefixes[kept++] = candidate;
            }

            var result = new string[kept];
            prefixes.CopyTo(0, result, 0, kept);
            return result;
        }

        private static string[] DeduplicatePrefixes( List<string> prefixes )
        {
            var set = new HashSet<string>(prefixes, StringComparer.OrdinalIgnoreCase);
            var result = new string[set.Count];
            set.CopyTo(result);
            return result;
        }

        private static bool MatchesOtherPrefixSorted( string[] prefixes, string target )
        {
            var index = Array.BinarySearch(prefixes, target, StringComparer.OrdinalIgnoreCase);
            if (index >= 0)
            {
                return true;
            }

            var predecessor = (~index) - 1;
            return predecessor >= 0 && target.StartsWith(prefixes[predecessor], StringComparison.OrdinalIgnoreCase);
        }

        private static bool MatchesOtherPrefixLinear( string[] prefixes, string target )
        {
            for (var i = 0; i < prefixes.Length; i++)
            {
                if (target.StartsWith(prefixes[i], StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
