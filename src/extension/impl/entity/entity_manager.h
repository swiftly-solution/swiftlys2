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

#ifndef src_extension_impl_entity_entity_manager_h
#define src_extension_impl_entity_entity_manager_h

#include <api/extension/sw_extension.h>

#include <array>
#include <atomic>
#include <cstddef>
#include <cstdint>
#include <deque>
#include <memory>
#include <string>
#include <string_view>
#include <unordered_map>
#include <vector>

class CEntityIdentity;
class CEntityInstance;
class CEntitySystem;

class ExtensionEntityManager
{
public:
    static constexpr uint32_t kMaxChunks = 64;
    static constexpr uint32_t kSlotsPerChunk = 512;
    static constexpr uint32_t kWordsPerChunk = kSlotsPerChunk / 64;
    static constexpr uint32_t kTotalWords = kMaxChunks * kWordsPerChunk;
    static constexpr uint32_t kMaxTotalSlots = kMaxChunks * kSlotsPerChunk;
    static constexpr uint32_t kMaxNetworkedEdicts = 16384;
    static constexpr uint16_t kInvalidBucketId = 0xFFFFu;

    using CreateEntityByNameFn = void* (*)(const char* designer_name, int32_t forced_index);
    using DispatchSpawnFn = void (*)(void* entity, void* entity_key_values);
    using UtilRemoveFn = void (*)(void* entity);

    ExtensionEntityManager();
    ~ExtensionEntityManager();

    ExtensionEntityManager(const ExtensionEntityManager&) = delete;
    ExtensionEntityManager& operator=(const ExtensionEntityManager&) = delete;

    void SyncFromEntitySystem(CEntitySystem* entity_system);
    void OnEntityCreated(CEntityInstance* entity);
    void OnEntityDeleted(CEntityInstance* entity);
    void OnMapUnload();
    void Shutdown();

    void SetBackendOverridesForTesting(
        CreateEntityByNameFn create_fn,
        DispatchSpawnFn spawn_fn,
        UtilRemoveFn remove_fn,
        bool bypass_thread_check = true
    );

    [[nodiscard]] bool IsActive() const noexcept
    {
        return m_EntitySystem != nullptr;
    }

    [[nodiscard]] CEntitySystem* GetEntitySystem() const noexcept
    {
        return m_EntitySystem;
    }

    // Iterator operations (v1)
    sw_status IterInit(sw_entity_iter_00001* iter, const char* designer_pattern) noexcept;
    sw_status IterReset(sw_entity_iter_00001* iter) noexcept;
    void* IterNext(sw_entity_iter_00001* iter) noexcept;
    sw_entity_handle IterNextHandle(sw_entity_iter_00001* iter) noexcept;
    uint32_t IterNextBatch(sw_entity_iter_00001* iter, void** entities_out, uint32_t capacity) noexcept;
    uint32_t IterNextHandleBatch(sw_entity_iter_00001* iter, sw_entity_handle* handles_out, uint32_t capacity) noexcept;

    // Lookup, validation & handle conversion
    [[nodiscard]] bool IsValid(const void* entity) const noexcept;
    [[nodiscard]] bool IsHandleValid(sw_entity_handle handle) const noexcept;
    [[nodiscard]] void* GetByHandle(sw_entity_handle handle) const noexcept;
    [[nodiscard]] void* GetByIndex(uint32_t index) const noexcept;
    [[nodiscard]] sw_entity_handle GetHandle(const void* entity) const noexcept;
    [[nodiscard]] sw_entity_handle HandleFromPacked(uint32_t packed_handle) const noexcept;
    [[nodiscard]] uint32_t HandleToPacked(sw_entity_handle handle) const noexcept;

    // Metadata & singletons
    [[nodiscard]] void* GetGameRules() noexcept;
    [[nodiscard]] uint32_t GetIndex(const void* entity) const noexcept;
    [[nodiscard]] const char* GetDesignerName(const void* entity) const noexcept;
    [[nodiscard]] const char* GetName(const void* entity) const noexcept;

    // Lifecycle
    sw_status CreateByName(const char* designer_name, int32_t forced_index, void** entity_out);
    sw_status Spawn(void* entity, void* entity_key_values);
    sw_status Despawn(void* entity);

    // Transmit filtering
    sw_status SetTransmitState(const void* entity, int32_t player_id, bool transmitting);
    sw_status IsTransmitting(const void* entity, int32_t player_id, int32_t* transmitting_out) const;

private:
    struct alignas(64) EntityChunkMeta
    {
        std::array<uint64_t, kWordsPerChunk> live_bits{};
        std::array<uint64_t, kSlotsPerChunk> designer_prefix8{};
        std::array<uint16_t, kSlotsPerChunk> designer_len{};
        std::array<uint16_t, kSlotsPerChunk> bucket_id{};
        std::array<const char*, kSlotsPerChunk> designer_ptr{};
        std::array<uintptr_t, kSlotsPerChunk> instance_addr{};

        EntityChunkMeta() noexcept
        {
            bucket_id.fill(kInvalidBucketId);
        }
    };

    struct DesignerBucket
    {
        uint64_t chunk_mask = 0;
        std::array<std::unique_ptr<std::array<uint64_t, kWordsPerChunk>>, kMaxChunks> chunk_words{};
    };

    struct StringHash
    {
        using is_transparent = void;

        size_t operator()(std::string_view sv) const noexcept
        {
            return std::hash<std::string_view>{}(sv);
        }

        size_t operator()(const std::string& s) const noexcept
        {
            return std::hash<std::string_view>{}(s);
        }
    };

    class FlatAddrSlotMap
    {
    public:
        FlatAddrSlotMap();

        void Clear() noexcept;
        void InsertOrAssign(uintptr_t addr, uint16_t slot);
        void Erase(uintptr_t addr) noexcept;
        [[nodiscard]] bool Find(uintptr_t addr, uint16_t* slot_out) const noexcept;

    private:
        struct Entry
        {
            uintptr_t addr = 0;
            uint16_t slot = 0;
        };

        void Rehash(size_t new_cap);

        std::vector<Entry> m_Table;
        size_t m_Mask = 0;
        size_t m_Size = 0;
    };

    enum class IterMatchKind : uint8_t
    {
        Uninitialized = 0,
        MatchAll = 1,
        Exact = 2,
        PrefixShort = 3,
        PrefixLong = 4,
        Suffix = 5,
        Glob = 6,
        Exhausted = 7
    };

    struct IterState
    {
        uint64_t chunk_mask;
        uint64_t word_bits;
        const char* pattern;
        uint64_t prefix8_val;
        uint64_t prefix8_mask;
        const DesignerBucket* exact_bucket;
        uint16_t pattern_len;
        uint16_t min_len;
        uint16_t word_cursor;
        IterMatchKind kind;
        uint8_t magic;
        IterMatchKind orig_kind;
        uint8_t reserved[7];
    };

    void EnsureSchemaOffsets() noexcept;
    void EnsureEngineSignatures() noexcept;
    [[nodiscard]] bool IsOnGameThread() const noexcept;

    [[nodiscard]] const CEntityIdentity* GetIdentityAtSlot(uint32_t slot) const noexcept;
    [[nodiscard]] const CEntityIdentity* ResolveTrackedEntity(const void* entity, uint32_t* slot_out = nullptr) const noexcept;
    [[nodiscard]] const CEntityIdentity* ResolveTrackedMetadataEntity(const void* entity, uint32_t* slot_out = nullptr) const noexcept;
    [[nodiscard]] CEntityInstance* ReadInstance(const CEntityIdentity* ident) const noexcept;
    [[nodiscard]] uint32_t ReadRawEHandle(const CEntityIdentity* ident) const noexcept;
    [[nodiscard]] uint32_t ReadFlags(const CEntityIdentity* ident) const noexcept;
    [[nodiscard]] const char* ReadSymbolPtr(const CEntityIdentity* ident, uint32_t field_offset) const noexcept;
    [[nodiscard]] const CEntityIdentity* ReadInstanceIdentity(const CEntityInstance* instance) const noexcept;
    [[nodiscard]] sw_entity_handle ComputeLiveHandle(const CEntityIdentity* ident) const noexcept;

    void RegisterIdentityAtSlot(uint32_t slot, const CEntityIdentity* ident, CEntityInstance* instance);
    void UnregisterSlot(uint32_t slot, uintptr_t instance_addr) noexcept;
    uint16_t GetOrCreateBucket(std::string_view designer_name);
    void SetBucketBit(uint16_t bucket_idx, uint32_t chunk, uint32_t word, uint64_t bit);
    void ClearBucketBit(uint16_t bucket_idx, uint32_t chunk, uint32_t word, uint64_t bit) noexcept;

    void PrimeIteratorCursor(IterState* st) const noexcept;
    bool LoadNextNonEmptyWord(IterState* st) const noexcept;
    template <bool EmitHandles, typename OutElem>
    uint32_t StepBatchImpl(IterState* st, OutElem* out_buf, uint32_t capacity) const noexcept;

    CEntitySystem* m_EntitySystem = nullptr;
    uint64_t m_ChunkMask = 0;
    std::array<std::unique_ptr<EntityChunkMeta>, kMaxChunks> m_Chunks{};
    std::deque<DesignerBucket> m_Buckets;
    std::unordered_map<std::string, uint16_t, StringHash, std::equal_to<>> m_BucketByName;
    FlatAddrSlotMap m_AddrToSlot;

    bool m_SchemaOffsetsResolved = false;
    uint32_t m_InstanceEntityOffset = 0;
    uint32_t m_IdentityNameOffset = 0;
    uint32_t m_IdentityDesignerNameOffset = 0;
    uint32_t m_IdentityFlagsOffset = 0;
    int32_t m_GameRulesOffset = -2;
    sw_entity_handle m_CachedGameRulesProxyHandle = SW_INVALID_ENTITY_HANDLE;

    std::atomic<bool> m_SignaturesResolved{false};
    CreateEntityByNameFn m_CreateEntityByNameFn = nullptr;
    DispatchSpawnFn m_DispatchSpawnFn = nullptr;
    UtilRemoveFn m_UtilRemoveFn = nullptr;
    bool m_BypassThreadCheck = false;
};

extern ExtensionEntityManager g_ExtensionEntity;

#endif
