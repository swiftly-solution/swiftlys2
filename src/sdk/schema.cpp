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

#include "schema.h"

#include <algorithm>
#include <cstddef>
#include <cstring>
#include <format>
#include <vector>

#include <api/interfaces/interfaces.h>
#include <api/shared/profiler.h>
#include <public/networksystem/networkvar.h>

#include <public/entity2/entityclass.h>

static constexpr uint64_t CBaseEntity_m_nSubclassID = SchemaFieldHash("CBaseEntity", "m_nSubclassID");

void CSDKSchema::InsertField(uint64_t uHash, const SchemaField& field)
{
    if (m_fields.try_emplace(uHash, field).second && field.m_nStateChangedOffset != -1)
    {
        ++m_networkVarCount;
    }
}

void CSDKSchema::InsertVtableOffset(void* pVtable, int32_t offset)
{
    if (!pVtable) return;
    m_vtableOffsets.try_emplace(pVtable, offset);
}

const SchemaField* CSDKSchema::FindFieldPtr(uint64_t uHash) const noexcept
{
    auto it = m_fields.find(uHash);
    return it != m_fields.end() ? &it->second : nullptr;
}

int32_t CSDKSchema::FindStateChangedIndexFast(void* pVtable) const noexcept
{
    if (!pVtable) [[unlikely]]
        return -1;

    auto it = m_vtableOffsets.find(pVtable);
    return it != m_vtableOffsets.end() ? it->second : -1;
}

void CSDKSchema::Load()
{
    PROFILE_FUNCTION();

    g_pLogger->Info("SDK", "Loading SDK classes and network var vtables...\n");

    m_fields.clear();
    m_vtableOffsets.clear();
    m_networkVarCount = 0;

    std::vector<ISchemaSystemTypeScope*> scopes{ g_pGameSchemaSystem->GlobalTypeScope() };
    for (int i = 0; i < g_pGameSchemaSystem->m_TypeScopes.GetNumStrings(); i++)
        scopes.push_back(g_pGameSchemaSystem->m_TypeScopes[i]);

    size_t classCount = 0, fieldCount = 0;
    for (auto scope : scopes)
    {
        auto rawScope = (CSchemaSystemTypeScope*)scope;
        classCount += rawScope->m_DeclaredClasses.m_Map.Count();

        FOR_EACH_MAP(rawScope->m_DeclaredClasses.m_Map, iter)
        {
            if (auto classInfo = rawScope->m_DeclaredClasses.m_Map.Element(iter)->m_pClassInfo)
                fieldCount += classInfo->m_nNumFields;
        }
    }

    m_fields.reserve(fieldCount);
    m_vtableOffsets.reserve(4096);

    for (auto scope : scopes)
    {
        auto rawScope = (CSchemaSystemTypeScope*)scope;
        FOR_EACH_MAP(rawScope->m_DeclaredClasses.m_Map, iter)
        {
            ReadClasses(rawScope->m_DeclaredClasses.m_Map.Element(iter));
        }
    }

    g_pLogger->Info("SDK", std::format("Finished loading {} SDK classes ({} fields).\n", classCount, m_fields.size()));
    g_pLogger->Info("SDK", std::format("Loaded {} network var fields.\n", m_networkVarCount));

    g_pGameSchemaSystem->PrintSchemaStats("");
}

void CSDKSchema::SetStateChanged(void* pEntity, uint64_t uHash)
{
    PROFILE_FUNCTION();

    if (pEntity == nullptr) return;

    const SchemaField* fieldPtr = FindFieldPtr(uHash);
    if (!fieldPtr) return;

    const SchemaField& field = *fieldPtr;

    if (field.m_nStateChangedOffset != -1) {
        // This slot belongs to the embedded field's vtable. Its thunk adds the
        // field offset when forwarding the notification to its enclosing object.
        auto networkVar = reinterpret_cast<NetworkVar*>(reinterpret_cast<uintptr_t>(pEntity) + field.m_uOffset);
        networkVar->StateChanged(field.m_nStateChangedOffset, NetworkStateChangedData(uint32_t(0)));
        return;
    }

    if (field.m_bHasVtable) {
        // A nested schema handle can itself point at a NetworkVar subclass,
        // e.g. fogparams_t inside CFogController. Use its actual runtime vtable.
        const int32_t stateChanged = FindStateChangedIndexFast(*reinterpret_cast<void**>(pEntity));
        if (stateChanged != -1) {
            reinterpret_cast<NetworkVar*>(pEntity)->StateChanged(stateChanged, NetworkStateChangedData(field.m_uOffset));
            return;
        }
    }

    if (field.m_nChainerOffset != -1) {
        auto pChainer = reinterpret_cast<CNetworkVarChainer*>(reinterpret_cast<uintptr_t>(pEntity) + field.m_nChainerOffset);
        if(pChainer == nullptr) return;
        
        NetworkStateChangedData data(field.m_uOffset, -1, pChainer->m_PathIndex);
        pChainer->NetworkStateChanged(data);
    } else if (!field.m_bIsStruct) {
        reinterpret_cast<CEntityInstance*>(pEntity)->NetworkStateChanged(NetworkStateChangedData(field.m_uOffset));
    }
}

int32_t CSDKSchema::GetOffset(const char* sClassName, const char* sMemberName)
{
    PROFILE_FUNCTION();

    return GetOffset(SchemaFieldHash(sClassName, sMemberName));
}

int32_t CSDKSchema::GetOffset(uint64_t uHash)
{
    PROFILE_FUNCTION();

    const SchemaField* field = FindFieldPtr(uHash);
    return field ? static_cast<int32_t>(field->m_uOffset) : -1;
}

void* CSDKSchema::GetPropPtr(void* pEntity, const char* sClassName, const char* sMemberName)
{
    PROFILE_FUNCTION();

    return GetPropPtr(pEntity, SchemaFieldHash(sClassName, sMemberName));
}

void* CSDKSchema::GetPropPtr(void* pEntity, uint64_t uHash)
{
    PROFILE_FUNCTION();

    if (pEntity == nullptr) return nullptr;

    const SchemaField* field = FindFieldPtr(uHash);
    if (!field) return nullptr;

    return reinterpret_cast<void*>(reinterpret_cast<uintptr_t>(pEntity) + field->m_uOffset);
}

void* CSDKSchema::GetVData(void* pEntity)
{
    PROFILE_FUNCTION();

    void* subclassPtr = GetPropPtr(pEntity, CBaseEntity_m_nSubclassID);
    return *reinterpret_cast<void**>(reinterpret_cast<uintptr_t>(subclassPtr) + 4);
}

void* CSDKSchema::GetDatamapFunction(const char* className, const char* functionName)
{
    PROFILE_FUNCTION();

    auto entitySystem = g_pEntSystem->GetEntitySystem();
    if (entitySystem == nullptr) return nullptr;

    auto entityClassIndex = entitySystem->m_entClassesByCPPClassname.Find(className);
    if (!entitySystem->m_entClassesByCPPClassname.IsValidIndex(entityClassIndex)) return nullptr;

    auto entityClass = entitySystem->m_entClassesByCPPClassname[entityClassIndex];
    if (entityClass == nullptr || entityClass->m_NameToThinkFunc == nullptr) return nullptr;

    auto func = entityClass->m_NameToThinkFunc(functionName);
    void* address = nullptr;
    std::memcpy(&address, &func, sizeof(address));
    return address;
}
