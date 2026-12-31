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

#include "chat.h"
#include "string.h"

#include <cctype>

static const std::map<std::string_view, std::string_view> colors = {
    {"[default]", "\x01"}, {"[/]", "\x01"},        {"[white]", "\x01"},  {"[darkred]", "\x02"},     {"[lightpurple]", "\x03"}, {"[green]", "\x04"},  {"[olive]", "\x05"},    {"[lime]", "\x06"},
    {"[red]", "\x07"},     {"[gray]", "\x08"},     {"[grey]", "\x08"},   {"[lightyellow]", "\x09"}, {"[yellow]", "\x09"},      {"[silver]", "\x0A"}, {"[bluegrey]", "\x0A"}, {"[lightblue]", "\x0B"},
    {"[blue]", "\x0B"},    {"[darkblue]", "\x0C"}, {"[purple]", "\x0E"}, {"[magenta]", "\x0E"},     {"[lightred]", "\x0F"},    {"[gold]", "\x10"},   {"[orange]", "\x10"},
};

void Chat::ProcessColor(std::string& string, int team)
{
    const std::string_view teamColor = team == 3 ? "[lightblue]" : (team == 2 ? "[yellow]" : "[lightpurple]");
    Strings::IReplace(string, "[teamcolor]", teamColor);
    Strings::ReplaceColorTokens(string, colors, false);
}

void Chat::ClearColors(std::string& string)
{
    Strings::IReplace(string, "[teamcolor]", "");
    Strings::ReplaceColorTokens(string, colors, true);
}

void Chat::TokenizeCommand(std::string& command, std::vector<std::string_view>& tokens)
{
    tokens.clear();

    bool single_quote = false;
    bool double_quote = false;
    bool token_had_quotes = false;

    size_t write = 0;
    size_t start = 0;

    const auto byteAt = [&](size_t index) { return static_cast<unsigned char>(command[index]); };
    const auto endToken = [&]
    {
        if (write != start || token_had_quotes)
            tokens.emplace_back(command.data() + start, write - start);
        start = write;
        token_had_quotes = false;
    };

    for (size_t index = 0; index < command.size(); ++index)
    {
        const unsigned char c = byteAt(index);
        // VALVE USE ZWSP FOR QUOTES IN CHAT AND NO ONE KNOWS FUCKING WHY
        const bool is_replaced_double_quote = c == 0xE2 && index + 2 < command.size() && byteAt(index + 1) == 0x80 && byteAt(index + 2) == 0x8B;

        if ((c == '"' || is_replaced_double_quote) && !single_quote)
        {
            double_quote = !double_quote;
            token_had_quotes = true;

            if (is_replaced_double_quote)
                index += 2;
        }
        else if (c == '\'' && !double_quote)
        {
            single_quote = !single_quote;
            token_had_quotes = true;
        }
        else if (std::isspace(c) && !single_quote && !double_quote)
        {
            endToken();
        }
        else
        {
            command[write++] = static_cast<char>(c);
        }
    }

    endToken();
    command.resize(write);
}
