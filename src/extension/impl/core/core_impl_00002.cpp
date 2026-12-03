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

#include "core_impl_00002.h"

#include <api/shared/profiler.h>
#include <extension/extension.h>

namespace
{

SwCoreImpl00002* from_self(const sw_core_00002* self) noexcept
{
    return reinterpret_cast<SwCoreImpl00002*>(const_cast<sw_core_00002*>(self));
}

sw_status query_interface(
    const sw_core_00002* self,
    const char* iface,
    sw_ptr_out iface_out
)
{
    PROFILE_FUNCTION();

    if (!self || !iface || !iface_out)
    {
        return SW_E_INVALID_ARG;
    }

    *iface_out = from_self(self)->extension_->QueryInterface(iface);
    if (!*iface_out)
    {
        return SW_E_FAILED;
    }

    return SW_OK;
}

} // namespace

SwCoreImpl00002::SwCoreImpl00002(Extension* extension)
    : api_{
          .init = &init_.api_,
          .query_interface = query_interface,
      },
      init_(extension),
      extension_(extension)
{
    PROFILE_FUNCTION();
}
