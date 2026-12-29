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

#include "terminal.h"
#include "string.h"
#include <hasher/fnv1a.h>

#define ANSI_FG(r, g, b) "\x1B[38;2;" #r ";" #g ";" #b "m"
#define ANSI_BG(r, g, b) "\x1B[48;2;" #r ";" #g ";" #b "m"

void Terminal::StripANSIEscapes(std::string& string)
{
    const size_t size = string.size();
    size_t write = 0;

    for (size_t i = 0; i < size; ++i)
    {
        if (string[i] == '\x1b' && i + 1 < size && string[i + 1] == '[')
        {
            i += 2;
            while (i < size && !(string[i] >= 0x40 && string[i] <= 0x7E))
                ++i;
        }
        else
        {
            string[write++] = string[i];
        }
    }

    string.resize(write);
}

constexpr std::string_view terminalPrefixColors[] = {
    "[default]", "[/]", "[white]", "[darkred]", "[lightpurple]", "[green]", "[olive]", "[lime]", "[red]", "[lightyellow]", "[yellow]", "[bluegrey]", "[lightblue]", "[blue]", "[darkblue]", "[purple]", "[magenta]", "[lightred]", "[gold]", "[orange]",
};
constexpr auto terminalPrefixesSize = sizeof(terminalPrefixColors) / sizeof(terminalPrefixColors[0]);

std::string_view Terminal::GetTerminalStringColor(std::string_view string)
{
    uint64_t hash = val_64_const;
    for (char c : string)
        hash = (hash ^ uint64_t(c)) * prime_64_const;

    return terminalPrefixColors[hash % terminalPrefixesSize];
}

const std::map<std::string_view, std::string_view> terminalColors = {
    {"[default]", ANSI_FG(255, 255, 255)},
    {"[/]", ANSI_FG(255, 255, 255)},
    {"[white]", ANSI_FG(255, 255, 255)},
    {"[darkred]", ANSI_FG(170, 0, 0)},
    {"[lightpurple]", ANSI_FG(200, 130, 255)},
    {"[green]", ANSI_FG(19, 161, 14)},
    {"[olive]", ANSI_FG(160, 160, 0)},
    {"[lime]", ANSI_FG(50, 255, 50)},
    {"[red]", ANSI_FG(231, 50, 60)},
    {"[gray]", ANSI_FG(170, 170, 170)},
    {"[grey]", ANSI_FG(170, 170, 170)},
    {"[lightyellow]", ANSI_FG(255, 255, 153)},
    {"[yellow]", ANSI_FG(255, 230, 0)},
    {"[silver]", ANSI_FG(192, 192, 192)},
    {"[bluegrey]", ANSI_FG(120, 150, 190)},
    {"[lightblue]", ANSI_FG(90, 170, 255)},
    {"[blue]", ANSI_FG(40, 100, 255)},
    {"[darkblue]", ANSI_FG(30, 60, 180)},
    {"[purple]", ANSI_FG(150, 60, 200)},
    {"[magenta]", ANSI_FG(230, 0, 230)},
    {"[lightred]", ANSI_FG(255, 110, 110)},
    {"[gold]", ANSI_FG(255, 190, 0)},
    {"[orange]", ANSI_FG(255, 130, 0)},
    {"[bgdefault]", ANSI_BG(0, 0, 0)},
    {"[bgdarkred]", ANSI_BG(170, 0, 0)},
    {"[bglightpurple]", ANSI_BG(200, 130, 255)},
    {"[bggreen]", ANSI_BG(19, 161, 14)},
    {"[bgolive]", ANSI_BG(160, 160, 0)},
    {"[bglime]", ANSI_BG(50, 255, 50)},
    {"[bgred]", ANSI_BG(231, 50, 60)},
    {"[bggray]", ANSI_BG(170, 170, 170)},
    {"[bggrey]", ANSI_BG(170, 170, 170)},
    {"[bglightyellow]", ANSI_BG(255, 255, 153)},
    {"[bgyellow]", ANSI_BG(255, 230, 0)},
    {"[bgsilver]", ANSI_BG(192, 192, 192)},
    {"[bgbluegrey]", ANSI_BG(120, 150, 190)},
    {"[bglightblue]", ANSI_BG(90, 170, 255)},
    {"[bgblue]", ANSI_BG(40, 100, 255)},
    {"[bgdarkblue]", ANSI_BG(30, 60, 180)},
    {"[bgpurple]", ANSI_BG(150, 60, 200)},
    {"[bgmagenta]", ANSI_BG(230, 0, 230)},
    {"[bglightred]", ANSI_BG(255, 110, 110)},
    {"[bggold]", ANSI_BG(255, 190, 0)},
    {"[bgorange]", ANSI_BG(255, 130, 0)},
};

void Terminal::ProcessColors(std::string& string)
{
    Strings::ReplaceColorTokens(string, terminalColors, false);
}

void Terminal::ClearColors(std::string& string)
{
    Strings::ReplaceColorTokens(string, terminalColors, true);
}
