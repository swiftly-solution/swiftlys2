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

#include "filesystem.h"

#include <algorithm>
#include <cstdio>
#include <cstring>
#include <ctime>

Filesystem g_Filesystem;

static std::FILE* OpenFile(const std::filesystem::path& path, const char* mode)
{
#ifdef _WIN32
    const std::wstring wideMode(mode, mode + std::strlen(mode));
    return _wfopen(path.c_str(), wideMode.c_str());
#else
    return std::fopen(path.c_str(), mode);
#endif
}

void Filesystem::SetBasePath(const std::filesystem::path& path)
{
    m_basePath = path;
    m_basePath.make_preferred();
}

const std::filesystem::path& Filesystem::GetBasePath() const
{
    return m_basePath;
}

std::filesystem::path Filesystem::GetAbsolutePath(const std::filesystem::path& path) const
{
    std::filesystem::path fullPath = m_basePath / path;
    return fullPath.make_preferred();
}

std::filesystem::path Filesystem::GetRelativePath(const std::filesystem::path& path) const
{
    const auto relative = path.lexically_relative(m_basePath);
    if (relative.empty() || *relative.begin() == "..")
    {
        return path;
    }

    return relative;
}

std::string Filesystem::Read(const std::filesystem::path& path)
{
    auto fp = OpenFile(GetAbsolutePath(path), "rb");
    if (!fp)
    {
        return "";
    }

    std::string s;
    std::fseek(fp, 0u, SEEK_END);
    auto size = std::ftell(fp);
    std::fseek(fp, 0u, SEEK_SET);
    s.resize(size);
    std::fread(&s[0], 1u, size, fp);
    std::fclose(fp);
    std::erase(s, '\r');
    return s;
}

void Filesystem::Delete(const std::filesystem::path& path)
{
    std::filesystem::remove(GetAbsolutePath(path));
}

void Filesystem::Append(const std::filesystem::path& path, const std::string& content, bool hasdate)
{
    WriteToFile(path, content, hasdate, "a");
}

void Filesystem::Write(const std::filesystem::path& path, const std::string& content, bool hasdate)
{
    WriteToFile(path, content, hasdate, "w");
}

void Filesystem::WriteToFile(const std::filesystem::path& path, const std::string& content, bool hasdate, const char* mode)
{
    const auto fullPath = GetAbsolutePath(path);
    const auto parent = fullPath.parent_path();
    if (!parent.empty() && !std::filesystem::exists(parent))
    {
        std::filesystem::create_directories(parent);
    }

    char date[32] = "";
    if (hasdate)
    {
        time_t now = time(0);
        tm* ltm = localtime(&now);
        snprintf(date, sizeof(date), "[%02d/%02d/%04d - %02d:%02d:%02d] ", ltm->tm_mday, ltm->tm_mon + 1, ltm->tm_year + 1900, ltm->tm_hour, ltm->tm_min, ltm->tm_sec);
    }

    auto file = OpenFile(fullPath, mode);
    if (file)
    {
        std::fprintf(file, "%s%s", date, content.c_str());
        std::fclose(file);
    }
}

bool Filesystem::ExistsPath(const std::filesystem::path& path)
{
    return std::filesystem::exists(GetAbsolutePath(path));
}

bool Filesystem::IsDirectory(const std::filesystem::path& path)
{
    return std::filesystem::is_directory(GetAbsolutePath(path));
}

bool Filesystem::CreateDir(const std::filesystem::path& path)
{
    try
    {
        return std::filesystem::create_directory(GetAbsolutePath(path));
    }
    catch (std::exception& e)
    {
        printf("%s\n", e.what());
        return false;
    }
}

std::vector<std::filesystem::path> Filesystem::FetchFileNames(const std::filesystem::path& path)
{
    std::vector<std::filesystem::path> files;
    if (!IsDirectory(path))
    {
        return files;
    }

    constexpr auto options = std::filesystem::directory_options::follow_directory_symlink;
    for (const auto& entry : std::filesystem::recursive_directory_iterator(GetAbsolutePath(path), options))
    {
        if (!entry.is_directory())
        {
            files.push_back(GetRelativePath(entry.path()));
        }
    }
    return files;
}

std::vector<std::filesystem::path> Filesystem::FetchDirectories(const std::filesystem::path& path)
{
    std::vector<std::filesystem::path> directories;
    if (!IsDirectory(path))
    {
        return directories;
    }

    for (const auto& entry : std::filesystem::directory_iterator(GetAbsolutePath(path)))
    {
        if (entry.is_directory())
        {
            directories.push_back(GetRelativePath(entry.path()));
        }
    }
    return directories;
}

std::filesystem::path Filesystem::FromUtf8(std::string_view path)
{
    return std::filesystem::path(std::u8string(path.begin(), path.end()));
}

std::filesystem::path Filesystem::ToDirectoryPath(std::string_view path)
{
    std::string normalized(path);
    std::ranges::replace(normalized, '\\', '/');
    return FromUtf8(normalized).make_preferred() / "";
}

std::string Filesystem::ToUtf8(const std::filesystem::path& path)
{
    const auto utf8 = path.u8string();
    return std::string(utf8.begin(), utf8.end());
}

Filesystem& Filesystem::GetFilesystem()
{
    return g_Filesystem;
}
