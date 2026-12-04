using SwiftlyS2.Shared.SchemaDefinitions;

namespace SwiftlyS2.Core.SchemaDefinitions;

internal partial class CCSPlayerPawnImpl : CCSPlayerPawn
{
    private CCSPlayer_WeaponServicesImpl? _csWeaponServicesInstance;
    private CCSPlayer_ItemServicesImpl? _csItemServicesInstance;
    private CCSPlayer_UseServicesImpl? _csUseServicesInstance;
    private CCSPlayer_WaterServicesImpl? _csWaterServicesInstance;
    private CCSPlayer_MovementServicesImpl? _csMovementServicesInstance;
    private CCSPlayer_CameraServicesImpl? _csCameraServicesInstance;

    public new CCSPlayer_WeaponServices? WeaponServices {
        get {
            var baseSvc = base.WeaponServices;
            if (baseSvc is null) return null;
            var inst = _csWeaponServicesInstance ??= new CCSPlayer_WeaponServicesImpl(0);
            inst.DangerousSetHandle(baseSvc.Address);
            return inst;
        }
    }

    public new CCSPlayer_ItemServices? ItemServices {
        get {
            var baseSvc = base.ItemServices;
            if (baseSvc is null) return null;
            var inst = _csItemServicesInstance ??= new CCSPlayer_ItemServicesImpl(0);
            inst.DangerousSetHandle(baseSvc.Address);
            return inst;
        }
    }

    public new CCSPlayer_UseServices? UseServices {
        get {
            var baseSvc = base.UseServices;
            if (baseSvc is null) return null;
            var inst = _csUseServicesInstance ??= new CCSPlayer_UseServicesImpl(0);
            inst.DangerousSetHandle(baseSvc.Address);
            return inst;
        }
    }

    public new CCSPlayer_WaterServices? WaterServices {
        get {
            var baseSvc = base.WaterServices;
            if (baseSvc is null) return null;
            var inst = _csWaterServicesInstance ??= new CCSPlayer_WaterServicesImpl(0);
            inst.DangerousSetHandle(baseSvc.Address);
            return inst;
        }
    }

    public new CCSPlayer_MovementServices? MovementServices {
        get {
            var baseSvc = base.MovementServices;
            if (baseSvc is null) return null;
            var inst = _csMovementServicesInstance ??= new CCSPlayer_MovementServicesImpl(0);
            inst.DangerousSetHandle(baseSvc.Address);
            return inst;
        }
    }

    public new CCSPlayer_CameraServices? CameraServices {
        get {
            var baseSvc = base.CameraServices;
            if (baseSvc is null) return null;
            var inst = _csCameraServicesInstance ??= new CCSPlayer_CameraServicesImpl(0);
            inst.DangerousSetHandle(baseSvc.Address);
            return inst;
        }
    }
}