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

#include "events.h"

DEFINE_EVENT(g_pOnGameTickCallback, void, bool, bool, bool) = nullptr;
DEFINE_EVENT(g_pOnClientConnectCallback, bool, int, uint64_t, uint8_t) = nullptr;
DEFINE_EVENT(g_pOnClientConnectionEstablishedCallback, void, int) = nullptr;
DEFINE_EVENT(g_pOnClientDisconnectCallback, void, int, int) = nullptr;
DEFINE_EVENT(g_pOnClientKeyStateChangedCallback, void, int, uint32_t, bool) = nullptr;
DEFINE_EVENT(g_pOnClientPutInServerCallback, void, int, int) = nullptr;
DEFINE_EVENT(g_pOnClientVoiceCallback, void, int) = nullptr;
DEFINE_EVENT(g_pOnClientSettingsChangedCallback, void, int) = nullptr;
DEFINE_EVENT(g_pOnClientSteamAuthorizeCallback, void, int, bool) = nullptr;
DEFINE_EVENT(g_pOnEntityCreatedCallback, void, void*) = nullptr;
DEFINE_EVENT(g_pOnEntityDeletedCallback, void, void*) = nullptr;
DEFINE_EVENT(g_pOnEntityParentChangedCallback, void, void*, void*) = nullptr;
DEFINE_EVENT(g_pOnEntitySpawnedCallback, void, void*) = nullptr;
DEFINE_EVENT(g_pOnPreworldUpdateCallback, void, bool) = nullptr;
DEFINE_EVENT(g_pOnStartupServerCallback, void) = nullptr;
DEFINE_EVENT(g_pOnMapLoadCallback, void, const char*, const char*) = nullptr;
DEFINE_EVENT(g_pOnMapUnloadCallback, void, const char*) = nullptr;
DEFINE_EVENT(g_pOnSteamAPIActivatedCallback, void) = nullptr;
DEFINE_EVENT(g_pOnPrecacheResourceCallback, void, void*) = nullptr;
DEFINE_EVENT(g_pOnCommandExecuteCallback, int32_t, void*, int32_t) = nullptr;
