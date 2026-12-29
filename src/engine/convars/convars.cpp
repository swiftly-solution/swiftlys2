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

#include "convars.h"
#include <memory/hooks/vfunction.h>

#include <core/interfaces/interfaces.h>
#include <configuration/configuration.h>
#include <context/context.h>
#include <loggingsystem/loggingsystem.h>
#include <network/netmessages/netmessages.h>
#include <public/engine2/serversideclient.h>
#include <public/tier0/recipientfilter.h>
#include <profiler/profiler.h>

#include <optional>
#include <vector>

#include <public/engine2/igameeventsystem.h>
#include <public/networksystem/inetworkmessages.h>

#include <format>

#include "networkbasetypes.pb.h"

#define CONVAR_FLAGS_TO_REMOVE (CVarFlags::HIDDEN | CVarFlags::DEVELOPMENTONLY | CVarFlags::CLIENTDLL)

static bool OnConvarQuery(CServerSideClientBase* client, const CNetMessagePB<CCLCMsg_RespondCvarValue>& msg);
VFunctionHook g_ProcessRespondCvarValueHook(reinterpret_cast<void*>(OnConvarQuery), "engine2", "CServerSideClient", "CServerSideClient::ProcessRespondCvarValue");

static void ChangedConvarCallback(ConVarRefAbstract* ref, CSplitScreenSlot nSlot, const char* pNewValue, const char* pOldValue, [[maybe_unused]] ConVarUserInfoSet_t* userData)
{
    PROFILE_FUNCTION();

    g_ConvarManager.OnConvarChanged(ref, nSlot, pNewValue, pOldValue);
}

static bool OnConvarQuery(CServerSideClientBase* client, const CNetMessagePB<CCLCMsg_RespondCvarValue>& msg)
{
    PROFILE_FUNCTION();

    g_ConvarManager.OnClientQueryCvar(client->GetPlayerSlot().Get(), msg.name(), msg.value());

    PROFILE_PAUSE();

    return reinterpret_cast<bool (*)(CServerSideClientBase*, const CNetMessagePB<CCLCMsg_RespondCvarValue>&)>(g_ProcessRespondCvarValueHook.GetOriginal())(client, msg);
}

template <typename Listeners> static std::vector<typename Listeners::mapped_type> CopyListeners(std::mutex& mutex, const Listeners& listeners)
{
    PROFILE_FUNCTION();

    std::lock_guard<std::mutex> lock(mutex);

    std::vector<typename Listeners::mapped_type> copy;
    copy.reserve(listeners.size());
    for (const auto& [id, listener] : listeners)
        copy.push_back(listener);

    return copy;
}

template <typename T, typename V = T> static void NewConVar(const char* cvar_name, uint64_t flags, const char* help_message, const ConvarValue& defaultValue, const std::optional<ConvarValue>& minValue, const std::optional<ConvarValue>& maxValue)
{
    PROFILE_FUNCTION();

    auto defaultOrZero = static_cast<T>(std::get<V>(defaultValue));

    bool hasMin = minValue.has_value();
    bool hasMax = maxValue.has_value();
    auto min = hasMin ? static_cast<T>(std::get<V>(*minValue)) : defaultOrZero;
    auto max = hasMax ? static_cast<T>(std::get<V>(*maxValue)) : defaultOrZero;

    new CConVar<T>(cvar_name, flags, help_message, defaultOrZero, hasMin, min, hasMax, max);
}

void CConvarManager::Initialize()
{
    PROFILE_FUNCTION();

    {
        std::lock_guard<std::mutex> lock(m_mtxListeners);
        m_bShuttingDown = false;
    }

    if (Configuration::GetConfiguration().GetValueOr("core.Unlocker.Convars", false))
    {
        int unlockedConvars = 0;

        for (ConVarRefAbstract ref(ConVarRef((uint16)0)); ref.IsValidRef(); ref = ConVarRefAbstract(ConVarRef(ref.GetAccessIndex() + 1)))
        {
            if (!ref.IsFlagSet(CONVAR_FLAGS_TO_REMOVE))
                continue;

            ref.RemoveFlags(CONVAR_FLAGS_TO_REMOVE);
            unlockedConvars++;
        }

        LoggingSystem::GetLoggingSystem().Info("Unlocker", std::format("Unlocked {} convars.\n", unlockedConvars));
    }

    if (Configuration::GetConfiguration().GetValueOr("core.Unlocker.ConCommands", false))
    {
        int unlockedCommands = 0;

        ConCommandData* data = Context::GetContext().GetCvar()->GetConCommandData(ConCommandRef());
        for (ConCommandRef ref = ConCommandRef((uint16)0); ref.GetRawData() != data; ref = ConCommandRef(ref.GetAccessIndex() + 1))
        {
            if (!ref.IsFlagSet(CONVAR_FLAGS_TO_REMOVE))
                continue;

            ref.RemoveFlags(CONVAR_FLAGS_TO_REMOVE);
            unlockedCommands++;
        }

        LoggingSystem::GetLoggingSystem().Info("Unlocker", std::format("Unlocked {} concommands.\n", unlockedCommands));
    }
}

void CConvarManager::Shutdown()
{
    PROFILE_FUNCTION();

    {
        std::lock_guard<std::mutex> lock(m_mtxListeners);
        m_bShuttingDown = true;
    }

    UpdateChangeCallback();
    UpdateCreationListener();

    if (m_pReplicateMsg && !m_bReplicateMsgInUse.exchange(true, std::memory_order_acquire))
    {
        delete m_pReplicateMsg;
        m_pReplicateMsg = nullptr;
        m_bReplicateMsgInUse.store(false, std::memory_order_release);
    }
}

void CConvarManager::QueryClientConvar(int playerid, const std::string& cvar_name)
{
    PROFILE_FUNCTION();

    auto* netmsg = m_pGetCvarNetMsg.load(std::memory_order_acquire);
    if (!netmsg) [[unlikely]]
    {
        netmsg = Context::GetContext().GetNetworkMessages()->FindNetworkMessagePartial("GetCvarValue");
        if (!netmsg)
            return;
        m_pGetCvarNetMsg.store(netmsg, std::memory_order_release);
    }

    auto msg = netmsg->AllocateMessage()->ToPB<CSVCMsg_GetCvarValue>();

    msg->set_cvar_name(cvar_name);

    {
        ScopedBypassPostEventAbstractHook bypass;
        CSingleUserRecipientFilter filter(playerid);
        Context::GetContext().GetGameEventSystem()->PostEventAbstract(-1, false, &filter, netmsg, msg, 0);
    }

    delete msg;
}

void CConvarManager::ReplicateConvar(const char* cvar_name, const char* value, uint64_t player_mask)
{
    PROFILE_FUNCTION();

    if (!cvar_name || !value || player_mask == 0)
        return;

    auto* netmsg = m_pSetConVarNetMsg.load(std::memory_order_acquire);
    if (!netmsg) [[unlikely]]
    {
        netmsg = Context::GetContext().GetNetworkMessages()->FindNetworkMessageById(net_SetConVar);
        if (!netmsg)
            return;
        m_pSetConVarNetMsg.store(netmsg, std::memory_order_release);
    }

    CNetMessagePB<CNETMsg_SetConVar>* msg = nullptr;
    const bool acquiredReusable = !m_bReplicateMsgInUse.exchange(true, std::memory_order_acquire);
    if (acquiredReusable)
    {
        if (!m_pReplicateMsg) [[unlikely]]
        {
            m_pReplicateMsg = netmsg->AllocateMessage()->ToPB<CNETMsg_SetConVar>();
        }
        msg = m_pReplicateMsg;
    }
    else
    {
        msg = netmsg->AllocateMessage()->ToPB<CNETMsg_SetConVar>();
    }

    auto* convars = msg->mutable_convars();
    CMsg_CVars_CVar* entry = convars->cvars_size() > 0 ? convars->mutable_cvars(0) : convars->add_cvars();
    entry->set_name(cvar_name);
    entry->set_value(value);

    CRecipientFilter filter;
    *reinterpret_cast<uint64_t*>(const_cast<uint32_t*>(filter.GetRecipients().Base())) = player_mask;

    {
        ScopedBypassPostEventAbstractHook bypass;
        Context::GetContext().GetGameEventSystem()->PostEventAbstract(-1, false, &filter, netmsg, msg, 0);
    }

    if (acquiredReusable)
    {
        m_bReplicateMsgInUse.store(false, std::memory_order_release);
    }
    else
    {
        delete msg;
    }
}

int CConvarManager::AddQueryClientCvarCallback(std::function<void(int, std::string, std::string)> callback)
{
    PROFILE_FUNCTION();

    std::lock_guard<std::mutex> lock(m_mtxQueryCallbacks);

    m_queryCallbacks[++m_lastQueryCallbackId] = std::move(callback);
    return m_lastQueryCallbackId;
}

void CConvarManager::OnClientQueryCvar(int playerid, const std::string& cvar_name, const std::string& cvar_value)
{
    PROFILE_FUNCTION();

    for (const auto& callback : CopyListeners(m_mtxQueryCallbacks, m_queryCallbacks))
        callback(playerid, cvar_name, cvar_value);
}

void CConvarManager::OnConvarChanged(ConVarRefAbstract* ref, CSplitScreenSlot slot, const char* new_value, const char* old_value)
{
    PROFILE_FUNCTION();

    for (const auto& listener : CopyListeners(m_mtxListeners, m_changeListeners))
        listener(ref->GetName(), slot.Get(), new_value, old_value);
}

void CConvarManager::OnConVarCreated(ConVarRefAbstract* pNewCvar)
{
    PROFILE_FUNCTION();

    for (const auto& listener : CopyListeners(m_mtxListeners, m_convarCreatedListeners))
        listener(pNewCvar->GetName());
}

void CConvarManager::OnConCommandCreated(ConCommand* pNewCommand)
{
    PROFILE_FUNCTION();

    for (const auto& listener : CopyListeners(m_mtxListeners, m_conCommandCreatedListeners))
        listener(pNewCommand->GetName());
}

static bool IsSupportedConvarType(EConVarType type) noexcept
{
    switch (type)
    {
    case EConVarType_Int16:
    case EConVarType_UInt16:
    case EConVarType_Int32:
    case EConVarType_UInt32:
    case EConVarType_Int64:
    case EConVarType_UInt64:
    case EConVarType_Bool:
    case EConVarType_Float32:
    case EConVarType_Float64:
    case EConVarType_Color:
    case EConVarType_Vector2:
    case EConVarType_Vector3:
    case EConVarType_Vector4:
    case EConVarType_Qangle:
    case EConVarType_String:
        return true;
    default:
        return false;
    }
}

void CConvarManager::CreateConvar(const std::string& cvar_name, EConVarType type, uint64_t flags, const char* help_message, const ConvarValue& defaultValue, const std::optional<ConvarValue>& minValue, const std::optional<ConvarValue>& maxValue)
{
    PROFILE_FUNCTION();

    if (!IsSupportedConvarType(type))
        return;

    ConVarRefAbstract cvar(cvar_name.c_str());
    if (cvar.IsValidRef())
        return;

    const char* persistentName = nullptr;
    const char* persistentHelp = nullptr;
    {
        std::lock_guard<std::mutex> lock(m_mtxConvars);
        auto& stored = m_ownedConvarStrings.emplace_back(OwnedConvarStrings{ cvar_name, help_message ? help_message : "" });
        persistentName = stored.name.c_str();
        persistentHelp = stored.help.c_str();
    }

#define CREATE_CONVAR(data_type, variant_type) NewConVar<data_type, variant_type>(persistentName, flags, persistentHelp, defaultValue, minValue, maxValue)

    switch (type)
    {
    case EConVarType_Int16:
        CREATE_CONVAR(int16, int16);
        break;
    case EConVarType_UInt16:
        CREATE_CONVAR(uint16, uint16);
        break;
    case EConVarType_Int32:
        CREATE_CONVAR(int32, int32);
        break;
    case EConVarType_UInt32:
        CREATE_CONVAR(uint32, uint32);
        break;
    case EConVarType_Int64:
        CREATE_CONVAR(int64, int64_t);
        break;
    case EConVarType_UInt64:
        CREATE_CONVAR(uint64, uint64_t);
        break;
    case EConVarType_Bool:
        CREATE_CONVAR(bool, bool);
        break;
    case EConVarType_Float32:
        CREATE_CONVAR(float, float);
        break;
    case EConVarType_Float64:
        CREATE_CONVAR(double, double);
        break;
    case EConVarType_Color:
        CREATE_CONVAR(Color, Color);
        break;
    case EConVarType_Vector2:
        CREATE_CONVAR(Vector2D, Vector2D);
        break;
    case EConVarType_Vector3:
        CREATE_CONVAR(Vector, Vector);
        break;
    case EConVarType_Vector4:
        CREATE_CONVAR(Vector4D, Vector4D);
        break;
    case EConVarType_Qangle:
        CREATE_CONVAR(QAngle, QAngle);
        break;
    case EConVarType_String:
        new CConVar<CUtlString>(persistentName, flags, persistentHelp, CUtlString(std::get<std::string>(defaultValue).c_str()));
        break;
    default:
        break;
    }

#undef CREATE_CONVAR
}

ConVarRefAbstract& CConvarManager::GetConvarRef(const char* cvar_name)
{
    PROFILE_FUNCTION();

    std::lock_guard<std::mutex> lock(m_mtxConvars);

    auto it = m_convarRefs.find(std::string_view(cvar_name));
    if (it == m_convarRefs.end())
        return m_convarRefs.emplace(cvar_name, ConVarRefAbstract(cvar_name)).first->second;

    if (!it->second.IsValidRef())
        it->second = ConVarRefAbstract(cvar_name);

    return it->second;
}

/*

it feels so good to not make "#define private public" stuff

some people don't even want to look through all the fields and just go to the shortest way

*/

uint64_t CConvarManager::AddGlobalChangeListener(std::function<void(const char*, int, const char*, const char*)> callback)
{
    PROFILE_FUNCTION();

    uint64_t id;
    {
        std::lock_guard<std::mutex> lock(m_mtxListeners);
        id = ++m_lastListenerId;
        m_changeListeners[id] = std::move(callback);
    }

    UpdateChangeCallback();
    return id;
}

void CConvarManager::RemoveGlobalChangeListener(uint64_t callback_id)
{
    PROFILE_FUNCTION();

    {
        std::lock_guard<std::mutex> lock(m_mtxListeners);
        m_changeListeners.erase(callback_id);
    }

    UpdateChangeCallback();
}

uint64_t CConvarManager::AddConvarCreatedListener(std::function<void(const char*)> callback)
{
    PROFILE_FUNCTION();

    uint64_t id;
    {
        std::lock_guard<std::mutex> lock(m_mtxListeners);
        id = ++m_lastListenerId;
        m_convarCreatedListeners[id] = std::move(callback);
    }

    UpdateCreationListener();
    return id;
}

void CConvarManager::RemoveConvarCreatedListener(uint64_t callback_id)
{
    PROFILE_FUNCTION();

    {
        std::lock_guard<std::mutex> lock(m_mtxListeners);
        m_convarCreatedListeners.erase(callback_id);
    }

    UpdateCreationListener();
}

uint64_t CConvarManager::AddConCommandCreatedListener(std::function<void(const char*)> callback)
{
    PROFILE_FUNCTION();

    uint64_t id;
    {
        std::lock_guard<std::mutex> lock(m_mtxListeners);
        id = ++m_lastListenerId;
        m_conCommandCreatedListeners[id] = std::move(callback);
    }

    UpdateCreationListener();
    return id;
}

void CConvarManager::RemoveConCommandCreatedListener(uint64_t callback_id)
{
    PROFILE_FUNCTION();

    {
        std::lock_guard<std::mutex> lock(m_mtxListeners);
        m_conCommandCreatedListeners.erase(callback_id);
    }

    UpdateCreationListener();
}

void CConvarManager::UpdateChangeCallback()
{
    PROFILE_FUNCTION();

    std::unique_lock<std::mutex> lock(m_mtxListeners);
    if (m_bUpdatingChangeCallback)
        return;
    if ((!m_bShuttingDown && !m_changeListeners.empty()) == m_bChangeCallbackInstalled)
        return;
    m_bUpdatingChangeCallback = true;
    try
    {
        while ((!m_bShuttingDown && !m_changeListeners.empty()) != m_bChangeCallbackInstalled)
        {
            const bool install = !m_bShuttingDown && !m_changeListeners.empty();
            lock.unlock();
            if (install)
                Context::GetContext().GetCvar()->InstallGlobalChangeCallback(ChangedConvarCallback);
            else
                Context::GetContext().GetCvar()->RemoveGlobalChangeCallback(ChangedConvarCallback);
            lock.lock();
            m_bChangeCallbackInstalled = install;
        }
        m_bUpdatingChangeCallback = false;
    }
    catch (...)
    {
        if (!lock.owns_lock())
            lock.lock();
        m_bUpdatingChangeCallback = false;
        throw;
    }
}

void CConvarManager::UpdateCreationListener()
{
    PROFILE_FUNCTION();

    std::unique_lock<std::mutex> lock(m_mtxListeners);
    if (m_bUpdatingCreationListener)
        return;
    if ((!m_bShuttingDown && (!m_convarCreatedListeners.empty() || !m_conCommandCreatedListeners.empty())) == m_bCreationListenerInstalled)
        return;
    m_bUpdatingCreationListener = true;
    try
    {
        while ((!m_bShuttingDown && (!m_convarCreatedListeners.empty() || !m_conCommandCreatedListeners.empty())) != m_bCreationListenerInstalled)
        {
            const bool install = !m_bShuttingDown && (!m_convarCreatedListeners.empty() || !m_conCommandCreatedListeners.empty());
            lock.unlock();
            if (install)
                Context::GetContext().GetCvar()->RegisterCreationListeners(this);
            else
                Context::GetContext().GetCvar()->RemoveCreationListeners(this);
            lock.lock();
            m_bCreationListenerInstalled = install;
        }
        m_bUpdatingCreationListener = false;
    }
    catch (...)
    {
        if (!lock.owns_lock())
            lock.lock();
        m_bUpdatingCreationListener = false;
        throw;
    }
}
