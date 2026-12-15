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

#ifndef src_extension_impl_core_core_impl_00002_h
#define src_extension_impl_core_core_impl_00002_h

#include <api/extension/sw_extension.h>
#include <extension/impl/init/init_impl_00001.h>

class Extension;

struct SwCoreImpl00002
{
    sw_core_00002 api_;
    SwInitImpl00001 init_;
    Extension* extension_;

    explicit SwCoreImpl00002(Extension* extension);
};

#endif
