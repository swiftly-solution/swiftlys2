#ifndef _src_monitor_crashreporter_tracer_h
#define _src_monitor_crashreporter_tracer_h

#include <cstdlib>
#include <filesystem>

#include "core/managed/host/dynlib.h"

#ifdef _WIN32
#include <windows.h>
#else
#include <stdlib.h>
#endif

void InitializeTraceAPI(const std::filesystem::path& corePath);

#endif
