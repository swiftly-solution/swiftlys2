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

#ifndef src_utils_bitvec_h
#define src_utils_bitvec_h

#include <algorithm>
#include <bit>
#include <cstdint>
#include <iterator>

template<int N>
class CBitVector
{
public:
    bool IsBitSet(int bit)
    {
        if (bit < 0 || bit >= N) return false;
        return (m_uData[bit >> 6] & (1ULL << (bit & 63))) != 0;
    }

    void Set(int bit)
    {
        if (bit < 0 || bit >= N) return;
        m_uData[bit >> 6] |= (1ULL << (bit & 63));
    }

    uint64_t GetQWord(int qword)
    {
        if (qword < 0 || qword >= NUM_QWORDS) return 0;
        return m_uData[qword];
    }

    void SetDWord(int dword, uint32_t value)
    {
        if (dword < 0 || dword >= NUM_QWORDS * 2) return;
        int shift = (dword & 1) * 32;
        int word = dword >> 1;
        uint64_t data = (m_uData[word] & ~(0xFFFFFFFFULL << shift)) | (static_cast<uint64_t>(value) << shift);
        if (word == NUM_QWORDS - 1 && (N & 63)) data &= (1ULL << (N & 63)) - 1;
        m_uData[word] = data;
    }

    void Clear(int bit)
    {
        if (bit < 0 || bit >= N) return;
        m_uData[bit >> 6] &= ~(1ULL << (bit & 63));
    }

    void ClearAll()
    {
        std::fill(std::begin(m_uData), std::end(m_uData), 0ULL);
    }

    void SetAll()
    {
        std::fill(std::begin(m_uData), std::end(m_uData), ~0ULL);
        if (N & 63) m_uData[NUM_QWORDS - 1] &= (1ULL << (N & 63)) - 1;
    }

    void CopyFrom(CBitVector<N>& src)
    {
        for (int i = 0; i < NUM_QWORDS; i++)
            m_uData[i] = src.GetQWord(i);
    }

    void Filter(CBitVector<N>& filter)
    {
        for (int i = 0; i < NUM_QWORDS; i++)
        {
            auto qword_data = filter.GetQWord(i);
            if (qword_data != 0) m_uData[i] &= ~qword_data;
        }
    }

    uint64_t GetQWordUnchecked(int qword) const noexcept
    {
        return m_uData[qword];
    }

    void ClearQWordUnchecked(int qword) noexcept
    {
        m_uData[qword] = 0ULL;
    }

    void MaskOutQWordUnchecked(int qword, uint64_t mask) noexcept
    {
        m_uData[qword] &= ~mask;
    }

    void MergeQWordUnchecked(int qword, uint64_t mask) noexcept
    {
        m_uData[qword] |= mask;
    }

    template<typename Fn>
    void ForEachSetBit(Fn&& fn) const noexcept
    {
        for (int q = 0; q < NUM_QWORDS; ++q)
        {
            uint64_t m = m_uData[q];
            while (m != 0)
            {
                const int bit = std::countr_zero(m);
                m &= (m - 1ULL);
                fn((q << 6) + bit);
            }
        }
    }

private:
    enum
    {
        NUM_QWORDS = (N + 63) >> 6
    };

    uint64_t m_uData[NUM_QWORDS] = {};
};

#endif
