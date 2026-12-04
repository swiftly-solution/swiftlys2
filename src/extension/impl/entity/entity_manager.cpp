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

#include "entity_manager.h"

#include <api/interfaces/interfaces.h>
#include <api/shared/profiler.h>

#include <public/entity2/entityidentity.h>
#include <public/entity2/entityinstance.h>
#include <public/entity2/entitysystem.h>

#include <bit>
#include <cstring>
#include <limits>
#include <mutex>
#include <thread>

extern std::thread::id g_mainThreadId;

ExtensionEntityManager g_ExtensionEntity;

static constexpr uint8_t kIterMagic = 0xE7u;
static constexpr uint32_t kInvalidEntityFlags =
    static_cast<uint32_t>(EF_IS_INVALID_EHANDLE) |
    static_cast<uint32_t>(EF_DELETE_IN_PROGRESS) |
    static_cast<uint32_t>(EF_MARKED_FOR_DELETE);

static constexpr size_t kInitialAddrMapCap = 4096;

static uint64_t PackPrefix8(const char* str, size_t len) noexcept
{
    uint64_t val = 0;
    const size_t n = len < 8 ? len : 8;
    if (n > 0)
    {
        std::memcpy(&val, str, n);
    }
    return val;
}

static uint64_t Prefix8Mask(size_t len) noexcept
{
    if (len == 0)
    {
        return 0ULL;
    }
    if (len >= 8)
    {
        return ~0ULL;
    }
    return (1ULL << (len * 8)) - 1ULL;
}

static bool MatchGlobLinear(const char* s, size_t s_len, const char* p, size_t p_len) noexcept
{
    size_t si = 0;
    size_t pi = 0;
    size_t star_pi = (std::numeric_limits<size_t>::max)();
    size_t star_si = 0;

    while (si < s_len)
    {
        if (pi < p_len && (p[pi] == '?' || p[pi] == s[si]))
        {
            ++si;
            ++pi;
        }
        else if (pi < p_len && p[pi] == '*')
        {
            while (pi < p_len && p[pi] == '*')
            {
                ++pi;
            }
            if (pi == p_len)
            {
                return true;
            }
            star_pi = pi;
            star_si = si;
        }
        else if (star_pi != (std::numeric_limits<size_t>::max)())
        {
            pi = star_pi;
            si = ++star_si;
        }
        else
        {
            return false;
        }
    }

    while (pi < p_len && p[pi] == '*')
    {
        ++pi;
    }
    return pi == p_len;
}

static size_t HashAddr(uintptr_t addr, size_t mask) noexcept
{
    const uint64_t mixed = static_cast<uint64_t>(addr) * 11400714819323198485ULL;
    return static_cast<size_t>((mixed ^ (mixed >> 32)) & mask);
}

ExtensionEntityManager::FlatAddrSlotMap::FlatAddrSlotMap()
{
    m_Table.resize(kInitialAddrMapCap);
    m_Mask = kInitialAddrMapCap - 1;
    m_Size = 0;
}

void ExtensionEntityManager::FlatAddrSlotMap::Clear() noexcept
{
    std::memset(m_Table.data(), 0, m_Table.size() * sizeof(Entry));
    m_Size = 0;
}

void ExtensionEntityManager::FlatAddrSlotMap::Rehash(size_t new_cap)
{
    std::vector<Entry> old_table = std::move(m_Table);
    m_Table.assign(new_cap, Entry{});
    m_Mask = new_cap - 1;
    m_Size = 0;

    for (const Entry& e : old_table)
    {
        if (e.addr != 0)
        {
            InsertOrAssign(e.addr, e.slot);
        }
    }
}

void ExtensionEntityManager::FlatAddrSlotMap::InsertOrAssign(uintptr_t addr, uint16_t slot)
{
    if (addr == 0) [[unlikely]]
    {
        return;
    }

    if ((m_Size + 1) * 10 >= m_Table.size() * 7) [[unlikely]]
    {
        Rehash(m_Table.size() * 2);
    }

    size_t idx = HashAddr(addr, m_Mask);
    for (;;)
    {
        if (m_Table[idx].addr == 0)
        {
            m_Table[idx].addr = addr;
            m_Table[idx].slot = slot;
            ++m_Size;
            return;
        }
        if (m_Table[idx].addr == addr)
        {
            m_Table[idx].slot = slot;
            return;
        }
        idx = (idx + 1) & m_Mask;
    }
}

void ExtensionEntityManager::FlatAddrSlotMap::Erase(uintptr_t addr) noexcept
{
    if (addr == 0 || m_Size == 0)
    {
        return;
    }

    size_t idx = HashAddr(addr, m_Mask);
    for (;;)
    {
        if (m_Table[idx].addr == 0)
        {
            return;
        }
        if (m_Table[idx].addr == addr)
        {
            break;
        }
        idx = (idx + 1) & m_Mask;
    }

    // Backward-shift deletion (zero tombstones)
    size_t empty = idx;
    size_t cur = (idx + 1) & m_Mask;
    while (m_Table[cur].addr != 0)
    {
        const size_t ideal = HashAddr(m_Table[cur].addr, m_Mask);
        const bool should_move = (cur > empty)
            ? (ideal <= empty || ideal > cur)
            : (ideal <= empty && ideal > cur);
        if (should_move)
        {
            m_Table[empty] = m_Table[cur];
            empty = cur;
        }
        cur = (cur + 1) & m_Mask;
    }

    m_Table[empty] = Entry{};
    --m_Size;
}

bool ExtensionEntityManager::FlatAddrSlotMap::Find(uintptr_t addr, uint16_t* slot_out) const noexcept
{
    if (addr == 0 || m_Size == 0)
    {
        return false;
    }

    size_t idx = HashAddr(addr, m_Mask);
    for (;;)
    {
        const uintptr_t cur_addr = m_Table[idx].addr;
        if (cur_addr == addr)
        {
            if (slot_out)
            {
                *slot_out = m_Table[idx].slot;
            }
            return true;
        }
        if (cur_addr == 0)
        {
            return false;
        }
        idx = (idx + 1) & m_Mask;
    }
}

ExtensionEntityManager::ExtensionEntityManager()
    : m_InstanceEntityOffset(0),
      m_IdentityNameOffset(static_cast<uint32_t>(offsetof(CEntityIdentity, m_name))),
      m_IdentityDesignerNameOffset(static_cast<uint32_t>(offsetof(CEntityIdentity, m_designerName))),
      m_IdentityFlagsOffset(static_cast<uint32_t>(offsetof(CEntityIdentity, m_flags)))
{
    static_assert(sizeof(IterState) == sizeof(sw_entity_iter_00001));
    static_assert(alignof(IterState) == alignof(sw_entity_iter_00001));
}

ExtensionEntityManager::~ExtensionEntityManager()
{
    Shutdown();
}

void ExtensionEntityManager::EnsureSchemaOffsets() noexcept
{
    if (m_SchemaOffsetsResolved || !g_pSDKSchema)
    {
        return;
    }

    const int32_t ent_off = g_pSDKSchema->GetOffset("CEntityInstance", "m_pEntity");
    const int32_t name_off = g_pSDKSchema->GetOffset("CEntityIdentity", "m_name");
    const int32_t des_off = g_pSDKSchema->GetOffset("CEntityIdentity", "m_designerName");
    const int32_t flags_off = g_pSDKSchema->GetOffset("CEntityIdentity", "m_flags");

    if (ent_off >= 0 && name_off >= 0 && des_off >= 0 && flags_off >= 0)
    {
        m_InstanceEntityOffset = static_cast<uint32_t>(ent_off);
        m_IdentityNameOffset = static_cast<uint32_t>(name_off);
        m_IdentityDesignerNameOffset = static_cast<uint32_t>(des_off);
        m_IdentityFlagsOffset = static_cast<uint32_t>(flags_off);
        m_SchemaOffsetsResolved = true;
    }
}

void ExtensionEntityManager::EnsureEngineSignatures() noexcept
{
    if (m_SignaturesResolved.load(std::memory_order_acquire))
    {
        return;
    }

    if (!g_pGameDataManager)
    {
        return;
    }

    auto* sigs = g_pGameDataManager->GetSignatures();
    if (!sigs)
    {
        return;
    }

    if (!m_CreateEntityByNameFn && sigs->Exists("UTIL::CreateEntityByName"))
    {
        m_CreateEntityByNameFn = reinterpret_cast<CreateEntityByNameFn>(sigs->Fetch("UTIL::CreateEntityByName"));
    }
    if (!m_DispatchSpawnFn && sigs->Exists("CBaseEntity::DispatchSpawn"))
    {
        m_DispatchSpawnFn = reinterpret_cast<DispatchSpawnFn>(sigs->Fetch("CBaseEntity::DispatchSpawn"));
    }
    if (!m_UtilRemoveFn && sigs->Exists("UTIL::Remove"))
    {
        m_UtilRemoveFn = reinterpret_cast<UtilRemoveFn>(sigs->Fetch("UTIL::Remove"));
    }

    m_SignaturesResolved.store(true, std::memory_order_release);
}

bool ExtensionEntityManager::IsOnGameThread() const noexcept
{
    if (m_BypassThreadCheck || g_mainThreadId == std::thread::id{})
    {
        return true;
    }
    return std::this_thread::get_id() == g_mainThreadId;
}

void ExtensionEntityManager::SetBackendOverridesForTesting(
    CreateEntityByNameFn create_fn,
    DispatchSpawnFn spawn_fn,
    UtilRemoveFn remove_fn,
    bool bypass_thread_check
)
{
    m_CreateEntityByNameFn = create_fn;
    m_DispatchSpawnFn = spawn_fn;
    m_UtilRemoveFn = remove_fn;
    m_BypassThreadCheck = bypass_thread_check;
    m_SignaturesResolved.store(true, std::memory_order_release);
}

const CEntityIdentity* ExtensionEntityManager::GetIdentityAtSlot(uint32_t slot) const noexcept
{
    if (!m_EntitySystem || slot >= kMaxTotalSlots) [[unlikely]]
    {
        return nullptr;
    }

    const CEntityIdentity* chunk = m_EntitySystem->m_EntityList.m_pIdentityChunks[slot / kSlotsPerChunk];
    if (!chunk)
    {
        return nullptr;
    }

    return &chunk[slot % kSlotsPerChunk];
}

CEntityInstance* ExtensionEntityManager::ReadInstance(const CEntityIdentity* ident) const noexcept
{
    return ident ? ident->m_pInstance : nullptr;
}

uint32_t ExtensionEntityManager::ReadRawEHandle(const CEntityIdentity* ident) const noexcept
{
    return ident ? ident->m_EHandle.ToInt() : SW_INVALID_ENTITY_HANDLE;
}

uint32_t ExtensionEntityManager::ReadFlags(const CEntityIdentity* ident) const noexcept
{
    const auto* raw = reinterpret_cast<const uint8_t*>(ident);
    return *reinterpret_cast<const uint32_t*>(raw + m_IdentityFlagsOffset);
}

const char* ExtensionEntityManager::ReadSymbolPtr(const CEntityIdentity* ident, uint32_t field_offset) const noexcept
{
    const auto* raw = reinterpret_cast<const uint8_t*>(ident);
    return *reinterpret_cast<const char* const*>(raw + field_offset);
}

const CEntityIdentity* ExtensionEntityManager::ReadInstanceIdentity(const CEntityInstance* instance) const noexcept
{
    if (!instance)
    {
        return nullptr;
    }
    if (!m_SchemaOffsetsResolved) [[unlikely]]
    {
        return instance->m_pEntity;
    }
    const auto* raw = reinterpret_cast<const uint8_t*>(instance);
    return *reinterpret_cast<const CEntityIdentity* const*>(raw + m_InstanceEntityOffset);
}

sw_entity_handle ExtensionEntityManager::ComputeLiveHandle(const CEntityIdentity* ident) const noexcept
{
    if (!ident)
    {
        return SW_INVALID_ENTITY_HANDLE;
    }

    const uint32_t raw_handle = ReadRawEHandle(ident);
    if (raw_handle == SW_INVALID_ENTITY_HANDLE)
    {
        return SW_INVALID_ENTITY_HANDLE;
    }

    if ((ReadFlags(ident) & kInvalidEntityFlags) != 0)
    {
        return SW_INVALID_ENTITY_HANDLE;
    }

    return raw_handle;
}

const CEntityIdentity* ExtensionEntityManager::ResolveTrackedMetadataEntity(
    const void* entity,
    uint32_t* slot_out
) const noexcept
{
    if (!m_EntitySystem || !entity)
    {
        return nullptr;
    }

    uint16_t slot = 0;
    if (!m_AddrToSlot.Find(reinterpret_cast<uintptr_t>(entity), &slot))
    {
        return nullptr;
    }

    const CEntityIdentity* ident = GetIdentityAtSlot(slot);
    if (!ident || ReadInstance(ident) != entity)
    {
        return nullptr;
    }

    const uint32_t raw_handle = ReadRawEHandle(ident);
    if (raw_handle == SW_INVALID_ENTITY_HANDLE || (raw_handle & 0x7FFFu) != slot)
    {
        return nullptr;
    }

    if (slot_out)
    {
        *slot_out = slot;
    }
    return ident;
}

const CEntityIdentity* ExtensionEntityManager::ResolveTrackedEntity(const void* entity, uint32_t* slot_out) const noexcept
{
    const CEntityIdentity* ident = ResolveTrackedMetadataEntity(entity, slot_out);
    if (!ident || (ReadFlags(ident) & kInvalidEntityFlags) != 0)
    {
        return nullptr;
    }
    return ident;
}

uint16_t ExtensionEntityManager::GetOrCreateBucket(std::string_view designer_name)
{
    auto it = m_BucketByName.find(designer_name);
    if (it != m_BucketByName.end())
    {
        return it->second;
    }

    if (m_Buckets.size() >= kInvalidBucketId) [[unlikely]]
    {
        return kInvalidBucketId;
    }

    const uint16_t idx = static_cast<uint16_t>(m_Buckets.size());
    m_Buckets.emplace_back();
    m_BucketByName.emplace(std::string(designer_name), idx);
    return idx;
}

void ExtensionEntityManager::SetBucketBit(uint16_t bucket_idx, uint32_t chunk, uint32_t word, uint64_t bit)
{
    if (bucket_idx == kInvalidBucketId)
    {
        return;
    }

    DesignerBucket& b = m_Buckets[bucket_idx];
    if (!b.chunk_words[chunk])
    {
        b.chunk_words[chunk] = std::make_unique<std::array<uint64_t, kWordsPerChunk>>();
    }
    (*b.chunk_words[chunk])[word] |= bit;
    b.chunk_mask |= (1ULL << chunk);
}

void ExtensionEntityManager::ClearBucketBit(uint16_t bucket_idx, uint32_t chunk, uint32_t word, uint64_t bit) noexcept
{
    if (bucket_idx >= m_Buckets.size())
    {
        return;
    }

    DesignerBucket& b = m_Buckets[bucket_idx];
    auto& cw = b.chunk_words[chunk];
    if (!cw)
    {
        return;
    }

    (*cw)[word] &= ~bit;
    uint64_t any = 0;
    for (uint64_t w : *cw)
    {
        any |= w;
    }
    if (any == 0)
    {
        b.chunk_mask &= ~(1ULL << chunk);
    }
}

void ExtensionEntityManager::RegisterIdentityAtSlot(
    uint32_t slot,
    const CEntityIdentity* ident,
    CEntityInstance* instance
)
{
    const uint32_t chunk = slot / kSlotsPerChunk;
    const uint32_t offset = slot % kSlotsPerChunk;
    const uint32_t word = offset / 64;
    const uint64_t bit = 1ULL << (offset % 64);

    if (!m_Chunks[chunk])
    {
        m_Chunks[chunk] = std::make_unique<EntityChunkMeta>();
    }
    EntityChunkMeta& meta = *m_Chunks[chunk];

    const char* raw_des = ReadSymbolPtr(ident, m_IdentityDesignerNameOffset);
    const char* safe_des = raw_des ? raw_des : "";
    const size_t des_len = std::strlen(safe_des);
    const uint16_t clamped_len = des_len > 0xFFFFu ? 0xFFFFu : static_cast<uint16_t>(des_len);

    // If this slot already held an old entry without a delete callback, clean its old state first.
    const uintptr_t new_addr = reinterpret_cast<uintptr_t>(instance);
    if ((meta.live_bits[word] & bit) != 0)
    {
        if (meta.bucket_id[offset] != kInvalidBucketId)
        {
            ClearBucketBit(meta.bucket_id[offset], chunk, word, bit);
        }
        if (meta.instance_addr[offset] != 0 && meta.instance_addr[offset] != new_addr)
        {
            m_AddrToSlot.Erase(meta.instance_addr[offset]);
        }
    }

    const uint16_t bucket_idx = GetOrCreateBucket(std::string_view(safe_des, des_len));

    meta.live_bits[word] |= bit;
    meta.designer_prefix8[offset] = PackPrefix8(safe_des, des_len);
    meta.designer_len[offset] = clamped_len;
    meta.bucket_id[offset] = bucket_idx;
    meta.designer_ptr[offset] = raw_des;
    meta.instance_addr[offset] = new_addr;
    m_ChunkMask |= (1ULL << chunk);

    SetBucketBit(bucket_idx, chunk, word, bit);
    m_AddrToSlot.InsertOrAssign(new_addr, static_cast<uint16_t>(slot));
}

void ExtensionEntityManager::UnregisterSlot(uint32_t slot, uintptr_t instance_addr) noexcept
{
    if (instance_addr != 0)
    {
        m_AddrToSlot.Erase(instance_addr);
    }

    if (slot >= kMaxTotalSlots)
    {
        return;
    }

    const uint32_t chunk = slot / kSlotsPerChunk;
    const uint32_t offset = slot % kSlotsPerChunk;
    const uint32_t word = offset / 64;
    const uint64_t bit = 1ULL << (offset % 64);

    auto& meta_ptr = m_Chunks[chunk];
    if (!meta_ptr)
    {
        return;
    }

    EntityChunkMeta& meta = *meta_ptr;
    if ((meta.live_bits[word] & bit) == 0)
    {
        return;
    }

    meta.live_bits[word] &= ~bit;
    if (meta.bucket_id[offset] != kInvalidBucketId)
    {
        ClearBucketBit(meta.bucket_id[offset], chunk, word, bit);
        meta.bucket_id[offset] = kInvalidBucketId;
    }
    meta.designer_prefix8[offset] = 0;
    meta.designer_len[offset] = 0;
    meta.designer_ptr[offset] = nullptr;
    if (meta.instance_addr[offset] != 0 && meta.instance_addr[offset] != instance_addr)
    {
        m_AddrToSlot.Erase(meta.instance_addr[offset]);
    }
    meta.instance_addr[offset] = 0;

    uint64_t any = 0;
    for (uint64_t w : meta.live_bits)
    {
        any |= w;
    }
    if (any == 0)
    {
        m_ChunkMask &= ~(1ULL << chunk);
    }
}

void ExtensionEntityManager::SyncFromEntitySystem(CEntitySystem* entity_system)
{
    PROFILE_FUNCTION();

    m_EntitySystem = entity_system;
    EnsureSchemaOffsets();
    m_CachedGameRulesProxyHandle = SW_INVALID_ENTITY_HANDLE;

    // Reset current bitsets & address map cleanly while keeping allocated chunk buffers warm.
    m_ChunkMask = 0;
    for (auto& chunk : m_Chunks)
    {
        if (chunk)
        {
            chunk->live_bits.fill(0);
            chunk->designer_prefix8.fill(0);
            chunk->designer_len.fill(0);
            chunk->bucket_id.fill(kInvalidBucketId);
            chunk->designer_ptr.fill(nullptr);
            chunk->instance_addr.fill(0);
        }
    }
    for (auto& bucket : m_Buckets)
    {
        bucket.chunk_mask = 0;
        for (auto& cw : bucket.chunk_words)
        {
            if (cw)
            {
                cw->fill(0);
            }
        }
    }
    m_AddrToSlot.Clear();

    if (!m_EntitySystem)
    {
        return;
    }

    for (uint32_t c = 0; c < kMaxChunks; ++c)
    {
        const CEntityIdentity* chunk_ptr = m_EntitySystem->m_EntityList.m_pIdentityChunks[c];
        if (!chunk_ptr)
        {
            continue;
        }

        for (uint32_t off = 0; off < kSlotsPerChunk; ++off)
        {
            const uint32_t slot = c * kSlotsPerChunk + off;
            const CEntityIdentity* ident = &chunk_ptr[off];
            CEntityInstance* inst = ReadInstance(ident);
            if (!inst)
            {
                continue;
            }

            const sw_entity_handle h = ComputeLiveHandle(ident);
            if (h == SW_INVALID_ENTITY_HANDLE || (h & 0x7FFFu) != slot)
            {
                continue;
            }

            RegisterIdentityAtSlot(slot, ident, inst);
        }
    }
}

void ExtensionEntityManager::OnEntityCreated(CEntityInstance* entity)
{
    if (!entity || !m_EntitySystem)
    {
        return;
    }

    EnsureSchemaOffsets();

    const CEntityIdentity* ident = ReadInstanceIdentity(entity);
    if (!ident)
    {
        return;
    }

    const uint32_t raw_handle = ReadRawEHandle(ident);
    if (raw_handle == SW_INVALID_ENTITY_HANDLE)
    {
        return;
    }

    const uint32_t slot = raw_handle & 0x7FFFu;
    if (slot >= kMaxTotalSlots)
    {
        return;
    }

    RegisterIdentityAtSlot(slot, ident, entity);
}

void ExtensionEntityManager::OnEntityDeleted(CEntityInstance* entity)
{
    if (!entity)
    {
        return;
    }

    uint16_t tracked_slot = 0;
    const uintptr_t addr = reinterpret_cast<uintptr_t>(entity);
    if (m_AddrToSlot.Find(addr, &tracked_slot))
    {
        UnregisterSlot(tracked_slot, addr);
        return;
    }

    const CEntityIdentity* ident = ReadInstanceIdentity(entity);
    if (!ident)
    {
        return;
    }

    const uint32_t raw_handle = ReadRawEHandle(ident);
    if (raw_handle != SW_INVALID_ENTITY_HANDLE)
    {
        UnregisterSlot(raw_handle & 0x7FFFu, addr);
    }
}

void ExtensionEntityManager::OnMapUnload()
{
    m_CachedGameRulesProxyHandle = SW_INVALID_ENTITY_HANDLE;
}

void ExtensionEntityManager::Shutdown()
{
    m_EntitySystem = nullptr;
    m_ChunkMask = 0;
    for (auto& c : m_Chunks)
    {
        c.reset();
    }
    m_Buckets.clear();
    m_BucketByName.clear();
    m_AddrToSlot.Clear();
    m_CachedGameRulesProxyHandle = SW_INVALID_ENTITY_HANDLE;
    m_GameRulesOffset = -2;
}

void ExtensionEntityManager::PrimeIteratorCursor(IterState* st) const noexcept
{
    st->kind = st->orig_kind;
    st->word_cursor = 0;
    st->word_bits = 0;

    if (st->kind == IterMatchKind::Exact)
    {
        if (!st->exact_bucket && st->pattern)
        {
            auto it = m_BucketByName.find(std::string_view(st->pattern, st->pattern_len));
            if (it != m_BucketByName.end())
            {
                st->exact_bucket = &m_Buckets[it->second];
            }
        }

        if (!st->exact_bucket || st->exact_bucket->chunk_mask == 0)
        {
            st->chunk_mask = 0;
            st->kind = IterMatchKind::Exhausted;
            return;
        }
        st->chunk_mask = st->exact_bucket->chunk_mask;
    }
    else
    {
        if (m_ChunkMask == 0)
        {
            st->chunk_mask = 0;
            st->kind = IterMatchKind::Exhausted;
            return;
        }
        st->chunk_mask = m_ChunkMask;
    }

    if (!LoadNextNonEmptyWord(st))
    {
        st->kind = IterMatchKind::Exhausted;
    }
}

bool ExtensionEntityManager::LoadNextNonEmptyWord(IterState* st) const noexcept
{
    while (st->chunk_mask != 0)
    {
        const uint32_t c = static_cast<uint32_t>(std::countr_zero(st->chunk_mask));
        const uint32_t first_word = (st->word_cursor / kWordsPerChunk == c)
            ? (st->word_cursor % kWordsPerChunk)
            : 0u;

        const std::array<uint64_t, kWordsPerChunk>* words = nullptr;
        if (st->kind == IterMatchKind::Exact)
        {
            words = st->exact_bucket->chunk_words[c].get();
        }
        else if (m_Chunks[c])
        {
            words = &m_Chunks[c]->live_bits;
        }

        if (words)
        {
            for (uint32_t w = first_word; w < kWordsPerChunk; ++w)
            {
                const uint64_t bits = (*words)[w];
                if (bits != 0)
                {
                    st->word_cursor = static_cast<uint16_t>(c * kWordsPerChunk + w);
                    st->word_bits = bits;
                    return true;
                }
            }
        }

        st->chunk_mask &= (st->chunk_mask - 1ULL);
        if (st->chunk_mask != 0)
        {
            const uint32_t next_c = static_cast<uint32_t>(std::countr_zero(st->chunk_mask));
            st->word_cursor = static_cast<uint16_t>(next_c * kWordsPerChunk);
        }
    }

    st->word_bits = 0;
    st->word_cursor = static_cast<uint16_t>(kTotalWords);
    return false;
}

sw_status ExtensionEntityManager::IterInit(sw_entity_iter_00001* iter, const char* designer_pattern) noexcept
{
    if (!iter) [[unlikely]]
    {
        return SW_E_INVALID_ARG;
    }
    if (!m_EntitySystem) [[unlikely]]
    {
        return SW_E_INVALID_OPERATION;
    }

    EnsureSchemaOffsets();

    auto* st = reinterpret_cast<IterState*>(iter);
    std::memset(st, 0, sizeof(IterState));
    st->magic = kIterMagic;

    // Null or empty matches all live entities.
    if (!designer_pattern || designer_pattern[0] == '\0')
    {
        st->orig_kind = IterMatchKind::MatchAll;
        PrimeIteratorCursor(st);
        return SW_OK;
    }

    const size_t pat_len = std::strlen(designer_pattern);
    if (pat_len > 0xFFFFu) [[unlikely]]
    {
        return SW_E_INVALID_ARG;
    }

    size_t star_count = 0;
    size_t qmark_count = 0;
    size_t first_wild = pat_len;
    for (size_t i = 0; i < pat_len; ++i)
    {
        const char ch = designer_pattern[i];
        if (ch == '*')
        {
            ++star_count;
            if (first_wild == pat_len)
            {
                first_wild = i;
            }
        }
        else if (ch == '?')
        {
            ++qmark_count;
            if (first_wild == pat_len)
            {
                first_wild = i;
            }
        }
    }

    // All-'*' pattern ("*", "**", ...) -> MatchAll
    if (star_count == pat_len)
    {
        st->orig_kind = IterMatchKind::MatchAll;
        PrimeIteratorCursor(st);
        return SW_OK;
    }

    // Exact designer name (no '*' and no '?') -> O(K) DesignerBucket fast path
    if (star_count == 0 && qmark_count == 0)
    {
        st->orig_kind = IterMatchKind::Exact;
        st->pattern = designer_pattern;
        st->pattern_len = static_cast<uint16_t>(pat_len);
        st->min_len = static_cast<uint16_t>(pat_len);

        auto it = m_BucketByName.find(std::string_view(designer_pattern, pat_len));
        if (it != m_BucketByName.end())
        {
            st->exact_bucket = &m_Buckets[it->second];
        }
        PrimeIteratorCursor(st);
        return SW_OK;
    }

    // Pure prefix: "prefix*" (or "prefix**...") with no '?' and all '*' strictly at the tail
    if (qmark_count == 0 && first_wild > 0 && first_wild + star_count == pat_len)
    {
        const size_t prefix_len = first_wild;
        st->pattern = designer_pattern;
        st->pattern_len = static_cast<uint16_t>(prefix_len);
        st->min_len = static_cast<uint16_t>(prefix_len);
        st->prefix8_val = PackPrefix8(designer_pattern, prefix_len);
        st->prefix8_mask = Prefix8Mask(prefix_len);
        st->orig_kind = (prefix_len <= 8) ? IterMatchKind::PrefixShort : IterMatchKind::PrefixLong;
        PrimeIteratorCursor(st);
        return SW_OK;
    }

    // Pure suffix: "*suffix" (or "**suffix") with all '*' strictly at the head and no '?'
    if (qmark_count == 0 && first_wild == 0)
    {
        size_t lead_stars = 0;
        while (lead_stars < pat_len && designer_pattern[lead_stars] == '*')
        {
            ++lead_stars;
        }
        if (lead_stars == star_count)
        {
            const size_t suffix_len = pat_len - lead_stars;
            st->orig_kind = IterMatchKind::Suffix;
            st->pattern = designer_pattern + lead_stars;
            st->pattern_len = static_cast<uint16_t>(suffix_len);
            st->min_len = static_cast<uint16_t>(suffix_len);
            PrimeIteratorCursor(st);
            return SW_OK;
        }
    }

    // General glob pattern ("weapon_*_silencer", "info_player_?t", etc.)
    st->orig_kind = IterMatchKind::Glob;
    st->pattern = designer_pattern;
    st->pattern_len = static_cast<uint16_t>(pat_len);
    st->min_len = static_cast<uint16_t>(pat_len - star_count);
    if (first_wild > 0)
    {
        st->prefix8_val = PackPrefix8(designer_pattern, first_wild);
        st->prefix8_mask = Prefix8Mask(first_wild);
    }
    PrimeIteratorCursor(st);
    return SW_OK;
}

sw_status ExtensionEntityManager::IterReset(sw_entity_iter_00001* iter) noexcept
{
    if (!iter) [[unlikely]]
    {
        return SW_E_INVALID_ARG;
    }
    if (!m_EntitySystem) [[unlikely]]
    {
        return SW_E_INVALID_OPERATION;
    }

    auto* st = reinterpret_cast<IterState*>(iter);
    if (st->magic != kIterMagic || st->orig_kind == IterMatchKind::Uninitialized) [[unlikely]]
    {
        return SW_E_INVALID_ARG;
    }

    PrimeIteratorCursor(st);
    return SW_OK;
}

template <bool EmitHandles, typename OutElem>
uint32_t ExtensionEntityManager::StepBatchImpl(
    IterState* st,
    OutElem* out_buf,
    uint32_t capacity
) const noexcept
{
    if (!m_EntitySystem || !st || st->magic != kIterMagic || st->kind == IterMatchKind::Exhausted || capacity == 0)
    {
        return 0;
    }

    uint32_t written = 0;
    const IterMatchKind kind = st->kind;
    const uint64_t p8_val = st->prefix8_val;
    const uint64_t p8_mask = st->prefix8_mask;
    const uint16_t min_len = st->min_len;
    const uint16_t pat_len = st->pattern_len;
    const char* pat = st->pattern;

    while (written < capacity)
    {
        while (st->word_bits == 0)
        {
            ++st->word_cursor;
            if ((st->word_cursor % kWordsPerChunk) == 0)
            {
                st->chunk_mask &= (st->chunk_mask - 1ULL);
                if (st->chunk_mask != 0)
                {
                    const uint32_t next_c = static_cast<uint32_t>(std::countr_zero(st->chunk_mask));
                    st->word_cursor = static_cast<uint16_t>(next_c * kWordsPerChunk);
                }
            }
            if (!LoadNextNonEmptyWord(st))
            {
                st->kind = IterMatchKind::Exhausted;
                return written;
            }
        }

        const uint32_t bit_idx = static_cast<uint32_t>(std::countr_zero(st->word_bits));
        st->word_bits &= (st->word_bits - 1ULL);

        const uint32_t chunk = st->word_cursor / kWordsPerChunk;
        const uint32_t word_in_chunk = st->word_cursor % kWordsPerChunk;
        const uint32_t offset = word_in_chunk * 64 + bit_idx;
        const uint32_t slot = chunk * kSlotsPerChunk + offset;

        const EntityChunkMeta* meta = m_Chunks[chunk].get();
        if (!meta) [[unlikely]]
        {
            continue;
        }

        // Verify slot wasn't unregistered mid-iteration after word_bits was loaded.
        if ((meta->live_bits[word_in_chunk] & (1ULL << bit_idx)) == 0) [[unlikely]]
        {
            continue;
        }

        // Register-level SoA pre-filters BEFORE touching CEntityIdentity memory!
        if (kind == IterMatchKind::PrefixShort)
        {
            if (meta->designer_len[offset] < min_len || (meta->designer_prefix8[offset] & p8_mask) != p8_val)
            {
                continue;
            }
        }
        else if (kind == IterMatchKind::PrefixLong)
        {
            if (meta->designer_len[offset] < min_len || meta->designer_prefix8[offset] != p8_val)
            {
                continue;
            }
        }
        else if (kind == IterMatchKind::Suffix)
        {
            if (meta->designer_len[offset] < min_len)
            {
                continue;
            }
        }
        else if (kind == IterMatchKind::Glob)
        {
            if (meta->designer_len[offset] < min_len || (meta->designer_prefix8[offset] & p8_mask) != p8_val)
            {
                continue;
            }
        }

        const CEntityIdentity* ident = GetIdentityAtSlot(slot);
        if (!ident) [[unlikely]]
        {
            continue;
        }

        CEntityInstance* instance = ReadInstance(ident);
        if (!instance) [[unlikely]]
        {
            continue;
        }

        const sw_entity_handle live_handle = ComputeLiveHandle(ident);
        if (live_handle == SW_INVALID_ENTITY_HANDLE || (live_handle & 0x7FFFu) != slot) [[unlikely]]
        {
            continue;
        }

        if (kind != IterMatchKind::MatchAll)
        {
            const char* raw_des = ReadSymbolPtr(ident, m_IdentityDesignerNameOffset);
            const char* safe_des = raw_des ? raw_des : "";

            if (kind == IterMatchKind::Exact)
            {
                // Fast pointer check when interned pointer unchanged, fallback to memcmp.
                if (raw_des != meta->designer_ptr[offset]) [[unlikely]]
                {
                    if (std::strlen(safe_des) != pat_len || std::memcmp(safe_des, pat, pat_len) != 0)
                    {
                        continue;
                    }
                }
            }
            else if (kind == IterMatchKind::PrefixShort)
            {
                if (raw_des != meta->designer_ptr[offset]) [[unlikely]]
                {
                    if (std::strncmp(safe_des, pat, pat_len) != 0)
                    {
                        continue;
                    }
                }
            }
            else if (kind == IterMatchKind::PrefixLong)
            {
                const size_t actual_len = (raw_des == meta->designer_ptr[offset])
                    ? static_cast<size_t>(meta->designer_len[offset])
                    : std::strlen(safe_des);
                if (actual_len < pat_len || std::memcmp(safe_des + 8, pat + 8, pat_len - 8) != 0)
                {
                    continue;
                }
                if (raw_des != meta->designer_ptr[offset] && std::memcmp(safe_des, pat, 8) != 0) [[unlikely]]
                {
                    continue;
                }
            }
            else if (kind == IterMatchKind::Suffix)
            {
                const size_t actual_len = (raw_des == meta->designer_ptr[offset])
                    ? static_cast<size_t>(meta->designer_len[offset])
                    : std::strlen(safe_des);
                if (actual_len < pat_len || std::memcmp(safe_des + (actual_len - pat_len), pat, pat_len) != 0)
                {
                    continue;
                }
            }
            else if (kind == IterMatchKind::Glob)
            {
                const size_t actual_len = (raw_des == meta->designer_ptr[offset])
                    ? static_cast<size_t>(meta->designer_len[offset])
                    : std::strlen(safe_des);
                if (!MatchGlobLinear(safe_des, actual_len, pat, pat_len))
                {
                    continue;
                }
            }
        }

        if constexpr (EmitHandles)
        {
            out_buf[written++] = live_handle;
        }
        else
        {
            out_buf[written++] = instance;
        }
    }

    return written;
}

void* ExtensionEntityManager::IterNext(sw_entity_iter_00001* iter) noexcept
{
    void* out = nullptr;
    return StepBatchImpl<false>(reinterpret_cast<IterState*>(iter), &out, 1) == 1 ? out : nullptr;
}

sw_entity_handle ExtensionEntityManager::IterNextHandle(sw_entity_iter_00001* iter) noexcept
{
    sw_entity_handle out = SW_INVALID_ENTITY_HANDLE;
    return StepBatchImpl<true>(reinterpret_cast<IterState*>(iter), &out, 1) == 1
        ? out
        : SW_INVALID_ENTITY_HANDLE;
}

uint32_t ExtensionEntityManager::IterNextBatch(
    sw_entity_iter_00001* iter,
    void** entities_out,
    uint32_t capacity
) noexcept
{
    if (capacity > 0 && !entities_out) [[unlikely]]
    {
        return 0;
    }
    return StepBatchImpl<false>(reinterpret_cast<IterState*>(iter), entities_out, capacity);
}

uint32_t ExtensionEntityManager::IterNextHandleBatch(
    sw_entity_iter_00001* iter,
    sw_entity_handle* handles_out,
    uint32_t capacity
) noexcept
{
    if (capacity > 0 && !handles_out) [[unlikely]]
    {
        return 0;
    }
    return StepBatchImpl<true>(reinterpret_cast<IterState*>(iter), handles_out, capacity);
}

bool ExtensionEntityManager::IsValid(const void* entity) const noexcept
{
    return ResolveTrackedEntity(entity) != nullptr;
}

bool ExtensionEntityManager::IsHandleValid(sw_entity_handle handle) const noexcept
{
    return GetByHandle(handle) != nullptr;
}

void* ExtensionEntityManager::GetByHandle(sw_entity_handle handle) const noexcept
{
    if (!m_EntitySystem || handle == SW_INVALID_ENTITY_HANDLE)
    {
        return nullptr;
    }

    const uint32_t slot = handle & 0x7FFFu;
    const CEntityIdentity* ident = GetIdentityAtSlot(slot);
    if (!ident)
    {
        return nullptr;
    }

    if (ComputeLiveHandle(ident) != handle)
    {
        return nullptr;
    }

    return ReadInstance(ident);
}

void* ExtensionEntityManager::GetByIndex(uint32_t index) const noexcept
{
    if (!m_EntitySystem || index >= kMaxTotalSlots)
    {
        return nullptr;
    }

    const uint32_t chunk = index / kSlotsPerChunk;
    const uint32_t offset = index % kSlotsPerChunk;
    const EntityChunkMeta* meta = m_Chunks[chunk].get();
    if (!meta || (meta->live_bits[offset / 64] & (1ULL << (offset % 64))) == 0)
    {
        return nullptr;
    }

    const CEntityIdentity* ident = GetIdentityAtSlot(index);
    if (!ident)
    {
        return nullptr;
    }

    const sw_entity_handle h = ComputeLiveHandle(ident);
    if (h == SW_INVALID_ENTITY_HANDLE || (h & 0x7FFFu) != index)
    {
        return nullptr;
    }

    return ReadInstance(ident);
}

sw_entity_handle ExtensionEntityManager::GetHandle(const void* entity) const noexcept
{
    const CEntityIdentity* ident = ResolveTrackedEntity(entity);
    return ident ? ComputeLiveHandle(ident) : SW_INVALID_ENTITY_HANDLE;
}

sw_entity_handle ExtensionEntityManager::HandleFromPacked(uint32_t packed_handle) const noexcept
{
    if (!m_EntitySystem || (packed_handle & 0x00FFFFFFu) == SW_INVALID_PACKED_ENTITY_HANDLE)
    {
        return SW_INVALID_ENTITY_HANDLE;
    }

    const uint32_t index = packed_handle & 0x3FFFu;
    const uint32_t serial10 = (packed_handle >> 14) & 0x3FFu;

    const CEntityIdentity* ident = GetIdentityAtSlot(index);
    if (!ident || !ReadInstance(ident))
    {
        return SW_INVALID_ENTITY_HANDLE;
    }

    const sw_entity_handle live_handle = ComputeLiveHandle(ident);
    if (live_handle == SW_INVALID_ENTITY_HANDLE || (live_handle & 0x7FFFu) != index)
    {
        return SW_INVALID_ENTITY_HANDLE;
    }

    const uint32_t live_serial = (live_handle >> 15) & 0x1FFFFu;
    if ((live_serial & 0x3FFu) != serial10)
    {
        return SW_INVALID_ENTITY_HANDLE;
    }

    return live_handle;
}

uint32_t ExtensionEntityManager::HandleToPacked(sw_entity_handle handle) const noexcept
{
    if (!IsHandleValid(handle))
    {
        return SW_INVALID_PACKED_ENTITY_HANDLE;
    }

    const uint32_t index = handle & 0x7FFFu;
    if (index >= kMaxNetworkedEdicts)
    {
        return SW_INVALID_PACKED_ENTITY_HANDLE;
    }

    const uint32_t serial = (handle >> 15) & 0x1FFFFu;
    return index | ((serial & 0x3FFu) << 14);
}

void* ExtensionEntityManager::GetGameRules() noexcept
{
    if (!m_EntitySystem)
    {
        return nullptr;
    }

    EnsureSchemaOffsets();
    if (m_GameRulesOffset == -2)
    {
        m_GameRulesOffset = g_pSDKSchema
            ? g_pSDKSchema->GetOffset("CCSGameRulesProxy", "m_pGameRules")
            : -1;
    }
    if (m_GameRulesOffset < 0)
    {
        return nullptr;
    }

    void* proxy = GetByHandle(m_CachedGameRulesProxyHandle);
    if (!proxy)
    {
        sw_entity_iter_00001 it;
        if (IterInit(&it, "cs_gamerules") == SW_OK)
        {
            proxy = IterNext(&it);
            m_CachedGameRulesProxyHandle = proxy ? GetHandle(proxy) : SW_INVALID_ENTITY_HANDLE;
        }
    }

    if (!proxy)
    {
        return nullptr;
    }

    const auto* raw = reinterpret_cast<const uint8_t*>(proxy);
    return *reinterpret_cast<void* const*>(raw + m_GameRulesOffset);
}

uint32_t ExtensionEntityManager::GetIndex(const void* entity) const noexcept
{
    uint32_t slot = SW_INVALID_ENTITY_INDEX;
    return ResolveTrackedMetadataEntity(entity, &slot) ? slot : SW_INVALID_ENTITY_INDEX;
}

const char* ExtensionEntityManager::GetDesignerName(const void* entity) const noexcept
{
    const CEntityIdentity* ident = ResolveTrackedMetadataEntity(entity);
    if (!ident)
    {
        return nullptr;
    }
    const char* s = ReadSymbolPtr(ident, m_IdentityDesignerNameOffset);
    return s ? s : "";
}

const char* ExtensionEntityManager::GetName(const void* entity) const noexcept
{
    const CEntityIdentity* ident = ResolveTrackedMetadataEntity(entity);
    if (!ident)
    {
        return nullptr;
    }
    const char* s = ReadSymbolPtr(ident, m_IdentityNameOffset);
    return s ? s : "";
}

sw_status ExtensionEntityManager::CreateByName(
    const char* designer_name,
    int32_t forced_index,
    void** entity_out
)
{
    PROFILE_FUNCTION();

    if (!designer_name || designer_name[0] == '\0' || !entity_out || forced_index < -1)
    {
        return SW_E_INVALID_ARG;
    }

    if (!m_EntitySystem || !IsOnGameThread())
    {
        return SW_E_INVALID_OPERATION;
    }

    if (forced_index >= static_cast<int32_t>(kMaxTotalSlots - 1))
    {
        return SW_E_INVALID_ARG;
    }

    EnsureEngineSignatures();
    if (!m_CreateEntityByNameFn)
    {
        *entity_out = nullptr;
        return SW_E_FAILED;
    }

    void* created = m_CreateEntityByNameFn(designer_name, forced_index);
    if (!created)
    {
        *entity_out = nullptr;
        return SW_E_FAILED;
    }

    OnEntityCreated(static_cast<CEntityInstance*>(created));
    *entity_out = created;
    return SW_OK;
}

sw_status ExtensionEntityManager::Spawn(void* entity, void* entity_key_values)
{
    PROFILE_FUNCTION();

    if (!entity)
    {
        return SW_E_INVALID_ARG;
    }

    if (!m_EntitySystem || !IsOnGameThread())
    {
        return SW_E_INVALID_OPERATION;
    }

    if (!IsValid(entity))
    {
        return SW_E_INVALID_ARG;
    }

    EnsureEngineSignatures();
    if (!m_DispatchSpawnFn)
    {
        return SW_E_FAILED;
    }

    m_DispatchSpawnFn(entity, entity_key_values);
    return SW_OK;
}

sw_status ExtensionEntityManager::Despawn(void* entity)
{
    PROFILE_FUNCTION();

    if (!entity)
    {
        return SW_E_INVALID_ARG;
    }

    if (!m_EntitySystem || !IsOnGameThread())
    {
        return SW_E_INVALID_OPERATION;
    }

    if (!IsValid(entity))
    {
        return SW_E_INVALID_ARG;
    }

    EnsureEngineSignatures();
    if (!m_UtilRemoveFn)
    {
        return SW_E_FAILED;
    }

    m_UtilRemoveFn(entity);
    return SW_OK;
}

sw_status ExtensionEntityManager::SetTransmitState(
    const void* entity,
    int32_t player_id,
    bool transmitting
)
{
    PROFILE_FUNCTION();

    uint32_t ent_idx = SW_INVALID_ENTITY_INDEX;
    if (!ResolveTrackedEntity(entity, &ent_idx))
    {
        return SW_E_INVALID_ARG;
    }

    if (ent_idx >= kMaxNetworkedEdicts)
    {
        return SW_E_INVALID_OPERATION;
    }

    if (!g_pPlayerManager)
    {
        return SW_E_INVALID_OPERATION;
    }

    const bool should_block = !transmitting;
    const int32_t cap = g_pPlayerManager->GetPlayerCap();

    if (player_id == SW_ALL_PLAYERS)
    {
        for (int32_t i = 0; i < cap; ++i)
        {
            if (static_cast<uint32_t>(i + 1) == ent_idx)
            {
                continue;
            }
            auto* player = g_pPlayerManager->GetPlayer(i);
            if (!player)
            {
                continue;
            }
            auto& bv = player->GetBlockedTransmittingBits();
            if (!should_block && bv.blockedCount.load(std::memory_order_acquire) == 0)
            {
                continue;
            }
            std::lock_guard<std::mutex> lock(bv.mutex);
            if (should_block)
            {
                bv.Block(static_cast<int>(ent_idx));
            }
            else
            {
                bv.Unblock(static_cast<int>(ent_idx));
            }
        }
        return SW_OK;
    }

    if (player_id < 0 || player_id >= cap)
    {
        return SW_E_INVALID_ARG;
    }

    auto* player = g_pPlayerManager->GetPlayer(player_id);
    if (!player)
    {
        return SW_E_INVALID_ARG;
    }

    if (static_cast<uint32_t>(player_id + 1) == ent_idx)
    {
        return SW_OK;
    }

    auto& bv = player->GetBlockedTransmittingBits();
    if (!should_block && bv.blockedCount.load(std::memory_order_acquire) == 0)
    {
        return SW_OK;
    }
    std::lock_guard<std::mutex> lock(bv.mutex);
    if (should_block)
    {
        bv.Block(static_cast<int>(ent_idx));
    }
    else
    {
        bv.Unblock(static_cast<int>(ent_idx));
    }
    return SW_OK;
}

sw_status ExtensionEntityManager::IsTransmitting(
    const void* entity,
    int32_t player_id,
    int32_t* transmitting_out
) const
{
    PROFILE_FUNCTION();

    if (!transmitting_out)
    {
        return SW_E_INVALID_ARG;
    }

    uint32_t ent_idx = SW_INVALID_ENTITY_INDEX;
    if (!ResolveTrackedEntity(entity, &ent_idx))
    {
        return SW_E_INVALID_ARG;
    }

    if (ent_idx >= kMaxNetworkedEdicts)
    {
        return SW_E_INVALID_OPERATION;
    }

    if (!g_pPlayerManager || player_id < 0 || player_id >= g_pPlayerManager->GetPlayerCap())
    {
        return SW_E_INVALID_ARG;
    }

    auto* player = g_pPlayerManager->GetPlayer(player_id);
    if (!player)
    {
        return SW_E_INVALID_ARG;
    }

    if (static_cast<uint32_t>(player_id + 1) == ent_idx)
    {
        *transmitting_out = 1;
        return SW_OK;
    }

    auto& bv = player->GetBlockedTransmittingBits();
    if (bv.blockedCount.load(std::memory_order_acquire) == 0)
    {
        *transmitting_out = 1;
        return SW_OK;
    }
    std::lock_guard<std::mutex> lock(bv.mutex);
    *transmitting_out = bv.blockedTransmitBits.IsBitSet(static_cast<int>(ent_idx)) ? 0 : 1;
    return SW_OK;
}
