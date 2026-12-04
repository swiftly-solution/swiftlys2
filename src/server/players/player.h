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

#ifndef src_server_players_player_h
#define src_server_players_player_h

#include <api/server/players/player.h>

#include <public/game/igameevents.h>
#include <public/tier0/recipientfilter.h>

#include <atomic>
#include <chrono>
#include <mutex>
#include <optional>
#include <string>

extern std::atomic<uint64_t> g_CustomVoicePlayerMask;

void PostTextMsg(IRecipientFilter* filter, MessageType type, const std::string& message, std::optional<int> team);
void SendGameEventToPlayerMask(IGameEvent* event, uint64_t playerMask);

class CPlayer : public IPlayer
{
public:
    virtual void Initialize(int playerid) override;
    virtual void Shutdown() override;

    virtual void SendMsg(MessageType type, const std::string& message, int duration) override;

    virtual void* GetController() override;
    virtual void* GetPawn() override;
    virtual void* GetPlayerPawn() override;
    virtual std::optional<int> GetTeam() override;
    virtual int32_t GetKills() override;
    virtual const char* GetName() override;

    virtual ListenOverride& GetListenOverride(int targetid) override;
    virtual VoiceFlagValue& GetVoiceFlags() override;
    virtual CPlayerBitVec& GetSelfMutes() override;


    virtual std::string GetIPAddress() override;
    virtual void Kick(const std::string& sReason, int uReason) override;
    virtual void SetListeningGameEvents(CBitVector<8192>& eventIDs) override;
    virtual bool IsListeningGameEvent(int eventID) override;
    virtual void SendGameEvent(IGameEvent* event) override;
    virtual void SetUnauthorizedSteamID(uint64_t steamID) override;
    virtual uint64_t GetUnauthorizedSteamID() override;
    virtual bool TryTransitionSteamAuthState(bool authorized) override;

    virtual BlockedTransmitInfo& GetBlockedTransmittingBits() override;

    virtual void Think() override;

    /** Menus! **/
    virtual void RenderMenuCenterText(const std::string& text) override;
    virtual void ClearRenderMenuCenterText() override;
    virtual bool HasMenuShown() override;

    /** Non-virtual hot-path accessors **/
    void ThinkFast(bool hasKeyStateListeners);
    void SyncButtonsSnapshot() noexcept;
    void RefreshCustomVoiceState() noexcept;

    BlockedTransmitInfo& GetBlockedTransmittingBitsFast() noexcept { return m_bvBlockedTransmittingEntities; }
    VoiceFlagValue GetVoiceFlagsFast() const noexcept { return m_uVoiceFlags; }
    ListenOverride GetListenOverrideFast(int targetid) const noexcept
    {
        return static_cast<uint32_t>(targetid) < 66u ? m_uListenMap[targetid] : ListenOverride::Listen_Default;
    }
    bool IsSelfMutedFast(int targetid) const noexcept
    {
        return static_cast<uint32_t>(targetid) < 64u && m_bvSelfMutes.IsBitSet(targetid);
    }
    int ReadTeamNumFast() noexcept;

private:
    void UpdateCenterMessage();
    void UpdateButtons();
    uint64_t ReadCurrentButtonsMask() noexcept;
    void EnsureCenterMessageEvent();

    enum class SteamAuthState : uint8_t
    {
        Pending = 0,
        Authorized = 1,
        Failed = 2,
    };

    int m_iPlayerId = -1;
    uint64_t m_uUnauthorizedSteamID = 0;
    SteamAuthState m_eSteamAuthState = SteamAuthState::Pending;

    ListenOverride m_uListenMap[66] = {};
    VoiceFlagValue m_uVoiceFlags = VoiceFlagValue::Speak_Normal;
    CPlayerBitVec m_bvSelfMutes = {};

    BlockedTransmitInfo m_bvBlockedTransmittingEntities = {};
    uint64_t m_uPressedButtons = 0;

    std::atomic<bool> m_bHasCenterDisplay{false};
    std::atomic<bool> m_bHasCenterMessage{false};
    std::atomic<uint64_t> m_centerMenuVersion{0};
    uint64_t m_appliedCenterMenuVersion = 0;
    uint32_t m_uCenterKeepaliveTicks = 0;
    bool m_bCenterContentDirty = false;
    bool m_bCenterEventNeedsInit = true;
    std::chrono::steady_clock::time_point m_centerMessageEndTime;
    std::string m_sCenterMessageText;
    std::string m_sCenterMenuScratch;
    IGameEvent* m_pCenterMessageEvent = nullptr;

    std::mutex m_centerMenuMutex;
    std::string m_sCenterMenuText;

    std::mutex m_listeningGameEventsMutex;
    CBitVector<8192> m_listeningGameEvents = {};
};

#endif
