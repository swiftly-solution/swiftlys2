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

#include "string.h"

#include <cstring>
#include <iterator>

static constexpr char AsciiLower(char c)
{
    return (c >= 'A' && c <= 'Z') ? static_cast<char>(c + 32) : c;
}

static constexpr char AsciiUpper(char c)
{
    return (c >= 'a' && c <= 'z') ? static_cast<char>(c - 32) : c;
}

struct Match
{
    size_t pos = std::string_view::npos;
    size_t length = 0;
    std::string_view value;
};

template <class Next> static void Rewrite(std::string& string, const Next& next)
{
    Match match = next(std::string_view(string), 0);
    if (match.pos == std::string_view::npos)
        return;

    size_t read = 0;
    size_t write = 0;

    Match cache[16];
    size_t cached = 0;
    size_t used = 0;

    const auto keepUntil = [&](size_t end)
    {
        if (write != read)
            std::memmove(string.data() + write, string.data() + read, end - read);
        write += end - read;
        read = end;
    };

    while (match.pos != std::string_view::npos)
    {
        keepUntil(match.pos);

        if (match.value.size() > match.length + (read - write))
        {
            size_t growth = 0;
            for (Match m = match; m.pos != std::string_view::npos; m = next(std::string_view(string), m.pos + m.length))
            {
                if (m.value.size() > m.length)
                    growth += m.value.size() - m.length;

                if (m.pos != match.pos && cached < std::size(cache))
                    cache[cached++] = m;
            }

            for (size_t i = 0; i < cached; ++i)
                cache[i].pos += growth;

            const size_t tail = string.size() - read;
            string.resize(string.size() + growth);
            std::memmove(string.data() + read + growth, string.data() + read, tail);
            read += growth;
        }

        match.value.copy(string.data() + write, match.value.size());
        write += match.value.size();
        read += match.length;
        match = used < cached ? cache[used++] : next(std::string_view(string), read);
    }

    keepUntil(string.size());
    string.resize(write);
}

static size_t FindIgnoreCase(std::string_view string, std::string_view needle, size_t pos)
{
    if (needle.size() > string.size())
        return std::string_view::npos;

    const char first = AsciiLower(needle[0]);
    const bool isLetter = first >= 'a' && first <= 'z';

    for (const size_t last = string.size() - needle.size(); pos <= last; ++pos)
    {
        if (!isLetter)
        {
            pos = string.find(first, pos);
            if (pos > last)
                break;
        }
        else if (AsciiLower(string[pos]) != first)
        {
            continue;
        }

        size_t i = 1;
        while (i < needle.size() && AsciiLower(string[pos + i]) == AsciiLower(needle[i]))
            ++i;

        if (i == needle.size())
            return pos;
    }

    return std::string_view::npos;
}

void Strings::Replace(std::string& string, std::string_view from, std::string_view to)
{
    if (from.empty())
        return;

    Rewrite(string, [&](std::string_view view, size_t pos) { return Match{view.find(from, pos), from.size(), to}; });
}

void Strings::IReplace(std::string& string, std::string_view from, std::string_view to)
{
    if (from.empty())
        return;

    Rewrite(string, [&](std::string_view view, size_t pos) { return Match{FindIgnoreCase(view, from, pos), from.size(), to}; });
}

template <class Insert> static void Split(std::string_view string, std::string_view delimiter, Insert insert)
{
    if (string.empty())
        return;

    size_t start = 0;

    if (!delimiter.empty())
    {
        for (size_t end; (end = string.find(delimiter, start)) != std::string_view::npos; start = end + delimiter.size())
            insert(string.substr(start, end - start));
    }

    insert(string.substr(start));
}

void Strings::ExplodeToVector(std::string_view string, std::string_view delimiter, std::vector<std::string>& out)
{
    out.clear();
    Split(string, delimiter, [&](std::string_view part) { out.emplace_back(part); });
}

void Strings::ExplodeToSet(std::string_view string, std::string_view delimiter, std::set<std::string>& out)
{
    out.clear();
    Split(string, delimiter, [&](std::string_view part) { out.emplace(part); });
}

void Strings::ToLower(std::string& string)
{
    for (char& c : string)
        c = AsciiLower(c);
}

void Strings::ToUpper(std::string& string)
{
    for (char& c : string)
        c = AsciiUpper(c);
}

void Strings::RemoveHTMLTags(std::string& string)
{
    Rewrite(string,
            [](std::string_view view, size_t pos)
            {
                for (pos = view.find('<', pos); pos != std::string_view::npos; pos = view.find('<', pos + 1))
                {
                    std::string_view name = view.substr(pos + 1);
                    if (name.starts_with('/'))
                        name.remove_prefix(1);

                    if (!name.starts_with("div") && !name.starts_with("font"))
                        continue;

                    const size_t close = view.find('>', pos);
                    if (close == std::string_view::npos)
                        break;

                    return Match{pos, close - pos + 1, {}};
                }

                return Match{};
            });
}

void Strings::ReplaceColorTokens(std::string& string, const std::map<std::string_view, std::string_view>& table, bool clear)
{
    Rewrite(string,
            [&](std::string_view view, size_t pos)
            {
                char token[32];

                for (pos = view.find('[', pos); pos != std::string_view::npos; pos = view.find('[', pos + 1))
                {
                    const size_t close = view.substr(pos, sizeof(token)).find(']');
                    if (close == std::string_view::npos)
                        continue;

                    const size_t length = close + 1;
                    for (size_t i = 0; i < length; ++i)
                        token[i] = AsciiLower(view[pos + i]);

                    if (const auto it = table.find(std::string_view(token, length)); it != table.end())
                        return Match{pos, length, clear ? std::string_view{} : it->second};
                }

                return Match{};
            });
}
