using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.Scheduler;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Shared.SchemaDefinitions;
using SwiftlyS2.Shared.Schemas;

namespace SwiftlyS2.Core.SchemaDefinitions;

internal partial class CPlayer_WeaponServicesImpl
{
    public void DropWeapon( CBasePlayerWeapon weapon )
    {
        NativeBinding.ThrowIfNonMainThread();
        unsafe
        {
            GameFunctions.CCSPlayer_WeaponServices_DropWeapon(Address, weapon.Address, null);
        }
    }

    public void DropWeapon( CBasePlayerWeapon weapon, Vector momentum )
    {
        NativeBinding.ThrowIfNonMainThread();
        unsafe
        {
            GameFunctions.CCSPlayer_WeaponServices_DropWeapon(Address, weapon.Address, &momentum);
        }
    }

    public void RemoveWeapon( CBasePlayerWeapon weapon )
    {
        NativeBinding.ThrowIfNonMainThread();
        unsafe
        {
            GameFunctions.CCSPlayer_WeaponServices_DropWeapon(Address, weapon.Address, null);
        }
        weapon.Despawn();
    }

    public void SelectWeapon( CBasePlayerWeapon weapon )
    {
        NativeBinding.ThrowIfNonMainThread();
        GameFunctions.CCSPlayer_WeaponServices_SelectWeapon(Address, weapon.Address);
    }

    public void DropWeaponBySlot( gear_slot_t slot )
    {
        NativeBinding.ThrowIfNonMainThread();
        MyWeapons.ToList().ForEach(weapon =>
        {
            if (weapon.Value?.As<CCSWeaponBase>().WeaponBaseVData.GearSlot == slot)
            {
                DropWeapon(weapon.Value);
            }
        });
    }

    public void DropWeaponBySlot( gear_slot_t slot, Vector momentum )
    {
        NativeBinding.ThrowIfNonMainThread();
        MyWeapons.ToList().ForEach(weapon =>
        {
            if (weapon.Value?.As<CCSWeaponBase>().WeaponBaseVData.GearSlot == slot)
            {
                DropWeapon(weapon.Value, momentum);
            }
        });
    }

    public void RemoveWeaponBySlot( gear_slot_t slot )
    {
        NativeBinding.ThrowIfNonMainThread();
        MyWeapons.ToList().ForEach(weapon =>
        {
            var basePlayerWeapon = weapon.Value;
            if (basePlayerWeapon == null || !basePlayerWeapon.IsValid) return;

            var weaponBase = basePlayerWeapon.As<CCSWeaponBase>();
            if (weaponBase.WeaponBaseVData.GearSlot == slot)
            {
                RemoveWeapon(basePlayerWeapon);
            }
        });
    }

    public void SelectWeaponBySlot( gear_slot_t slot )
    {
        NativeBinding.ThrowIfNonMainThread();
        MyWeapons.ToList().ForEach(weapon =>
        {
            if (weapon.Value?.As<CCSWeaponBase>().WeaponBaseVData.GearSlot == slot)
            {
                SelectWeapon(weapon.Value);
                return;
            }
        });
    }

    public void DropWeaponByDesignerName( string designerName )
    {
        NativeBinding.ThrowIfNonMainThread();
        MyWeapons.ToList().ForEach(weapon =>
        {
            if (weapon.Value?.DesignerName == designerName)
            {
                DropWeapon(weapon.Value);
            }
        });
    }

    public void DropWeaponByDesignerName( string designerName, Vector momentum )
    {
        NativeBinding.ThrowIfNonMainThread();
        MyWeapons.ToList().ForEach(weapon =>
        {
            if (weapon.Value?.DesignerName == designerName)
            {
                DropWeapon(weapon.Value, momentum);
            }
        });
    }

    public void RemoveWeaponByDesignerName( string designerName )
    {
        NativeBinding.ThrowIfNonMainThread();
        MyWeapons.ToList().ForEach(weapon =>
        {
            if (weapon.Value?.DesignerName == designerName)
            {
                RemoveWeapon(weapon.Value);
            }
        });
    }

    public void SelectWeaponByDesignerName( string designerName )
    {
        NativeBinding.ThrowIfNonMainThread();
        MyWeapons.ToList().ForEach(weapon =>
        {
            if (weapon.Value?.DesignerName == designerName)
            {
                SelectWeapon(weapon.Value);
            }
        });
    }

    public void DropWeaponByClass<T>() where T : class, ISchemaClass<T>
    {
        NativeBinding.ThrowIfNonMainThread();
        var name = T.ClassName;
        if (name == null)
        {
            throw new ArgumentException(
                $"Can't drop weapon with class {typeof(T).Name}, which doesn't have a designer name.");
        }

        DropWeaponByDesignerName(name);
    }

    public void DropWeaponByClass<T>( Vector momentum ) where T : class, ISchemaClass<T>
    {
        NativeBinding.ThrowIfNonMainThread();
        var name = T.ClassName;
        if (name == null)
        {
            throw new ArgumentException(
                $"Can't drop weapon with class {typeof(T).Name}, which doesn't have a designer name.");
        }

        DropWeaponByDesignerName(name, momentum);
    }

    public void RemoveWeaponByClass<T>() where T : class, ISchemaClass<T>
    {
        NativeBinding.ThrowIfNonMainThread();
        var name = T.ClassName;
        if (name == null)
        {
            throw new ArgumentException(
                $"Can't drop weapon with class {typeof(T).Name}, which doesn't have a designer name.");
        }

        RemoveWeaponByDesignerName(name);
    }

    public void SelectWeaponByClass<T>() where T : class, ISchemaClass<T>
    {
        NativeBinding.ThrowIfNonMainThread();
        var name = T.ClassName;
        if (name == null)
        {
            throw new ArgumentException(
                $"Can't drop weapon with class {typeof(T).Name}, which doesn't have a designer name.");
        }

        SelectWeaponByDesignerName(name);
    }

    public Task DropWeaponAsync( CBasePlayerWeapon weapon )
    {
        return SchedulerManager.QueueOrNow((self: this, weapon), static s => s.self.DropWeapon(s.weapon));
    }

    public Task DropWeaponAsync( CBasePlayerWeapon weapon, Vector momentum )
    {
        return SchedulerManager.QueueOrNow((self: this, weapon, momentum), static s => s.self.DropWeapon(s.weapon, s.momentum));
    }

    public Task RemoveWeaponAsync( CBasePlayerWeapon weapon )
    {
        return SchedulerManager.QueueOrNow((self: this, weapon), static s => s.self.RemoveWeapon(s.weapon));
    }

    public Task SelectWeaponAsync( CBasePlayerWeapon weapon )
    {
        return SchedulerManager.QueueOrNow((self: this, weapon), static s => s.self.SelectWeapon(s.weapon));
    }

    public Task DropWeaponBySlotAsync( gear_slot_t slot )
    {
        return SchedulerManager.QueueOrNow((self: this, slot), static s => s.self.DropWeaponBySlot(s.slot));
    }

    public Task DropWeaponBySlotAsync( gear_slot_t slot, Vector momentum )
    {
        return SchedulerManager.QueueOrNow((self: this, slot, momentum), static s => s.self.DropWeaponBySlot(s.slot, s.momentum));
    }

    public Task RemoveWeaponBySlotAsync( gear_slot_t slot )
    {
        return SchedulerManager.QueueOrNow((self: this, slot), static s => s.self.RemoveWeaponBySlot(s.slot));
    }

    public Task SelectWeaponBySlotAsync( gear_slot_t slot )
    {
        return SchedulerManager.QueueOrNow((self: this, slot), static s => s.self.SelectWeaponBySlot(s.slot));
    }

    public Task DropWeaponByDesignerNameAsync( string designerName )
    {
        return SchedulerManager.QueueOrNow((self: this, designerName), static s => s.self.DropWeaponByDesignerName(s.designerName));
    }

    public Task DropWeaponByDesignerNameAsync( string designerName, Vector momentum )
    {
        return SchedulerManager.QueueOrNow((self: this, designerName, momentum), static s => s.self.DropWeaponByDesignerName(s.designerName, s.momentum));
    }

    public Task RemoveWeaponByDesignerNameAsync( string designerName )
    {
        return SchedulerManager.QueueOrNow((self: this, designerName), static s => s.self.RemoveWeaponByDesignerName(s.designerName));
    }

    public Task SelectWeaponByDesignerNameAsync( string designerName )
    {
        return SchedulerManager.QueueOrNow((self: this, designerName), static s => s.self.SelectWeaponByDesignerName(s.designerName));
    }

    public Task DropWeaponByClassAsync<T>() where T : class, ISchemaClass<T>
    {
        return SchedulerManager.QueueOrNow(this, static s => s.DropWeaponByClass<T>());
    }

    public Task DropWeaponByClassAsync<T>( Vector momentum ) where T : class, ISchemaClass<T>
    {
        return SchedulerManager.QueueOrNow((self: this, momentum), static s => s.self.DropWeaponByClass<T>(s.momentum));
    }

    public Task RemoveWeaponByClassAsync<T>() where T : class, ISchemaClass<T>
    {
        return SchedulerManager.QueueOrNow(this, static s => s.RemoveWeaponByClass<T>());
    }

    public Task SelectWeaponByClassAsync<T>() where T : class, ISchemaClass<T>
    {
        return SchedulerManager.QueueOrNow(this, static s => s.SelectWeaponByClass<T>());
    }

    public IEnumerable<CBasePlayerWeapon> MyValidWeapons => MyWeapons.ToList()
        .Where(w => w.IsValid && w.Value != null && w.Value.IsValid).Select(w => w.Value!);
}
