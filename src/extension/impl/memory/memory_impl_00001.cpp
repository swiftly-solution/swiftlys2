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

#include "memory_impl_00001.h"

#include <core/interfaces/interfaces.h>
#include <context/context.h>
#include <profiler/profiler.h>
#include <limits>

namespace
{

sw_status alloc(
    const sw_memory_00001* self,
    uint64_t size,
    void** pointer_out
)
{
    PROFILE_FUNCTION();

    if (!self || !pointer_out)
        return SW_E_INVALID_ARG;

    *pointer_out = MemoryAllocator::GetMemoryAllocator().Alloc(size);
    if (!*pointer_out)
        return SW_E_FAILED;
    return SW_OK;
}

sw_status free(
    const sw_memory_00001* self,
    void* pointer
)
{
    PROFILE_FUNCTION();

    if (!self)
        return SW_E_INVALID_ARG;

    MemoryAllocator::GetMemoryAllocator().Free(pointer);
    return SW_OK;
}

sw_status resize(
    const sw_memory_00001* self,
    void* pointer,
    uint64_t new_size,
    void** pointer_out
)
{
    PROFILE_FUNCTION();

    if (!self || !pointer_out)
        return SW_E_INVALID_ARG;

    *pointer_out = MemoryAllocator::GetMemoryAllocator().Resize(pointer, new_size);
    return SW_OK;
}

sw_status hook_address(
    const sw_memory_00001* self,
    void* address,
    void* hook_callback,
    sw_hook_handle* handle_out,
    void** original_out
)
{
    PROFILE_FUNCTION();

    if (!self || !address || !hook_callback || !handle_out || !original_out)
        return SW_E_INVALID_ARG;

    *handle_out = nullptr;
    *original_out = nullptr;

    auto hook = HooksManager::GetHooksManager().CreateFunctionHook();
    if (!hook)
        return SW_E_FAILED;
    hook->SetHookFunction(address, hook_callback);

    void* original = hook->GetOriginal();
    if (!original)
    {
        HooksManager::GetHooksManager().DestroyFunctionHook(hook);
        return SW_E_FAILED;
    }

    hook->Enable();

    *handle_out = hook;
    *original_out = original;
    return SW_OK;
}

sw_status unhook_address(
    const sw_memory_00001* self,
    const sw_hook_handle handle
)
{
    PROFILE_FUNCTION();

    if (!self || !handle)
        return SW_E_INVALID_ARG;

    FunctionHook* hook = reinterpret_cast<FunctionHook*>(const_cast<sw_hook_handle>(handle));

    hook->Disable();
    HooksManager::GetHooksManager().DestroyFunctionHook(hook);
    return SW_OK;
}

sw_status hook_vtable(
    const sw_memory_00001* self,
    void* vtable,
    uint32_t offset,
    void* hook_callback,
    sw_hook_handle* handle_out,
    void** original_out
)
{
    PROFILE_FUNCTION();

    if (!self || !vtable || offset > static_cast<uint32_t>((std::numeric_limits<int>::max)()) || !hook_callback || !handle_out || !original_out)
        return SW_E_INVALID_ARG;

    *handle_out = nullptr;
    *original_out = nullptr;

    VFunctionHook* hook = HooksManager::GetHooksManager().CreateVFunctionHook();
    if (!hook)
        return SW_E_FAILED;
    hook->SetHookFunction(vtable, offset, hook_callback, true);

    void* original = hook->GetOriginal();
    if (!original)
    {
        HooksManager::GetHooksManager().DestroyVFunctionHook(hook);
        return SW_E_FAILED;
    }

    hook->Enable();

    *handle_out = hook;
    *original_out = original;
    return SW_OK;
}

sw_status unhook_vtable(
    const sw_memory_00001* self,
    const sw_hook_handle handle
)
{
    PROFILE_FUNCTION();

    if (!self || !handle)
        return SW_E_INVALID_ARG;

    VFunctionHook* hook = reinterpret_cast<VFunctionHook*>(const_cast<sw_hook_handle>(handle));

    hook->Disable();
    HooksManager::GetHooksManager().DestroyVFunctionHook(hook);
    return SW_OK;
}

sw_status gamedata_resolve_signature(
    const sw_memory_00001* self,
    const char* name,
    void** address_out
)
{
    PROFILE_FUNCTION();

    if (!self || !name || !address_out)
        return SW_E_INVALID_ARG;

    if (!GameDataManager::GetGameDataManager().GetSignatures().Exists(name))
        return SW_E_INVALID_ARG;

    void* result = GameDataManager::GetGameDataManager().GetSignatures().Fetch(name);
    *address_out = result;
    if (!result)
        return SW_E_FAILED;

    return SW_OK;
}

sw_status gamedata_get_offset(
    const sw_memory_00001* self,
    const char* name,
    uint32_t* offset_out
)
{
    PROFILE_FUNCTION();

    if (!self || !name || !offset_out)
        return SW_E_INVALID_ARG;

    if (!GameDataManager::GetGameDataManager().GetOffsets().Exists(name))
        return SW_E_INVALID_ARG;

    uint32_t result = GameDataManager::GetGameDataManager().GetOffsets().Fetch(name);
    *offset_out = result;

    return SW_OK;
}

sw_status resolve_signature(
    const sw_memory_00001* self,
    const char* library,
    const char* pattern,
    void** address_out
)
{
    PROFILE_FUNCTION();

    if (!self || !library || !pattern || !address_out)
        return SW_E_INVALID_ARG;

    auto err = Context::GetContext().GetS2BinLib()->PatternScan(library, pattern, address_out);
    if (err)
        return SW_E_FAILED;
    if (!*address_out)
        return SW_E_FAILED;

    return SW_OK;
}

sw_status find_vtable(
    const sw_memory_00001* self,
    const char* library,
    const char* vtable,
    void** address_out
)
{
    PROFILE_FUNCTION();

    if (!self || !library || !vtable || !address_out)
        return SW_E_INVALID_ARG;

    auto err = Context::GetContext().GetS2BinLib()->FindVtable(library, vtable, address_out);

    if (err)
        return SW_E_FAILED;
    if (!*address_out)
        return SW_E_FAILED;

    return SW_OK;
}

sw_status get_valve_interface(
    const sw_memory_00001* self,
    const char* interface_name,
    sw_ptr_out interface_out
)
{
    PROFILE_FUNCTION();

    if (!self || !interface_name || !interface_out)
        return SW_E_INVALID_ARG;

    *interface_out = Context::GetContext().GetInterface(interface_name);
    if (!*interface_out)
        return SW_E_FAILED;

    return SW_OK;
}

}

SwMemoryImpl00001 g_SwMemoryImpl00001{
    .api = {
        .alloc = alloc,
        .free = free,
        .resize = resize,
        .hook_address = hook_address,
        .unhook_address = unhook_address,
        .hook_vtable = hook_vtable,
        .unhook_vtable = unhook_vtable,
        .gamedata_resolve_signature = gamedata_resolve_signature,
        .gamedata_get_offset = gamedata_get_offset,
        .resolve_signature = resolve_signature,
        .find_vtable = find_vtable,
        .get_valve_interface = get_valve_interface
    }
};
