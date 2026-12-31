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

#include "manager.h"

#include <loggingsystem/loggingsystem.h>
#include <profiler/profiler.h>

#include <format>
#include <vector>

static std::vector<IManagedHook*>* g_pManagedHooks = nullptr;

static bool g_bHooksInitialized = false;

void RegisterManagedHook(IManagedHook* hook)
{
    PROFILE_FUNCTION();

    if (!g_pManagedHooks)
        g_pManagedHooks = new std::vector<IManagedHook*>();

    g_pManagedHooks->push_back(hook);
}

void UnregisterManagedHook(IManagedHook* hook)
{
    PROFILE_FUNCTION();

    if (!g_pManagedHooks) return;

    std::erase(*g_pManagedHooks, hook);
}

FunctionHook* HooksManager::CreateFunctionHook()
{
    PROFILE_FUNCTION();

    return new FunctionHook();
}

VFunctionHook* HooksManager::CreateVFunctionHook()
{
    PROFILE_FUNCTION();

    return new VFunctionHook();
}

MFunctionHook* HooksManager::CreateMFunctionHook()
{
    PROFILE_FUNCTION();

    return new MFunctionHook();
}

void HooksManager::DestroyFunctionHook(FunctionHook* hook)
{
    PROFILE_FUNCTION();

    delete hook;
}

void HooksManager::DestroyVFunctionHook(VFunctionHook* hook)
{
    PROFILE_FUNCTION();

    delete hook;
}

void HooksManager::DestroyMFunctionHook(MFunctionHook* hook)
{
    PROFILE_FUNCTION();

    delete hook;
}

void HooksManager::Initialize()
{
    PROFILE_FUNCTION();

    if (g_bHooksInitialized) return;
    g_bHooksInitialized = true;

    if (!g_pManagedHooks) return;

    for (auto* hook : *g_pManagedHooks)
    {
        if (!hook->Install())
            LoggingSystem::GetLoggingSystem().Warning("Hooks", std::format("Couldn't install the hook '{}'.\n", hook->GetName()));
    }
}

void HooksManager::Shutdown()
{
    PROFILE_FUNCTION();

    if (!g_bHooksInitialized) return;
    g_bHooksInitialized = false;

    if (!g_pManagedHooks) return;

    for (auto it = g_pManagedHooks->rbegin(); it != g_pManagedHooks->rend(); ++it)
        (*it)->Uninstall();

    delete g_pManagedHooks;
    g_pManagedHooks = nullptr;
}

HooksManager& HooksManager::GetHooksManager()
{
    static HooksManager manager;
    return manager;
}
