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

#ifndef src_engine_convars_convars_h
#define src_engine_convars_convars_h

#include <atomic>
#include <deque>
#include <functional>
#include <map>
#include <mutex>
#include <optional>
#include <string>
#include <string_view>
#include <variant>

#include <public/tier0/icvar.h>
#include <public/tier0/convar.h>
#include <public/mathlib/vector2d.h>
#include <public/mathlib/vector.h>
#include <public/mathlib/vector4d.h>

class INetworkMessageInternal;
class CNETMsg_SetConVar;
template <typename T>
class CNetMessagePB;

#include <ankerl/unordered_dense.h>

using ConvarValue = std::variant<int16_t, uint16_t, int32_t, uint32_t, int64_t, uint64_t, bool, float, double, Color, Vector2D, Vector, Vector4D, QAngle, std::string>;

// lookups by const char* or string_view without creating a std::string
struct ConvarNameHash
{
    using is_transparent = void;
    using is_avalanching = void;

    size_t operator()(std::string_view name) const noexcept
    {
        return ankerl::unordered_dense::hash<std::string_view>{}(name);
    }
};

class CConvarManager : public IConVarListener
{
public:
    void Initialize();
    void Shutdown();

    void QueryClientConvar(int playerid, const std::string& cvar_name);
    void ReplicateConvar(const char* cvar_name, const char* value, uint64_t player_mask);
    int AddQueryClientCvarCallback(std::function<void(int, std::string, std::string)> callback);
    void OnClientQueryCvar(int playerid, const std::string& cvar_name, const std::string& cvar_value);
    void OnConvarChanged(ConVarRefAbstract* ref, CSplitScreenSlot slot, const char* new_value, const char* old_value);

    void CreateConvar(const std::string& cvar_name, EConVarType type, uint64_t flags, const char* help_message, const ConvarValue& defaultValue, const std::optional<ConvarValue>& minValue = std::nullopt, const std::optional<ConvarValue>& maxValue = std::nullopt);

    [[nodiscard]] ConVarRefAbstract& GetConvarRef(const char* cvar_name);

    uint64_t AddGlobalChangeListener(std::function<void(const char*, int, const char*, const char*)> callback);
    void RemoveGlobalChangeListener(uint64_t callback_id);

    uint64_t AddConvarCreatedListener(std::function<void(const char*)> callback);
    void RemoveConvarCreatedListener(uint64_t callback_id);

    uint64_t AddConCommandCreatedListener(std::function<void(const char*)> callback);
    void RemoveConCommandCreatedListener(uint64_t callback_id);

    // IConVarListener
    void OnConVarCreated(ConVarRefAbstract* pNewCvar) override;
    void OnConCommandCreated(ConCommand* pNewCommand) override;

private:
    template <typename Callback>
    using Listeners = std::map<uint64_t, Callback>;

    // installs or removes the engine callbacks depending on which listeners exist
    void UpdateChangeCallback();
    void UpdateCreationListener();

    std::mutex m_mtxListeners;
    uint64_t m_lastListenerId = 0;

    Listeners<std::function<void(const char*, int, const char*, const char*)>> m_changeListeners;
    Listeners<std::function<void(const char*)>> m_convarCreatedListeners;
    Listeners<std::function<void(const char*)>> m_conCommandCreatedListeners;
    bool m_bChangeCallbackInstalled = false;
    bool m_bCreationListenerInstalled = false;
    bool m_bUpdatingChangeCallback = false;
    bool m_bUpdatingCreationListener = false;
    bool m_bShuttingDown = false;

    std::mutex m_mtxQueryCallbacks;
    int m_lastQueryCallbackId = 0;
    std::map<int, std::function<void(int, std::string, std::string)>> m_queryCallbacks;

    struct OwnedConvarStrings
    {
        std::string name;
        std::string help;
    };

    std::mutex m_mtxConvars;
    ankerl::unordered_dense::segmented_map<std::string, ConVarRefAbstract, ConvarNameHash, std::equal_to<>> m_convarRefs;
    std::deque<OwnedConvarStrings> m_ownedConvarStrings;

    std::atomic<INetworkMessageInternal*> m_pGetCvarNetMsg{nullptr};
    std::atomic<INetworkMessageInternal*> m_pSetConVarNetMsg{nullptr};
    std::atomic<bool> m_bReplicateMsgInUse{false};
    CNetMessagePB<CNETMsg_SetConVar>* m_pReplicateMsg = nullptr;
};

#endif
