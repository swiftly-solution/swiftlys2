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

#ifndef _src_tools_string_h
#define _src_tools_string_h

#include <map>
#include <set>
#include <string>
#include <string_view>
#include <vector>

class Strings
{
public:
    static void Replace(std::string& string, std::string_view from, std::string_view to);
    static void IReplace(std::string& string, std::string_view from, std::string_view to);
    static void ExplodeToVector(std::string_view string, std::string_view delimiter, std::vector<std::string>& out);
    static void ExplodeToSet(std::string_view string, std::string_view delimiter, std::set<std::string>& out);

    template <class Range> static void Implode(const Range& parts, std::string_view delimiter, std::string& out)
    {
        size_t size = 0;
        for (std::string_view part : parts)
            size += part.size() + delimiter.size();

        out.clear();
        out.reserve(size);

        bool first = true;
        for (std::string_view part : parts)
        {
            if (!first)
                out.append(delimiter);
            out.append(part);
            first = false;
        }
    }

    static void ToLower(std::string& string);
    static void ToUpper(std::string& string);
    static void RemoveHTMLTags(std::string& string);
    static void ReplaceColorTokens(std::string& string, const std::map<std::string_view, std::string_view>& table, bool clear);
};

#endif
