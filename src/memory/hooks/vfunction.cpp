/************************************************************************************************
 *  SwiftlyS2 is a scripting framework for Source2-based games.
 *  Copyright (C) 2023-2026 Swiftly Solution SRL via Sava Andrei-Sebastian and it's contributors
 *
 *  This program is free software: you can redistribute it and/or modify
 *  it under the terms of the GNU General Public License as published by
 *  the Free Software Foundation, either version 3 of the License, or
 *  (at your option) any later version.
 *
 *  This program is distributed in the hope that it will be useful,
 *  but WITHOUT ANY WARRANTY; without even the implied warranty of
 *  MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
 *  GNU General Public License for more details.
 *
 *  You should have received a copy of the GNU General Public License
 *  along with this program.  If not, see <https://www.gnu.org/licenses/>.
 ************************************************************************************************/

#include "vfunction.h"

#include <memory/gamedata/manager.h>
#include <context/context.h>
#include <profiler/profiler.h>

static void* ObjectVtableSlot(void* instance, int index)
{
    return *static_cast<void***>(instance) + index;
}

static void* VtableSlot(void* vtable, int index)
{
    return static_cast<void**>(vtable) + index;
}

VFunctionHook::VFunctionHook(void* callback, std::string moduleName, std::string vtableName, std::string offsetName)
    : m_sName(offsetName), m_bManaged(true)
{
    PROFILE_FUNCTION();

    m_fnResolve = [this, callback, moduleName = std::move(moduleName), vtableName = std::move(vtableName), offsetName = std::move(offsetName)] {
        void* vtable = nullptr;
        Context::GetContext().GetS2BinLib()->FindVtable(moduleName.c_str(), vtableName.c_str(), &vtable);
        if (!vtable) return;

        SetHookFunction(vtable, GameDataManager::GetGameDataManager().GetOffsets().Fetch(offsetName), callback, true);
    };
    RegisterManagedHook(this);
}

VFunctionHook::VFunctionHook(void* callback, std::string interfaceName, std::string offsetName)
    : m_sName(offsetName), m_bManaged(true)
{
    PROFILE_FUNCTION();

    m_fnResolve = [this, callback, interfaceName = std::move(interfaceName), offsetName = std::move(offsetName)] {
        SetHookFunction(Context::GetContext().GetInterface(interfaceName), GameDataManager::GetGameDataManager().GetOffsets().Fetch(offsetName), callback, false);
    };
    RegisterManagedHook(this);
}

VFunctionHook::VFunctionHook(void* callback, std::function<void*()> instanceResolver, std::string offsetName)
    : m_sName(offsetName), m_bManaged(true)
{
    PROFILE_FUNCTION();

    m_fnResolve = [this, callback, instanceResolver = std::move(instanceResolver), offsetName = std::move(offsetName)] {
        SetHookFunction(instanceResolver(), GameDataManager::GetGameDataManager().GetOffsets().Fetch(offsetName), callback, false);
    };
    RegisterManagedHook(this);
}

VFunctionHook::~VFunctionHook()
{
    PROFILE_FUNCTION();

    if (m_bManaged)
        UnregisterManagedHook(this);
}

bool VFunctionHook::Install()
{
    PROFILE_FUNCTION();

    if (!m_bManaged) return false;
    if (m_oHook) return true;

    m_fnResolve();
    if (!m_oHook) return false;

    Enable();
    return true;
}

void VFunctionHook::Uninstall()
{
    PROFILE_FUNCTION();

    Disable();
    m_oHook.reset();
}

const char* VFunctionHook::GetName() const
{
    PROFILE_FUNCTION();

    return m_sName.c_str();
}

void VFunctionHook::SetHookFunction(void* instance, int index, void* callback, bool is_vtable)
{
    PROFILE_FUNCTION();

    if (!instance) return;

    void* trampoline_addr = nullptr;
    Context::GetContext().GetS2BinLib()->InstallTrampoline(is_vtable ? VtableSlot(instance, index) : ObjectVtableSlot(instance, index), &trampoline_addr);
    if (!trampoline_addr) return;

    m_oHook = safetyhook::create_inline(trampoline_addr, callback, safetyhook::InlineHook::Flags::StartDisabled);
}

void VFunctionHook::Enable()
{
    PROFILE_FUNCTION();

    if (!m_oHook || m_oHook.enabled()) return;

    (void)m_oHook.enable();
}

void VFunctionHook::Disable()
{
    PROFILE_FUNCTION();

    if (!m_oHook || !m_oHook.enabled()) return;

    (void)m_oHook.disable();
}

void* VFunctionHook::GetOriginal()
{
    PROFILE_FUNCTION();

    return reinterpret_cast<void*>(m_oHook.trampoline().address());
}
