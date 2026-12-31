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

#include <core/interfaces/interfaces.h>
#include <profiler/profiler.h>
#include <scripting/scripting.h>

#include <tools/string.h>

typedef void (*CommandCallback)(const char*, int, const char*, const char*, const char*, uint8_t);
typedef int (*ClientCommandCallback)(int, const char*);
typedef int (*ClientChatCallback)(int, const char*, uint8_t);

uint64_t Bridge_Commands_RegisterCommand(const char* commandName, bool registerRaw, const char* helpText)
{
    PROFILE_FUNCTION();

    return g_ServerCommands.RegisterCommand(commandName, registerRaw, helpText);
}

void Bridge_Commands_SetCommandHandler(CommandCallback callback)
{
    PROFILE_FUNCTION();

    g_ServerCommands.SetCommandHandler(
        [callback](const std::string& commandName, int playerid, const std::vector<std::string_view>& args, const std::string& originalCommandName, const std::string& selectedPrefix, bool isSilentCommand) -> void
        {
            std::string imploded_args;
            Strings::Implode(args, "\x01", imploded_args);

            callback(commandName.c_str(), playerid, imploded_args.c_str(), originalCommandName.c_str(), selectedPrefix.c_str(), isSilentCommand ? 1 : 0);
        });
}

void Bridge_Commands_UnregisterCommand(uint64_t callbackID)
{
    PROFILE_FUNCTION();

    g_ServerCommands.UnregisterCommand(callbackID);
}

uint8_t Bridge_Commands_IsCommandRegistered(const char* commandName)
{
    PROFILE_FUNCTION();

    return g_ServerCommands.IsCommandRegistered(commandName) ? 1 : 0;
}

uint64_t Bridge_Commands_RegisterAlias(const char* alias, const char* command, bool registerRaw)
{
    PROFILE_FUNCTION();

    return g_ServerCommands.RegisterAlias(alias, command, registerRaw);
}

void Bridge_Commands_UnregisterAlias(uint64_t callbackID)
{
    PROFILE_FUNCTION();

    g_ServerCommands.UnregisterAlias(callbackID);
}

void Bridge_Commands_SetClientCommandHandler(ClientCommandCallback callback)
{
    PROFILE_FUNCTION();

    if (!callback)
    {
        g_ServerCommands.SetClientCommandHandler(nullptr);
        return;
    }

    g_ServerCommands.SetClientCommandHandler([callback](int playerid, const char* command) -> int {
        return callback(playerid, command);
        });
}

void Bridge_Commands_SetClientChatHandler(ClientChatCallback callback)
{
    PROFILE_FUNCTION();

    if (!callback)
    {
        g_ServerCommands.SetClientChatHandler(nullptr);
        return;
    }

    g_ServerCommands.SetClientChatHandler([callback](int playerid, const std::string& text, bool teamonly) -> int {
        return callback(playerid, text.c_str(), teamonly ? 1 : 0);
        });
}

DEFINE_NATIVE("Commands.RegisterCommand", Bridge_Commands_RegisterCommand);
DEFINE_NATIVE("Commands.SetCommandHandler", Bridge_Commands_SetCommandHandler);
DEFINE_NATIVE("Commands.UnregisterCommand", Bridge_Commands_UnregisterCommand);
DEFINE_NATIVE("Commands.RegisterAlias", Bridge_Commands_RegisterAlias);
DEFINE_NATIVE("Commands.UnregisterAlias", Bridge_Commands_UnregisterAlias);
DEFINE_NATIVE("Commands.SetClientCommandHandler", Bridge_Commands_SetClientCommandHandler);
DEFINE_NATIVE("Commands.SetClientChatHandler", Bridge_Commands_SetClientChatHandler);
DEFINE_NATIVE("Commands.IsCommandRegistered", Bridge_Commands_IsCommandRegistered);
