using SwiftlyS2.Shared.SchemaDefinitions;

namespace SwiftlyS2.Core.SchemaDefinitions;

internal partial class CCSObserverPawnImpl : CCSObserverPawn
{
    private CCSObserver_ObserverServicesImpl? _csObserverServicesInstance;
    private CCSObserver_MovementServicesImpl? _csMovementServicesInstance;
    private CCSObserver_CameraServicesImpl? _csCameraServicesInstance;
    private CCSObserver_UseServicesImpl? _csUseServicesInstance;

    public new CCSObserver_ObserverServices? ObserverServices {
        get {
            var baseSvc = base.ObserverServices;
            if (baseSvc is null) return null;
            var inst = _csObserverServicesInstance ??= new CCSObserver_ObserverServicesImpl(0);
            inst.DangerousSetHandle(baseSvc.Address);
            return inst;
        }
    }

    public new CCSObserver_MovementServices? MovementServices {
        get {
            var baseSvc = base.MovementServices;
            if (baseSvc is null) return null;
            var inst = _csMovementServicesInstance ??= new CCSObserver_MovementServicesImpl(0);
            inst.DangerousSetHandle(baseSvc.Address);
            return inst;
        }
    }

    public new CCSObserver_CameraServices? CameraServices {
        get {
            var baseSvc = base.CameraServices;
            if (baseSvc is null) return null;
            var inst = _csCameraServicesInstance ??= new CCSObserver_CameraServicesImpl(0);
            inst.DangerousSetHandle(baseSvc.Address);
            return inst;
        }
    }

    public new CCSObserver_UseServices? UseServices {
        get {
            var baseSvc = base.UseServices;
            if (baseSvc is null) return null;
            var inst = _csUseServicesInstance ??= new CCSObserver_UseServicesImpl(0);
            inst.DangerousSetHandle(baseSvc.Address);
            return inst;
        }
    }
}