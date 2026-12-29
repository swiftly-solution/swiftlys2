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

#ifndef src_server_commands_manager_h
#define src_server_commands_manager_h

#include <cstdint>
#include <functional>
#include <memory>
#include <shared_mutex>
#include <string>
#include <vector>

#include <public/tier0/convar.h>

#include <ankerl/unordered_dense.h>

// command_name, playerid, args, original_command_name, prefix, silent
using CommandHandler = std::function<void(const std::string&, int, const std::vector<std::string_view>&, const std::string&, const std::string&, bool)>;

// playerid, command, return HookResult int
using ClientCommandHandler = std::function<int(int, const char*)>;

// playerid, text, teamonly, return HookResult int
using ClientChatHandler = std::function<int(int, const std::string&, bool)>;

class CServerCommands
{
public:

    int HandleCommand(int playerid, const std::string& text, bool dryrun);
    // called for the console commands that were registered through RegisterCommand
    void HandleRegisteredCommand(int playerid, const char* commandLine);
    bool HandleClientCommand(int playerid, const char* text);
    bool HandleClientChat(int playerid, const std::string& text, bool teamonly);

    // returns 0 if the command already exists
    uint64_t RegisterCommand(std::string command_name, bool registerRaw, std::string helpText);
    void SetCommandHandler(CommandHandler handler);
    void UnregisterCommand(uint64_t command_id);
    bool IsCommandRegistered(std::string command_name);

    uint64_t RegisterAlias(std::string alias_command, std::string command_name, bool registerRaw);
    void UnregisterAlias(uint64_t alias_id);

    void Shutdown();

    void SetClientCommandHandler(ClientCommandHandler handler);
    void SetClientChatHandler(ClientChatHandler handler);
private:
    struct RegisteredCommandEntry
    {
        std::string name;
        std::string help;
        // Destroyed before name/help so ~ConCommand() sees valid strings during unregistration.
        std::unique_ptr<ConCommand> command;
    };

    bool ResolveCommandName(std::string& command_name);
    void LoadPrefixes();

    std::shared_mutex m_mtxCommands;
    ankerl::unordered_dense::map<std::string, std::unique_ptr<RegisteredCommandEntry>> m_commands;
    ankerl::unordered_dense::map<uint64_t, std::string> m_commandNames;
    uint64_t m_lastCommandId = 0;

    CommandHandler m_commandHandler;
    ClientCommandHandler m_clientCommandHandler;
    ClientChatHandler m_clientChatHandler;

    bool m_prefixesLoaded = false;
    std::vector<std::string> m_commandPrefixes;
    std::vector<std::string> m_silentCommandPrefixes;
};

#endif
