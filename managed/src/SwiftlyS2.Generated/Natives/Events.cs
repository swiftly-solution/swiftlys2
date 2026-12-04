#pragma warning disable CS0649
#pragma warning disable CS0169

using System.Buffers;
using System.Text;
using System.Threading;
using SwiftlyS2.Shared.Natives;

namespace SwiftlyS2.Core.Natives;

internal static class NativeEvents
{

    private unsafe static delegate* unmanaged<nint, void> _RegisterOnGameTickCallback;

    /// <summary>
    /// bool simulating, bool first, bool last -> void
    /// </summary>
    public unsafe static void RegisterOnGameTickCallback(nint callback)
    {
        _RegisterOnGameTickCallback(callback);
    }

    private unsafe static delegate* unmanaged<nint, void> _RegisterOnClientConnectCallback;

    /// <summary>
    /// int32 playerid, uint64 steamid, uint8 ext_hook_result -> bool (true -> allow, false -> reject)
    /// </summary>
    public unsafe static void RegisterOnClientConnectCallback(nint callback)
    {
        _RegisterOnClientConnectCallback(callback);
    }

    private unsafe static delegate* unmanaged<nint, void> _RegisterOnClientConnectionEstablishedCallback;

    /// <summary>
    /// int32 playerid -> void
    /// </summary>
    public unsafe static void RegisterOnClientConnectionEstablishedCallback(nint callback)
    {
        _RegisterOnClientConnectionEstablishedCallback(callback);
    }

    private unsafe static delegate* unmanaged<nint, void> _RegisterOnClientDisconnectCallback;

    /// <summary>
    /// int32 playerid, ENetworkDisconnectReason (int32) reason -> void
    /// </summary>
    public unsafe static void RegisterOnClientDisconnectCallback(nint callback)
    {
        _RegisterOnClientDisconnectCallback(callback);
    }

    private unsafe static delegate* unmanaged<nint, void> _RegisterOnClientKeyStateChangedCallback;

    /// <summary>
    /// int32 playerid, uint32 key, bool pressed -> void
    /// </summary>
    public unsafe static void RegisterOnClientKeyStateChangedCallback(nint callback)
    {
        _RegisterOnClientKeyStateChangedCallback(callback);
    }

    private unsafe static delegate* unmanaged<nint, void> _RegisterOnClientPutInServerCallback;

    /// <summary>
    /// int32 playerid, int32 client_kind (0 -> player, 1 -> bot, 2 -> hltv) -> void
    /// </summary>
    public unsafe static void RegisterOnClientPutInServerCallback(nint callback)
    {
        _RegisterOnClientPutInServerCallback(callback);
    }

    private unsafe static delegate* unmanaged<nint, void> _RegisterOnClientVoiceCallback;

    /// <summary>
    /// int32 playerid -> void
    /// </summary>
    public unsafe static void RegisterOnClientVoiceCallback(nint callback)
    {
        _RegisterOnClientVoiceCallback(callback);
    }

    private unsafe static delegate* unmanaged<nint, void> _RegisterOnClientSettingsChangedCallback;

    /// <summary>
    /// int32 playerid -> void
    /// </summary>
    public unsafe static void RegisterOnClientSettingsChangedCallback(nint callback)
    {
        _RegisterOnClientSettingsChangedCallback(callback);
    }

    private unsafe static delegate* unmanaged<nint, void> _RegisterOnClientSteamAuthorizeCallback;

    /// <summary>
    /// int32 playerid, bool authorized -> void
    /// </summary>
    public unsafe static void RegisterOnClientSteamAuthorizeCallback(nint callback)
    {
        _RegisterOnClientSteamAuthorizeCallback(callback);
    }

    private unsafe static delegate* unmanaged<nint, void> _RegisterOnEntityCreatedCallback;

    /// <summary>
    /// CEntityInstance* entity -> void
    /// </summary>
    public unsafe static void RegisterOnEntityCreatedCallback(nint callback)
    {
        _RegisterOnEntityCreatedCallback(callback);
    }

    private unsafe static delegate* unmanaged<nint, void> _RegisterOnEntityDeletedCallback;

    /// <summary>
    /// CEntityInstance* entity -> void
    /// </summary>
    public unsafe static void RegisterOnEntityDeletedCallback(nint callback)
    {
        _RegisterOnEntityDeletedCallback(callback);
    }

    private unsafe static delegate* unmanaged<nint, void> _RegisterOnEntityParentChangedCallback;

    /// <summary>
    /// CEntityInstance* entity, CEntityInstance* newparent -> void
    /// </summary>
    public unsafe static void RegisterOnEntityParentChangedCallback(nint callback)
    {
        _RegisterOnEntityParentChangedCallback(callback);
    }

    private unsafe static delegate* unmanaged<nint, void> _RegisterOnEntitySpawnedCallback;

    /// <summary>
    /// CEntityInstance* entity -> void
    /// </summary>
    public unsafe static void RegisterOnEntitySpawnedCallback(nint callback)
    {
        _RegisterOnEntitySpawnedCallback(callback);
    }

    private unsafe static delegate* unmanaged<nint, void> _RegisterOnPreworldUpdateCallback;

    /// <summary>
    /// bool simulating -> void
    /// </summary>
    public unsafe static void RegisterOnPreworldUpdateCallback(nint callback)
    {
        _RegisterOnPreworldUpdateCallback(callback);
    }

    private unsafe static delegate* unmanaged<nint, void> _RegisterOnStartupServerCallback;

    /// <summary>
    /// void -> void
    /// </summary>
    public unsafe static void RegisterOnStartupServerCallback(nint callback)
    {
        _RegisterOnStartupServerCallback(callback);
    }

    private unsafe static delegate* unmanaged<nint, void> _RegisterOnMapLoadCallback;

    /// <summary>
    /// string map_name, string workshop_id -> void
    /// </summary>
    public unsafe static void RegisterOnMapLoadCallback(nint callback)
    {
        _RegisterOnMapLoadCallback(callback);
    }

    private unsafe static delegate* unmanaged<nint, void> _RegisterOnMapUnloadCallback;

    /// <summary>
    /// string map_name -> void
    /// </summary>
    public unsafe static void RegisterOnMapUnloadCallback(nint callback)
    {
        _RegisterOnMapUnloadCallback(callback);
    }

    private unsafe static delegate* unmanaged<nint, void> _RegisterOnSteamAPIActivatedCallback;

    /// <summary>
    /// void -> void
    /// </summary>
    public unsafe static void RegisterOnSteamAPIActivatedCallback(nint callback)
    {
        _RegisterOnSteamAPIActivatedCallback(callback);
    }

    private unsafe static delegate* unmanaged<nint, void> _RegisterOnPrecacheResourceCallback;

    /// <summary>
    /// IEntityResourceManifest* manifest -> void
    /// </summary>
    public unsafe static void RegisterOnPrecacheResourceCallback(nint callback)
    {
        _RegisterOnPrecacheResourceCallback(callback);
    }

    private unsafe static delegate* unmanaged<nint, void> _RegisterOnCommandExecuteCallback;

    /// <summary>
    /// CCommand* command, int32 hook_mode -> int32 hook_result
    /// </summary>
    public unsafe static void RegisterOnCommandExecuteCallback(nint callback)
    {
        _RegisterOnCommandExecuteCallback(callback);
    }
}
