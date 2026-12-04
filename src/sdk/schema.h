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

#ifndef src_sdk_schema_h
#define src_sdk_schema_h

#include <shared/hash.h>
#include <memory/virtual/call.h>

#include <public/entity2/datamap.h>
#include <public/entity2/entityinstance.h>
#include <public/schemasystem/schemasystem.h>

#include <ankerl/unordered_dense.h>

#include <cstdint>
#include <optional>
#include <string>

inline constexpr uint64_t SchemaFieldHash(const char* sClassName, const char* sMemberName) noexcept
{
    return (uint64_t(hash_32_fnv1a_const(sClassName)) << 32) | hash_32_fnv1a_const(sMemberName);
}

struct SchemaField
{
    uint32_t m_uOffset = 0;
    int32_t m_nChainerOffset = -1;
    int32_t m_nStateChangedOffset = -1;
    bool m_bIsStruct = false;
    bool m_bHasVtable = false;
};

class CSDKSchema
{
public:
    void SetStateChanged(void* pEntity, uint64_t uHash);

    int32_t GetOffset(const char* sClassName, const char* sMemberName);
    int32_t GetOffset(uint64_t uHash);

    void* GetPropPtr(void* pEntity, const char* sClassName, const char* sMemberName);
    void* GetPropPtr(void* pEntity, uint64_t uHash);

    void* GetVData(void* pEntity);

    void* GetDatamapFunction(const char* className, const char* functionName);

    void Load();

    const SchemaField* FindFieldPtr(uint64_t uHash) const noexcept;

private:
    void ReadClasses(CSchemaType_DeclaredClass* declClass);

    void InsertField(uint64_t uHash, const SchemaField& field);
    void InsertVtableOffset(void* pVtable, int32_t offset);
    int32_t FindStateChangedIndex(void* pVtable) const noexcept;

    ankerl::unordered_dense::map<uint64_t, SchemaField> m_fields;
    ankerl::unordered_dense::map<void*, int32_t> m_vtableOffsets;
    size_t m_networkVarCount = 0;
};

class NetworkVar {
public:
    void StateChanged(uint64_t index, const NetworkStateChangedData& data) {
        CALL_VIRTUAL(void, static_cast<int>(index), this, &data);
    }
};

#endif
