using SwiftlyS2.Core.Events;
using SwiftlyS2.Core.Misc;
using SwiftlyS2.Core.Players;
using SwiftlyS2.Shared.GameHooks;
using SwiftlyS2.Shared.Misc;
using SwiftlyS2.Shared.ProtobufDefinitions;

namespace SwiftlyS2.Core.GameHooks;

internal static partial class GameHooksPublisher
{
    private delegate nint CCSPlayerControllerProcessUsercmds( nint controller, nint userCmds, int numCmds, byte paused, float margin );
    private static readonly int CUserCmdPlatformPadding = RuntimeInfo.IsWindows ? 0x8 : 0x0;
    private static readonly DummyPool<List<CSGOUserCmdPB>> _csgoUserCmdPBListPool = new(WarmPoolSize, static () => new(32));

    internal static Guid HookProcessUsercmds()
    {
        if (_core == null) throw new InvalidOperationException("GameHooksCore is not initialized.");

        var processUsercmdsPtr = _core.GameData.GetSignature("CCSPlayerController::ProcessUserCmd");
        if (processUsercmdsPtr == 0)
            throw new InvalidOperationException("Failed to find signature for CCSPlayerController::ProcessUserCmd.");

        var processUsercmdsUmanagedFunction = _core.Memory.GetUnmanagedFunctionByAddress<CCSPlayerControllerProcessUsercmds>(processUsercmdsPtr);
        return processUsercmdsUmanagedFunction.AddHook(next =>
        {
            return ( controller, userCmds, numCmds, paused, margin ) =>
            {
                var player = PlayerManagerService.ResolvePlayerFromControllerPtr(controller);
                if (player == null) return next()(controller, userCmds, numCmds, paused, margin);

                var cmdsList = _usercmdsListPool.Rent();
                var stride = 144 + CUserCmdPlatformPadding;

                for (var i = 0; i < numCmds; i++)
                {
                    var userCmdImpl = _userCmdPool.Rent();
                    userCmdImpl.Address = userCmds + (i * stride);
                    cmdsList.Add(userCmdImpl);
                }

                var preCtx = new ProcessUsercmdsPreContext {
                    Params = new ProcessUsercmdsParams {
                        Player = player,
                        Usercmds = cmdsList,
                        Paused = paused != 0,
                        Margin = margin
                    }
                };

                if (EventPublisher.ListensToProcessUsercmds)
                {
                    var usercmdsPBList = _csgoUserCmdPBListPool.Rent();
                    for (var i = 0; i < cmdsList.Count; i++)
                        usercmdsPBList.Add(cmdsList[i].CSGOUserCmd);

                    var ev = new OnClientProcessUsercmdsEvent {
                        PlayerId = preCtx.Params.Player.PlayerID,
                        Paused = preCtx.Params.Paused,
                        Margin = preCtx.Params.Margin,
                        Usercmds = usercmdsPBList
                    };
                    EventPublisher.OnClientProcessUsercmds(ref ev);

                    usercmdsPBList.Clear();
                    _csgoUserCmdPBListPool.Return(usercmdsPBList);
                }

                InvokeProcessUsercmdsPre(ref preCtx);
                if (preCtx.HookResult == HookResult.Stop || preCtx.HookResult == HookResult.CancelOriginal)
                {
                    for (var i = 0; i < cmdsList.Count; i++)
                    {
                        var userCmdImpl = (CUserCmd)cmdsList[i];
                        userCmdImpl.Address = 0;
                        _userCmdPool.Return(userCmdImpl);
                    }
                    cmdsList.Clear();
                    _usercmdsListPool.Return(cmdsList);
                    return 0;
                }

                var result = next()(controller, userCmds, numCmds, paused, margin);

                var postCtx = new ProcessUsercmdsPostContext { Params = preCtx.Params };

                InvokeProcessUsercmdsPost(ref postCtx);
                for (var i = 0; i < cmdsList.Count; i++)
                {
                    var userCmdImpl = (CUserCmd)cmdsList[i];
                    userCmdImpl.Address = 0;
                    _userCmdPool.Return(userCmdImpl);
                }
                cmdsList.Clear();
                _usercmdsListPool.Return(cmdsList);
                return result;
            };
        });
    }

    internal static Guid UnhookProcessUsercmds()
    {
        if (_core == null) throw new InvalidOperationException("GameHooksCore is not initialized.");

        if (hookIds.TryGetValue(HookListener.ProcessUsercmds, out var hookId))
        {
            var processUsercmdsPtr = _core.GameData.GetSignature("CCSPlayerController::ProcessUserCmd");
            if (processUsercmdsPtr == 0)
                throw new InvalidOperationException("Failed to find signature for CCSPlayerController::ProcessUserCmd.");

            var processUsercmdsUmanagedFunction = _core.Memory.GetUnmanagedFunctionByAddress<CCSPlayerControllerProcessUsercmds>(processUsercmdsPtr);

            processUsercmdsUmanagedFunction.RemoveHook(hookId);
            return hookId;
        }
        else return Guid.Empty;
    }

    internal static void InvokeProcessUsercmdsPre( ref ProcessUsercmdsPreContext ctx )
    {
        var subs = GetSubscribers(HookListener.ProcessUsercmds);
        for (var i = 0; i < subs.Length; i++)
        {
            subs[i].InvokeProcessUsercmdsPre(ref ctx);
            if (ctx.HookResult == HookResult.Stop || ctx.HookResult == HookResult.Handled) return;
        }
    }

    internal static void InvokeProcessUsercmdsPost( ref ProcessUsercmdsPostContext ctx )
    {
        var subs = GetSubscribers(HookListener.ProcessUsercmds);
        for (var i = 0; i < subs.Length; i++)
        {
            subs[i].InvokeProcessUsercmdsPost(ref ctx);
            if (ctx.HookResult == HookResult.Stop || ctx.HookResult == HookResult.Handled) return;
        }
    }
}
