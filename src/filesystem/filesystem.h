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

#ifndef _src_filesystem_filesystem_h
#define _src_filesystem_filesystem_h

#include <filesystem>
#include <string>
#include <string_view>
#include <vector>

class Filesystem
{
public:
    void SetBasePath(const std::filesystem::path& path);
    const std::filesystem::path& GetBasePath() const;

    std::filesystem::path GetAbsolutePath(const std::filesystem::path& path) const;
    std::filesystem::path GetRelativePath(const std::filesystem::path& path) const;

    std::string Read(const std::filesystem::path& path);
    void Append(const std::filesystem::path& path, const std::string& content, bool hasdate = true);
    void Write(const std::filesystem::path& path, const std::string& content, bool hasdate = true);
    void Delete(const std::filesystem::path& path);
    bool ExistsPath(const std::filesystem::path& path);
    bool IsDirectory(const std::filesystem::path& path);
    std::vector<std::filesystem::path> FetchFileNames(const std::filesystem::path& path);
    std::vector<std::filesystem::path> FetchDirectories(const std::filesystem::path& path);
    bool CreateDir(const std::filesystem::path& path);

    static std::filesystem::path FromUtf8(std::string_view path);
    static std::string ToUtf8(const std::filesystem::path& path);
    static std::filesystem::path ToDirectoryPath(std::string_view path);

    static Filesystem& GetFilesystem();

private:
    void WriteToFile(const std::filesystem::path& path, const std::string& content, bool hasdate, const char* mode);

    std::filesystem::path m_basePath;
};

#endif
