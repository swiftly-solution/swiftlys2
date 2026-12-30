/************************************************************************************************
 * SwiftlyS2 is a scripting framework for Source2-based games.
 * Copyright (C) 2023-2026 Swiftly Solution SRL via Sava Andrei-Sebastian and it's contributors
 *
 * This program is free software: you can redistribute it and/or modify
 * it under the terms of the GNU General Public License as published by
 * the Free Software Foundation, either version 3 of the License, or
 * (at your option) any later version.
 *
 * This program is distributed in the hope that it will be useful,
 * but WITHOUT ANY WARRANTY; without even the implied warranty of
 * MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
 * GNU General Public License for more details.
 *
 * You should have received a copy of the GNU General Public License
 * along with this program.  If not, see <https://www.gnu.org/licenses/>.
 ************************************************************************************************/

#include <configuration/configuration.h>
#include <context/context.h>
#include <core/interfaces/interfaces.h>
#include <filesystem/filesystem.h>
#include <mutex>
#include <profiler/profiler.h>
#include <public/tier0/messages.h>
#include <tools/string.h>
#include <tools/terminal.h>


#include <scripting/scripting.h>

#include <public/filesystem/filesystem.h>
#include <public/game/igamesystemfactory.h>
#include <public/networksystem/inetworksystem.h>
#include <public/tier0/platform.h>
#include <public/tier0/recipientfilter.h>


#include <format>

struct CBaseGameSystemFactory_t : public IGameSystemFactory
{
    CBaseGameSystemFactory_t* m_pNext;
    const char* m_pName;
    void** reallocating_ptr;
};

bool Bridge_EngineHelpers_IsMapValid(const char* map_name)
{
    PROFILE_FUNCTION();

    if (!map_name)
        return false;

    static CBufferStringGrowable<MAX_PATH> s_sWorkingDir;
    ExecuteOnce(Context::GetContext().GetFileSystem()->GetSearchPath("EXECUTABLE_PATH", GET_SEARCH_PATH_ALL, s_sWorkingDir, 1));

    const auto workshop = Filesystem::FromUtf8(s_sWorkingDir.Get()) / "steamapps/workshop/content/730" / Filesystem::FromUtf8(map_name);
    auto& filesystem = Filesystem::GetFilesystem();

    return (Context::GetContext().GetGameEngine()->IsMapValid(map_name) || filesystem.ExistsPath(workshop / Filesystem::FromUtf8(std::format("{}.vpk", map_name))) ||
            filesystem.ExistsPath(workshop / Filesystem::FromUtf8(std::format("{}_dir.vpk", map_name))));
}

void Bridge_EngineHelpers_ExecuteCommand(const char* command)
{
    PROFILE_FUNCTION();

    if (!command)
        return;

    Context::GetContext().GetGameEngine()->ServerCommand(command);
}

void* Bridge_EngineHelpers_FindGameSystemByName(const char* name)
{
    PROFILE_FUNCTION();

    CBaseGameSystemFactory_t* pFactoryList = *reinterpret_cast<CBaseGameSystemFactory_t**>(CBaseGameSystemFactory::sm_pFirst);
    while (pFactoryList)
    {
        if (strcmp(pFactoryList->m_pName, name) == 0)
        {
            if (pFactoryList->IsReallocating())
            {
                return *pFactoryList->reallocating_ptr;
            }
            return pFactoryList->GetStaticGameSystem();
        }
        pFactoryList = pFactoryList->m_pNext;
    }
    return nullptr;
}

void Bridge_EngineHelpers_SendMessageToConsole(const char* message)
{
    PROFILE_FUNCTION();

    std::string msg(message);
    Terminal::ProcessColors(msg);
    Msg("%s", msg.c_str());
}

char* Bridge_EngineHelpers_GetMenuSettings(int* size)
{
    PROFILE_FUNCTION();

    auto& configuration = Configuration::GetConfiguration();

    const std::vector<std::string> settings = {
        configuration.GetValueOr<std::string>("core.Menu.NavigationPrefix", "➤"),
        configuration.GetValueOr<std::string>("core.Menu.InputMode", "button"),
        configuration.GetValueOr<std::string>("core.Menu.Buttons.Use", "e"),
        configuration.GetValueOr<std::string>("core.Menu.Buttons.Scroll", "shift"),
        configuration.GetValueOr<std::string>("core.Menu.Buttons.ScrollBack", "f"),
        configuration.GetValueOr<std::string>("core.Menu.Buttons.Exit", "tab"),
        configuration.GetValueOr<std::string>("core.Menu.Sound.Use.Name", "Vote.Cast.Yes"),
        std::to_string(configuration.GetValueOr("core.Menu.Sound.Use.Volume", 0.75)),
        configuration.GetValueOr<std::string>("core.Menu.Sound.Scroll.Name", "UI.ContractType"),
        std::to_string(configuration.GetValueOr("core.Menu.Sound.Scroll.Volume", 0.75)),
        configuration.GetValueOr<std::string>("core.Menu.Sound.Exit.Name", "Vote.Failed"),
        std::to_string(configuration.GetValueOr("core.Menu.Sound.Exit.Volume", 0.75)),
        std::to_string(configuration.GetValueOr("core.Menu.ItemsPerPage", 5)),
    };

    std::string s;
    Strings::Implode(settings, "\x01", s);

    return Bridge_CopyString(s, size);
}

void* Bridge_EngineHelpers_GetGlobalVars()
{
    PROFILE_FUNCTION();

    return Context::GetContext().GetGameEngine()->GetServerGlobals();
}

char* Bridge_EngineHelpers_GetIP(int* size)
{
    PROFILE_FUNCTION();

    auto& addr = Context::GetContext().GetNetworkSystem()->GetPublicAdr();
    std::string s = std::format("{}.{}.{}.{}", addr.ip[0], addr.ip[1], addr.ip[2], addr.ip[3]);

    return Bridge_CopyString(s, size);
}

void Bridge_EngineHelpers_DispatchParticleEffect(const char* particleName, uint attachmentType, void* entity, byte attachmentPoint, const char* attachmentName, bool resetAllParticlesOnEntity, int splitScreenSlot, uint64_t filtermask)
{
    PROFILE_FUNCTION();

    auto func = GameDataManager::GetGameDataManager().GetSignatures().Fetch("DispatchParticleEffect");
    CRecipientFilter a;
    *(uint64_t*)(a.GetRecipients().Base()) = filtermask;
    reinterpret_cast<void (*)(const char*, uint, void*, byte, CUtlSymbolLarge, bool, int, CRecipientFilter, byte)>(func)(particleName, attachmentType, entity, attachmentPoint, CUtlSymbolLarge(attachmentName), resetAllParticlesOnEntity, splitScreenSlot, a,
                                                                                                                         0);
}

DEFINE_NATIVE("EngineHelpers.GetIP", Bridge_EngineHelpers_GetIP);
DEFINE_NATIVE("EngineHelpers.IsMapValid", Bridge_EngineHelpers_IsMapValid);
DEFINE_NATIVE("EngineHelpers.ExecuteCommand", Bridge_EngineHelpers_ExecuteCommand);
DEFINE_NATIVE("EngineHelpers.FindGameSystemByName", Bridge_EngineHelpers_FindGameSystemByName);
DEFINE_NATIVE("EngineHelpers.SendMessageToConsole", Bridge_EngineHelpers_SendMessageToConsole);
DEFINE_NATIVE("EngineHelpers.GetMenuSettings", Bridge_EngineHelpers_GetMenuSettings);
DEFINE_NATIVE("EngineHelpers.GetGlobalVars", Bridge_EngineHelpers_GetGlobalVars);
DEFINE_NATIVE("EngineHelpers.DispatchParticleEffect", Bridge_EngineHelpers_DispatchParticleEffect);
