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

#include <hasher/schema.h>

#include <algorithm>
#include <cstddef>
#include <cstring>
#include <format>
#include <vector>

#include <public/entity2/entitysystem.h>
#include <context/context.h>
#include <loggingsystem/loggingsystem.h>
#include <public/networksystem/networkvar.h>
#include <profiler/profiler.h>

#include <public/entity2/entityclass.h>

void CSDKSchema::InsertField(uint64_t uHash, const SchemaField& field)
{
    if (m_fields.try_emplace(uHash, field).second && field.m_nStateChangedOffset != -1)
    {
        ++m_networkVarCount;
    }
}

void CSDKSchema::InsertVtableOffset(void* pVtable, int32_t offset)
{
    if (!pVtable)
        return;
    m_vtableOffsets.try_emplace(pVtable, offset);
}

const SchemaField* CSDKSchema::FindFieldPtr(uint64_t uHash) const noexcept
{
    auto it = m_fields.find(uHash);
    return it != m_fields.end() ? &it->second : nullptr;
}

int32_t CSDKSchema::FindStateChangedIndex(void* pVtable) const noexcept
{
    if (!pVtable) [[unlikely]]
        return -1;

    auto it = m_vtableOffsets.find(pVtable);
    return it != m_vtableOffsets.end() ? it->second : -1;
}

void CSDKSchema::Load()
{
    PROFILE_FUNCTION();

    LoggingSystem::GetLoggingSystem().Info("SDK", "Loading SDK classes and network var vtables...\n");

    m_fields.clear();
    m_vtableOffsets.clear();
    m_networkVarCount = 0;

    std::vector<ISchemaSystemTypeScope*> scopes{Context::GetContext().GetSchemaSystem()->GlobalTypeScope()};
    for (int i = 0; i < Context::GetContext().GetSchemaSystem()->m_TypeScopes.GetNumStrings(); i++)
        scopes.push_back(Context::GetContext().GetSchemaSystem()->m_TypeScopes[i]);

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

    LoggingSystem::GetLoggingSystem().Info("SDK", std::format("Finished loading {} SDK classes ({} fields).\n", classCount, m_fields.size()));
    LoggingSystem::GetLoggingSystem().Info("SDK", std::format("Loaded {} network var fields.\n", m_networkVarCount));

    Context::GetContext().GetSchemaSystem()->PrintSchemaStats("");
}

void CSDKSchema::SetStateChanged(void* pEntity, uint64_t uHash)
{
    PROFILE_FUNCTION();

    const SchemaField* fieldPtr = FindFieldPtr(uHash);
    if (!fieldPtr)
        return;

    SetStateChanged(pEntity, fieldPtr->m_uOffset, fieldPtr->m_nChainerOffset, fieldPtr->m_nStateChangedOffset, fieldPtr->m_bHasVtable, fieldPtr->m_bIsStruct);
}

void CSDKSchema::SetStateChanged(void* pEntity, uint32_t offset, int32_t chainerOffset, int stateChangedOffset, bool hasVTable, bool isStruct)
{
    PROFILE_FUNCTION();
    if (pEntity == nullptr)
        return;

    if (stateChangedOffset != -1)
    {
        auto networkVar = reinterpret_cast<NetworkVar*>(reinterpret_cast<uintptr_t>(pEntity) + offset);
        networkVar->StateChanged(stateChangedOffset, NetworkStateChangedData(uint32_t(0)));
        return;
    }

    if (hasVTable)
    {
        const int32_t stateChanged = FindStateChangedIndex(*reinterpret_cast<void**>(pEntity));
        if (stateChanged != -1)
        {
            reinterpret_cast<NetworkVar*>(pEntity)->StateChanged(stateChanged, NetworkStateChangedData(offset));
            return;
        }
    }

    if (chainerOffset != -1)
    {
        auto pChainer = reinterpret_cast<CNetworkVarChainer*>(reinterpret_cast<uintptr_t>(pEntity) + chainerOffset);
        if (pChainer == nullptr)
            return;

        NetworkStateChangedData data(offset, -1, pChainer->m_PathIndex);
        pChainer->NetworkStateChanged(data);
    }
    else if (!isStruct)
    {
        reinterpret_cast<CEntityInstance*>(pEntity)->NetworkStateChanged(NetworkStateChangedData(offset));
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

void* CSDKSchema::GetDatamapFunction(CEntitySystem* entitySystem, const char* className, const char* functionName)
{
    PROFILE_FUNCTION();

    if (entitySystem == nullptr)
        return nullptr;

    auto entityClassIndex = entitySystem->m_entClassesByCPPClassname.Find(className);
    if (!entitySystem->m_entClassesByCPPClassname.IsValidIndex(entityClassIndex))
        return nullptr;

    auto entityClass = entitySystem->m_entClassesByCPPClassname[entityClassIndex];
    if (entityClass == nullptr || entityClass->m_NameToThinkFunc == nullptr)
        return nullptr;

    auto func = entityClass->m_NameToThinkFunc(functionName);
    void* address = nullptr;
    std::memcpy(&address, &func, sizeof(address));
    return address;
}

CSDKSchema& CSDKSchema::GetSDKSchema()
{
    static CSDKSchema schema;
    return schema;
}
