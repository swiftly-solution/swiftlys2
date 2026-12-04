using System.Collections.Concurrent;
using System.Runtime.CompilerServices;
using SwiftlyS2.Core.SchemaDefinitions;
using SwiftlyS2.Shared.GameHooks;

namespace SwiftlyS2.Core.GameHooks;

internal sealed class DummyEntityPool<T> where T : class
{
    private const int ThreadLocalCapacity = 64;

    [ThreadStatic]
    private static T?[]? t_stack;

    [ThreadStatic]
    private static int t_count;

    private readonly ConcurrentQueue<T> _queue = new();
    private readonly Func<T> _factory;

    internal DummyEntityPool( int initialWarmCount, Func<T> factory )
    {
        _factory = factory;
        for (var i = 0; i < initialWarmCount; i++)
            _queue.Enqueue(factory());
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal T Rent()
    {
        var count = t_count;
        if (count > 0)
        {
            var stack = t_stack!;
            var nextCount = count - 1;
            var item = stack[nextCount]!;
            stack[nextCount] = null;
            t_count = nextCount;
            return item;
        }

        return RentSlow();
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private T RentSlow() => _queue.TryDequeue(out var item) ? item : _factory();

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void Return( T item )
    {
        var stack = t_stack ??= new T?[ThreadLocalCapacity];
        var count = t_count;
        if ((uint)count < ThreadLocalCapacity)
        {
            stack[count] = item;
            t_count = count + 1;
            return;
        }

        _queue.Enqueue(item);
    }
}

internal static partial class GameHooksPublisher
{
    private const int WarmPoolSize = 8;
    private const int WarmUserCmdPoolSize = 64;

    private static readonly DummyEntityPool<CPlayerPawnComponentImpl> _pawnComponentPool =
        new(WarmPoolSize, static () => new CPlayerPawnComponentImpl(0));

    private static readonly DummyEntityPool<CCSPlayerControllerImpl> _controllerPool =
        new(WarmPoolSize, static () => new CCSPlayerControllerImpl(0));

    private static readonly DummyEntityPool<CCSPlayerPawnImpl> _pawnPool =
        new(WarmPoolSize, static () => new CCSPlayerPawnImpl(0));

    private static readonly DummyEntityPool<CEntityIdentityImpl> _entityIdentityPool =
        new(WarmPoolSize, static () => new CEntityIdentityImpl(0));

    private static readonly DummyEntityPool<CMoveDataImpl> _moveDataPool =
        new(WarmPoolSize, static () => new CMoveDataImpl());

    private static readonly DummyEntityPool<CEconItemViewImpl> _econItemViewPool =
        new(WarmPoolSize, static () => new CEconItemViewImpl(0));

    private static readonly DummyEntityPool<CUserCmd> _userCmdPool =
        new(WarmUserCmdPoolSize, static () => new() { Address = 0 });

    private static readonly DummyEntityPool<List<IUserCmd>> _usercmdsListPool =
        new(WarmPoolSize, static () => new(32));
}
