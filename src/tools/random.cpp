/************************************************************************************************
 *  SwiftlyS2 is a scripting framework for Source2-based games.
 *  Copyright (C) 2023-2026 Swiftly Solution SRL via Sava Andrei-Sebastian and it's contributors (samyycX)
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

#include "random.h"

#include <chrono>
#include <random>

static std::mt19937_64& Generator()
{
    static thread_local std::mt19937_64 generator = []
    {
        std::random_device device;
        std::seed_seq seed{device(), device(), device(), device(), device(), device(), device(), device()};
        return std::mt19937_64(seed);
    }();
    return generator;
}

void Random::CreateUUID(std::string& out, UUIDVersion version)
{
    uint64_t high = Generator()();
    uint64_t low = Generator()();

    if (version == UUIDVersion::V7)
    {
        const auto now = std::chrono::system_clock::now().time_since_epoch();
        const auto milliseconds = static_cast<uint64_t>(std::chrono::duration_cast<std::chrono::milliseconds>(now).count());
        high = (milliseconds << 16) | (high & 0xFFFF);
    }

    high = (high & ~0xF000ULL) | (static_cast<uint64_t>(version) << 12);
    low = (low & 0x3FFFFFFFFFFFFFFFULL) | 0x8000000000000000ULL;

    out.resize(36);

    size_t pos = 0;
    for (int digit = 0; digit < 32; ++digit)
    {
        if (digit == 8 || digit == 12 || digit == 16 || digit == 20)
            out[pos++] = '-';

        const uint64_t half = digit < 16 ? high : low;
        out[pos++] = "0123456789abcdef"[(half >> (60 - 4 * (digit % 16))) & 0xF];
    }
}
