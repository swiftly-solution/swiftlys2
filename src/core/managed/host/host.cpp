#include "host.h"
#include <platform/dynlib.h>
#include "strconv.h"

#include <filesystem/filesystem.h>
#include <profiler/profiler.h>

#include <atomic>
#include <filesystem>
#include <cstdio>

static void* s_hostfxrLib = nullptr;
static hostfxr_handle s_context = nullptr;

static hostfxr_initialize_for_runtime_config_fn s_initializeForRuntimeConfig = nullptr;
static hostfxr_get_runtime_delegate_fn s_getRuntimeDelegate = nullptr;
static hostfxr_close_fn s_close = nullptr;
static hostfxr_set_runtime_property_value_fn s_setRuntimeProperty = nullptr;
static load_assembly_and_get_function_pointer_fn s_loadAssemblyAndGetFunctionPointer = nullptr;

static std::filesystem::path s_originPath;
static std::filesystem::path s_dotnetRoot;
static std::string s_originPathUtf8;

template <class Fn>
[[nodiscard]] static Fn GetHostFxrExport(const char* name)
{
    return reinterpret_cast<Fn>(get_export(s_hostfxrLib, name));
}

bool InitializeHostFXR(const std::filesystem::path& origin_path)
{
    PROFILE_FUNCTION();

    if (origin_path.empty())
    {
        std::fprintf(stderr, "[Swiftly] Error: Origin path is empty!\n");
        return false;
    }

    s_originPath = origin_path;
    s_originPathUtf8 = Filesystem::ToUtf8(origin_path);

    const auto hostfxrPath = s_originPath / "bin" / WIN_LIN("win64", "linuxsteamrt64") / WIN_LIN("hostfxr.dll", "libhostfxr.so");
    s_hostfxrLib = load_library(hostfxrPath.c_str());
    if (!s_hostfxrLib)
    {
        std::fprintf(stderr, "[Swiftly] Error: Failed to load hostfxr library from: %s\n", s_originPathUtf8.c_str());
        return false;
    }

    s_initializeForRuntimeConfig = GetHostFxrExport<hostfxr_initialize_for_runtime_config_fn>("hostfxr_initialize_for_runtime_config");
    s_getRuntimeDelegate = GetHostFxrExport<hostfxr_get_runtime_delegate_fn>("hostfxr_get_runtime_delegate");
    s_close = GetHostFxrExport<hostfxr_close_fn>("hostfxr_close");
    s_setRuntimeProperty = GetHostFxrExport<hostfxr_set_runtime_property_value_fn>("hostfxr_set_runtime_property_value");
    if (!s_initializeForRuntimeConfig || !s_getRuntimeDelegate || !s_close || !s_setRuntimeProperty)
        return false;

    s_dotnetRoot = s_originPath / "bin" / "managed" / "dotnet";
    const auto runtimeConfigPath = s_originPath / "bin" / "managed" / "SwiftlyS2.CS2.runtimeconfig.json";

    hostfxr_initialize_parameters params{};
    params.size = sizeof(params);
    params.dotnet_root = s_dotnetRoot.c_str();

    int returnCode = s_initializeForRuntimeConfig(runtimeConfigPath.c_str(), &params, &s_context);
    if (returnCode != 0)
    {
        std::fprintf(stderr, "[Swiftly] Error: Failed to initialize .NET runtime (code: %d)\n", returnCode);
        std::fprintf(stderr, "[Swiftly] Config path: %s\n", s_originPathUtf8.c_str());
        s_close(s_context);
        return false;
    }

    s_setRuntimeProperty(s_context, STR("APP_CONTEXT_BASE_DIRECTORY"), s_dotnetRoot.c_str());

    returnCode = s_getRuntimeDelegate(s_context, hdt_load_assembly_and_get_function_pointer, reinterpret_cast<void**>(&s_loadAssemblyAndGetFunctionPointer));
    if (returnCode != 0 || !s_loadAssemblyAndGetFunctionPointer)
    {
        s_close(s_context);
        return false;
    }

    return true;
}

using custom_loader_fn = void(CORECLR_DELEGATE_CALLTYPE*)(void*, int, const GlobalState*);
using custom_shutdown_fn = void(CORECLR_DELEGATE_CALLTYPE*)();

static custom_loader_fn s_customLoader = nullptr;
static custom_shutdown_fn s_customShutdown = nullptr;
static std::atomic<bool> s_shutdownCalled{ false };

bool InitializeDotNetAPI(void* scripting_table, int scripting_table_size)
{
    PROFILE_FUNCTION();

    if (s_customLoader)
        return true;

    const auto dllPath = s_originPath / "bin" / "managed" / "SwiftlyS2.CS2.dll";
    custom_loader_fn loader = nullptr;
    int returnCode = s_loadAssemblyAndGetFunctionPointer(dllPath.c_str(), STR("SwiftlyS2.Entrypoint, SwiftlyS2.CS2"), STR("Start"), UNMANAGEDCALLERSONLY_METHOD, nullptr, reinterpret_cast<void**>(&loader));
    if (returnCode != 0 || !loader)
    {
        std::fprintf(stderr, "[Swiftly] Error: Failed to load .NET assembly Start entrypoint (code: %d)\n", returnCode);
        return false;
    }

    custom_shutdown_fn shutdown = nullptr;
    returnCode = s_loadAssemblyAndGetFunctionPointer(dllPath.c_str(), STR("SwiftlyS2.Entrypoint, SwiftlyS2.CS2"), STR("Stop"), UNMANAGEDCALLERSONLY_METHOD, nullptr, reinterpret_cast<void**>(&shutdown));
    if (returnCode != 0 || !shutdown)
    {
        std::fprintf(stderr, "[Swiftly] Error: Failed to load .NET assembly Stop entrypoint (code: %d)\n", returnCode);
        return false;
    }

    s_customLoader = loader;
    s_customShutdown = shutdown;
    s_shutdownCalled.store(false, std::memory_order_release);

    g_GlobalState.size = sizeof(g_GlobalState);
    g_GlobalState.rootPath = s_originPathUtf8.c_str();
    s_customLoader(scripting_table, scripting_table_size, &g_GlobalState);

    return true;
}

void ShutdownDotNetAPI()
{
    PROFILE_FUNCTION();

    if (!s_customShutdown)
        return;

    if (s_shutdownCalled.exchange(true, std::memory_order_acq_rel))
        return;

    s_customShutdown();
}
