using System.Runtime.CompilerServices;
using SwiftlyS2.Shared.Services;
using SwiftlyS2.Core.AttributeParsers;

namespace SwiftlyS2.Core.Services;

internal class RegistratorService : IRegistratorService
{
    private readonly SwiftlyCore core;
    private readonly ConditionalWeakTable<object, object> registered = [];

    public RegistratorService( SwiftlyCore core )
    {
        this.core = core;
    }

    public void Register( object instance )
    {
        ArgumentNullException.ThrowIfNull(instance);

        if (!registered.TryAdd(instance, instance)) return;

        core.CommandService.ParseFromObject(instance);
        core.EventSubscriber.ParseFromObject(instance);
        core.GameEventService.ParseFromObject(instance);
        core.NetMessageService.ParseFromObject(instance);
        core.EntitySystemService.ParseFromObject(instance);
        core.GameHooksService.ParseFromObject(instance);
    }
}
