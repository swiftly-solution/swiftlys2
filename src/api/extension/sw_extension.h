#ifndef SW_EXTENSION_H
#define SW_EXTENSION_H

/**
 * @file sw_extension.h
 * @brief C API for SwiftlyS2 extensions.
 * @note Outside core->init, status-returning operations return SW_E_INVALID_ARG when a
 * required interface, input pointer, or output pointer is NULL. Optional
 * pointers are identified in each operation. Invalid arguments leave outputs
 * unchanged. All core->init operations require active initialization and
 * return SW_E_INVALID_OPERATION afterward for a valid self, even if other
 * arguments are invalid.
 */

#ifndef SW_HOST
#if defined(_WIN32)
    #define SW_EXPORT __declspec(dllexport)
#else
    #define SW_EXPORT __attribute__((visibility("default")))
#endif

#ifdef __cplusplus
    #define SW_EXTERN_C extern "C"
#else
    #define SW_EXTERN_C extern
#endif

#define SW_API SW_EXTERN_C SW_EXPORT
#endif

#include <stdint.h>

#ifdef SW_HOST
typedef void** sw_ptr_out;
#else
typedef void* sw_ptr_out;
#endif

// ----- Status code -----
    /**
     * @brief Status returned by an extension API operation.
     * @note `SW_OK` indicates success; other values indicate an error.
     * See each operation for its output values and status limitations.
     */
    typedef int32_t sw_status;

    /** @brief The operation completed successfully. */
    #define SW_OK 0
    /** @brief The operation failed. */
    #define SW_E_FAILED -1
    /** @brief An argument is invalid or a requested key does not exist. */
    #define SW_E_INVALID_ARG -2
    /** @brief The supplied output buffer is too small. */
    #define SW_E_BUFFER_TOO_SMALL -3
    /** @brief This function is not allowed to call at current state. */
    #define SW_E_INVALID_OPERATION -4
// -----------------------

// ----- Interfaces -----
    #define SW_IFACE_CORE_00001 "SwCore00001"
    #define SW_IFACE_CORE_00002 "SwCore00002"
    #define SW_IFACE_CORE SW_IFACE_CORE_00002

    #define SW_IFACE_MEMORY_00001 "SwMemory00001"
    #define SW_IFACE_MEMORY SW_IFACE_MEMORY_00001

    #define SW_IFACE_SCHEMA_00001 "SwSchema00001"
    #define SW_IFACE_SCHEMA SW_IFACE_SCHEMA_00001

    #define SW_IFACE_SHARED_00001 "SwShared00001"
    #define SW_IFACE_SHARED SW_IFACE_SHARED_00001

    #define SW_IFACE_EVENT_00001 "SwEvent00001"
    #define SW_IFACE_EVENT SW_IFACE_EVENT_00001

    #define SW_IFACE_ENTITY_00001 "SwEntity00001"
    #define SW_IFACE_ENTITY SW_IFACE_ENTITY_00001
// ----------------------

// ----- Event & Hook Constants -----
    /**
     * @brief Result returned by an interceptable event or hook callback.
     */
    typedef int32_t sw_hook_result;

    /** @brief Continue invoking remaining listeners and execute the original action. */
    #define SW_HOOK_CONTINUE 0
    /** @brief Stop invoking remaining listeners and cancel the original action. */
    #define SW_HOOK_STOP 1
    /** @brief Stop invoking remaining listeners, but allow the original action to proceed. */
    #define SW_HOOK_HANDLED 2
    /** @brief Continue invoking remaining listeners, then cancel the original action. */
    #define SW_HOOK_CANCEL_ORIGINAL 3

    /**
     * @brief Execution phase for pre/post event hooks.
     */
    typedef int32_t sw_hook_mode;

    /** @brief Invoke before the underlying engine action executes. */
    #define SW_HOOK_MODE_PRE 0
    /** @brief Invoke after the underlying engine action has executed. */
    #define SW_HOOK_MODE_POST 1

    /**
     * @brief Kind of client entering the server.
     */
    typedef int32_t sw_client_kind;

    /** @brief Regular human player. */
    #define SW_CLIENT_PLAYER 0
    /** @brief Fake client or bot. */
    #define SW_CLIENT_BOT 1
    /** @brief HLTV / SourceTV spectator client. */
    #define SW_CLIENT_HLTV 2

    /**
     * @brief Abstracted player input key identifier insulated from engine button bit shifts.
     */
    typedef int32_t sw_key_kind;

    /** @brief Unmapped engine button bit; inspect `raw_button` for the exact bit index. */
    #define SW_KEY_UNKNOWN -1
    #define SW_KEY_MOUSE1 0
    #define SW_KEY_MOUSE2 1
    #define SW_KEY_SPACE 2
    #define SW_KEY_CTRL 3
    #define SW_KEY_W 4
    #define SW_KEY_A 5
    #define SW_KEY_S 6
    #define SW_KEY_D 7
    #define SW_KEY_E 8
    #define SW_KEY_ESC 9
    #define SW_KEY_R 10
    #define SW_KEY_ALT 11
    #define SW_KEY_SHIFT 12
    #define SW_KEY_WEAPON1 13
    #define SW_KEY_WEAPON2 14
    #define SW_KEY_GRENADE1 15
    #define SW_KEY_GRENADE2 16
    #define SW_KEY_TAB 17
    #define SW_KEY_F 18
// ----------------------------------

/** @brief Extension initialization context type. */
typedef struct sw_init_context sw_init_context;

/** @brief sw_core_00001 forward declaration. */
typedef struct sw_core_00001 sw_core_00001;
/** @brief sw_core_00002 forward declaration. */
typedef struct sw_core_00002 sw_core_00002;
/** @brief Extension core API. */
typedef sw_core_00002 sw_core;

/**
 * @brief Host callbacks available during extension initialization.
 *
 * @note The context is valid only during sw_extension_init. Do not retain it
 * for later calls.
 */
struct sw_init_context {

    /**
     * @brief Query a core interface version from the host.
     *
     * @param[in]   self               Initialization context, must not be NULL.
     * @param[in]   iface              Null-terminated core interface version name,
     *                                 e.g. `SW_IFACE_CORE`, must not be NULL.
     * @param[out]  sw_core_out        Pointer storage, must not be NULL. Receives
     *                                 the requested core interface on success, or
     *                                 NULL if it was not found.
     *
     * @return Status code.
     * @retval      `SW_E_INVALID_ARG`  Self, iface, or output storage is NULL.
     * @retval      `SW_OK`             Interface was found.
     * @retval      `SW_E_FAILED`       Interface was not found. `sw_core_out` is set to NULL.
     *
     * @note Use `SW_IFACE_CORE` for the default core interface version.
     * @note The returned interface is owned by the host and must not be freed.
     */
    sw_status (*core)(
        const sw_init_context* self,
        const char* iface,
        sw_ptr_out sw_core_out
    );

};

/**
 * @brief Function pointer type for the extension entry point.
 *
 * @param[in]  ctx  Initialization context supplied by the host, must not be NULL.
 *
 * @return SW_OK on success, or a nonzero status code on failure.
 * @see sw_extension_init
 */
typedef int32_t (*sw_extension_init_fn)(const sw_init_context* ctx);
#ifndef SW_HOST
/**
 * @brief Initialize an extension when it is loaded by the host.
 *
 * @param[in]  ctx  Initialization context supplied by the host, must not be NULL.
 *
 * @return `SW_OK` on success, or a nonzero status code on failure.
 *
 * @note Must be defined and exported by the extension.
 * @note Call `core->init->set_info` to register the extension's metadata before returning.
 * @note The context must not be used after this function returns.
 */
SW_API int32_t sw_extension_init(const sw_init_context* ctx);
#endif

/**
 * @brief Extension lifecycle callback invoked with the registered user data.
 * @param[in] user_data User data supplied when registering the callback.
 */
typedef void (*sw_extension_callback_fn)(void* user_data);

/** @brief Initialization API interface type. */
typedef struct sw_init_00001 sw_init_00001;

/**
 * @brief Extension metadata registration and hot reload state APIs.
 *
 * @note Obtain this interface from sw_core::init and pass it as self to each
 * callback. Call these callbacks only during sw_extension_init. After it returns,
 * all operations on this interface return SW_E_INVALID_OPERATION for a valid self.
 * The interface remains owned by the host until the extension is unloaded.
 */
struct sw_init_00001 {

    /**
     * @brief Register the extension's metadata with the host.
     *
     * @param[in]   self               Initialization context, must not be NULL.
     * @param[in]   name               Extension name, must not be NULL.
     * @param[in]   version            Extension version, must not be NULL.
     * @param[in]   author             Extension author, can be NULL.
     * @param[in]   description        Extension description, can be NULL.
     *
     * @return Status code.
     * @retval      `SW_OK`                   Metadata was registered.
     * @retval      `SW_E_INVALID_ARG`        Self, name, or version is NULL.
     * @retval      `SW_E_INVALID_OPERATION`  Initialization has finished.
     *
     * @note Must be called during sw_extension_init to initialize the extension.
     * @note Non-NULL strings must be null-terminated. They are copied by the
     * host and may be freed after this call.
     */
    sw_status (*set_info)(
        const sw_init_00001* self,
        const char* name,
        const char* version,
        const char* author,
        const char* description
    );

    /**
     * @brief Whether this initialization is hot reloaded manually.
     *
     * @param[in]   self             Initialization interface, must not be NULL.
     * @param[out]  hotreloaded_out  Result storage, must not be NULL. Receives 1
     *                               for a manual hot reload, or 0 otherwise.
     *
     * @return Status code.
     * @retval      `SW_OK`                   Result was written.
     * @retval      `SW_E_INVALID_ARG`        Self or output storage is NULL.
     * @retval      `SW_E_INVALID_OPERATION`  Initialization has finished.
     */
    sw_status (*is_hotreloaded)(
        const sw_init_00001* self,
        int32_t* hotreloaded_out
    );

    /**
     * @brief Register a callback invoked before this extension is unloaded.
     *
     * @param[in] self       Initialization interface, must not be NULL.
     * @param[in] callback   Callback to invoke, or NULL to clear it.
     * @param[in] user_data  User data passed to the callback, can be NULL.
     *
     * @return Status code.
     * @retval      `SW_OK`                   Callback was registered.
     * @retval      `SW_E_INVALID_ARG`        Self is NULL.
     * @retval      `SW_E_INVALID_OPERATION`  Initialization has finished.
     *
     * @note Called while the core API and extension library are still valid,
     * including cleanup after failed initialization. Replacing the callback
     * replaces its user data. The host does not own user_data.
     */
    sw_status (*set_unload_callback)(
        const sw_init_00001* self,
        sw_extension_callback_fn callback,
        void* user_data
    );

    /**
     * @brief Register a callback invoked when the loaded extension set changes.
     *
     * @param[in] self       Initialization interface, must not be NULL.
     * @param[in] callback   Callback to invoke, or NULL to clear it.
     * @param[in] user_data  User data passed to the callback, can be NULL.
     *
     * @return Status code.
     * @retval      `SW_OK`                   Callback was registered.
     * @retval      `SW_E_INVALID_ARG`        Self is NULL.
     * @retval      `SW_E_INVALID_OPERATION`  Initialization has finished.
     *
     * @note Invoked once after the initial loading pass, then on all remaining
     * extensions after each successful load or unload. New extensions are
     * included after their initialization has returned. Failed loads and
     * unloads do not trigger it. The host does not own user_data.
     * @note Loading or unloading extensions during a lifecycle callback fails.
     */
    sw_status (*set_on_all_extensions_loaded_callback)(
        const sw_init_00001* self,
        sw_extension_callback_fn callback,
        void* user_data
    );

};

/** @brief Extension initialization API. */
typedef sw_init_00001 sw_init;

/** @brief Shared pointer API interface type. */
typedef struct sw_shared_00001 sw_shared_00001;

/** @brief Shared pointer registry APIs. */
struct sw_shared_00001 {

    /**
     * @brief Get a pointer from the host's shared pointer registry.
     *
     * @param[in]   self                Shared pointer interface, must not be NULL.
     * @param[in]   key                 Null-terminated key, must not be NULL.
     * @param[out]  shared_pointer_out  Pointer storage, must not be NULL.
     *                                  Receives the stored value on success;
     *                                  unchanged if the key does not exist.
     *
     * @return Status code.
     * @retval      `SW_OK`             Key exists; its value may be NULL.
     * @retval      `SW_E_INVALID_ARG`  A required pointer is NULL or the key does not exist.
     *
     * @note The registry does not transfer ownership of the pointed-to object.
     */
    sw_status (*get_shared_pointer)(
        const sw_shared_00001* self,
        const char* key,
        sw_ptr_out shared_pointer_out
    );

    /**
     * @brief Insert or replace a pointer in the host's shared pointer registry.
     *
     * @param[in]   self            Shared pointer interface, must not be NULL.
     * @param[in]   key             Null-terminated key, must not be NULL.
     * @param[in]   shared_pointer  Value to store, can be NULL.
     *
     * @return Status code.
     * @retval      `SW_E_INVALID_ARG`  Self or key is NULL.
     * @retval      `SW_OK`             Value was stored.
     *
     * @note The key is copied. The pointed-to object is not copied or owned by
     * the registry, and replacing an entry does not free its previous value.
     */
    sw_status (*set_shared_pointer)(
        const sw_shared_00001* self,
        const char* key,
        void* shared_pointer
    );

    /**
     * @brief Check whether a key exists in the shared pointer registry.
     *
     * @param[in]   self        Shared pointer interface, must not be NULL.
     * @param[in]   key         Null-terminated key, must not be NULL.
     * @param[out]  result_out  Result storage, must not be NULL. Receives 1 if
     *                          the key exists, or 0 otherwise.
     *
     * @return Status code.
     * @retval      `SW_E_INVALID_ARG`  Self, key, or output storage is NULL.
     * @retval      `SW_OK`             Result was written.
     *
     * @note A key with a NULL value still exists.
     */
    sw_status (*has_shared_pointer)(
        const sw_shared_00001* self,
        const char* key,
        int32_t* result_out
    );

    /**
     * @brief Remove a key from the shared pointer registry.
     *
     * @param[in]   self               Shared pointer interface, must not be NULL.
     * @param[in]   key                Null-terminated key, must not be NULL.
     *
     * @return Status code.
     * @retval      `SW_OK`             Entry was removed.
     * @retval      `SW_E_INVALID_ARG`  Self or key is NULL, or the key does not exist.
     *
     * @note Removing an entry does not free the pointed-to object.
     */
    sw_status (*remove_shared_pointer)(
        const sw_shared_00001* self,
        const char* key
    );

};

/** @brief Extension shared pointer API. */
typedef sw_shared_00001 sw_shared;

/** @brief Memory API interface type. */
typedef struct sw_memory_00001 sw_memory_00001;

/**
 * @brief Opaque handle to a function or virtual function hook.
 *
 * @note Release a handle exactly once with the matching unhook_address or
 * unhook_vtable callback. The handle is invalid after that call.
 */
typedef void* sw_hook_handle;

/**
 * @brief Memory allocation, hooks, and address lookup APIs.
 */
struct sw_memory_00001 {

    /**
     * @brief Allocate memory through the game's allocator.
     *
     * @param[in]   self          Memory interface, must not be NULL.
     * @param[in]   size          Number of bytes to allocate.
     * @param[out]  pointer_out   Pointer storage, must not be NULL. Receives
     *                            the allocation, or NULL on failure.
     *
     * @return Status code.
     * @retval      `SW_E_INVALID_ARG`  Self or output storage is NULL.
     * @retval      `SW_OK`             Allocation returned a non-NULL pointer.
     * @retval      `SW_E_FAILED`       Allocator returned NULL.
     *
     * @note Memory is not initialized. Release it with this interface's free
     * callback, or resize it with resize.
     */
    sw_status (*alloc)(
        const sw_memory_00001* self,
        uint64_t size,
        sw_ptr_out pointer_out
    );

    /**
     * @brief Release memory allocated through the game's allocator.
     *
     * @param[in]   self     Memory interface, must not be NULL.
     * @param[in]   pointer  Allocation returned by alloc or resize, or NULL.
     *
     * @return Status code.
     * @retval      `SW_E_INVALID_ARG`  Self is NULL.
     * @retval      `SW_OK`             Free request was processed.
     */
    sw_status (*free)(
        const sw_memory_00001* self,
        void* pointer
    );

    /**
     * @brief Resize an allocation through the game's allocator.
     *
     * @param[in]   self         Memory interface, must not be NULL.
     * @param[in]   pointer      Live allocation returned by alloc or resize,
     *                           or NULL to allocate a new block.
     * @param[in]   new_size     New size in bytes.
     * @param[out]  pointer_out  Pointer storage, must not be NULL. Receives
     *                           the allocator's result, which may be NULL.
     *
     * @return Status code.
     * @retval      `SW_E_INVALID_ARG`  Self or output storage is NULL.
     * @retval      `SW_OK`             Resize request was processed, even if the
     *                           allocator returned NULL.
     *
     * @note For a nonzero new_size, check pointer_out for allocation failure
     * before replacing the original pointer. A successful resize may move
     * the allocation and invalidate the original pointer.
     * @note Zero-size behavior is determined by the game's allocator.
     */
    sw_status (*resize)(
        const sw_memory_00001* self,
        void* pointer,
        uint64_t new_size,
        sw_ptr_out pointer_out
    );

    /**
     * @brief Create and enable a hook at a function address.
     *
     * @param[in]   self           Memory interface, must not be NULL.
     * @param[in]   address        Function address to hook, must not be NULL.
     * @param[in]   hook_callback  Replacement function, must not be NULL.
     * @param[out]  handle_out     Handle storage, must not be NULL. Receives
     *                             the hook handle on success, or NULL on failure.
     * @param[out]  original_out   Pointer storage, must not be NULL. Receives
     *                             a trampoline for calling the original function
     *                             on success, or NULL on failure.
     *
     * @return Status code.
     * @retval      `SW_E_INVALID_ARG`  A required pointer is NULL.
     * @retval      `SW_OK`             A non-NULL original trampoline was created.
     * @retval      `SW_E_FAILED`       Original trampoline is NULL; hook was not enabled.
     *
     * @note The callback and original function must use the target function's
     * signature and calling convention.
     * @note The original trampoline is checked before enabling the hook.
     * A failed hook is destroyed and both outputs are set to NULL.
     * @note Release the handle with unhook_address. The original trampoline
     * must not be used after the hook is removed.
     */
    sw_status (*hook_address)(
        const sw_memory_00001* self,
        void* address,
        void* hook_callback,
        sw_hook_handle* handle_out,
        sw_ptr_out original_out
    );

    /**
     * @brief Disable a function address hook.
     *
     * @param[in]   self     Memory interface, must not be NULL.
     * @param[in]   handle   Live handle returned by hook_address, must not be NULL.
     *
     * @return Status code.
     * @retval      `SW_E_INVALID_ARG`  Self or handle is NULL.
     * @retval      `SW_OK`             Hook was disabled and destroyed.
     *
     * @note The handle and its original trampoline are invalid after this call.
     */
    sw_status (*unhook_address)(
        const sw_memory_00001* self,
        const sw_hook_handle handle
    );

    /**
     * @brief Create and enable a hook for a virtual function table entry.
     *
     * @param[in]   self           Memory interface, must not be NULL.
     * @param[in]   vtable         Virtual function table address, must not be NULL.
     * @param[in]   offset         Zero-based entry index in the table, not a byte
     *                             offset. Must refer to a valid entry.
     * @param[in]   hook_callback  Replacement function, must not be NULL.
     * @param[out]  handle_out     Handle storage, must not be NULL. Receives
     *                             the hook handle on success, or NULL on failure.
     * @param[out]  original_out   Pointer storage, must not be NULL. Receives
     *                             a trampoline for calling the original function
     *                             on success, or NULL on failure.
     *
     * @return Status code.
     * @retval      `SW_E_INVALID_ARG`  A required pointer is NULL or the index exceeds INT_MAX.
     * @retval      `SW_OK`             A non-NULL original trampoline was created.
     * @retval      `SW_E_FAILED`       Original trampoline is NULL; hook was not enabled.
     *
     * @note Pass the vtable address itself, not an object instance.
     * @note The callback and original function must use the target function's
     * signature and calling convention, including its instance argument.
     * @note The original trampoline is checked before enabling the hook.
     * A failed hook is destroyed and both outputs are set to NULL.
     * @note Release the handle with unhook_vtable. The original trampoline
     * must not be used after the hook is removed.
     */
    sw_status (*hook_vtable)(
        const sw_memory_00001* self,
        void* vtable,
        uint32_t offset,
        void* hook_callback,
        sw_hook_handle* handle_out,
        sw_ptr_out original_out
    );

    /**
     * @brief Disable a virtual function hook.
     *
     * @param[in]   self     Memory interface, must not be NULL.
     * @param[in]   handle   Live handle returned by hook_vtable, must not be NULL.
     *
     * @return Status code.
     * @retval      `SW_E_INVALID_ARG`  Self or handle is NULL.
     * @retval      `SW_OK`             Hook was disabled and destroyed.
     *
     * @note The handle and its original trampoline are invalid after this call.
     */
    sw_status (*unhook_vtable)(
        const sw_memory_00001* self,
        const sw_hook_handle handle
    );

    /**
     * @brief Look up a signature address from the host's loaded gamedata.
     *
     * @param[in]   self               Memory interface, must not be NULL.
     * @param[in]   name               Null-terminated gamedata signature name,
     *                                 must not be NULL.
     * @param[out]  address_out        Pointer storage, must not be NULL. Receives the
     *                                 stored address when the name exists; otherwise
     *                                 unchanged.
     *
     * @return Status code.
     * @retval      `SW_OK`             A non-NULL address was found.
     * @retval      `SW_E_INVALID_ARG`  A required pointer is NULL or the name does not exist.
     * @retval      `SW_E_FAILED`       Stored address is NULL.
     */
    sw_status (*gamedata_resolve_signature)(
        const sw_memory_00001* self,
        const char* name,
        sw_ptr_out address_out
    );

    /**
     * @brief Look up an offset from the host's loaded gamedata.
     *
     * @param[in]   self               Memory interface, must not be NULL.
     * @param[in]   name               Null-terminated gamedata offset name,
     *                                 must not be NULL.
     * @param[out]  offset_out         Offset storage, must not be NULL. Receives the
     *                                 stored offset when the name exists; otherwise
     *                                 unchanged.
     *
     * @return Status code.
     * @retval      `SW_OK`             An offset was found, including zero.
     * @retval      `SW_E_INVALID_ARG`  A required pointer is NULL or the name does not exist.
     */
    sw_status (*gamedata_get_offset)(
        const sw_memory_00001* self,
        const char* name,
        uint32_t* offset_out
    );

    /**
     * @brief Scan a library for a signature and resolve its runtime address.
     *
     * @param[in]   self          Memory interface, must not be NULL.
     * @param[in]   library       Null-terminated binary name, e.g. "server" or "engine2".
     *                            must not be NULL.
     * @param[in]   pattern       Null-terminated pattern accepted by S2BinLib,
     *                            must not be NULL.
     * @param[out]  address_out   Pointer storage, must not be NULL. Receives
     *                            the matched address on success.
     *
     * @return Status code.
     * @retval      `SW_E_INVALID_ARG`  A required pointer is NULL.
     * @retval      `SW_OK`             A non-NULL address was resolved.
     * @retval      `SW_EFAILED`        Scan failed or no address was resolved.
     *
     * @note The output is only valid on success.
     */
    sw_status (*resolve_signature)(
        const sw_memory_00001* self,
        const char* library,
        const char* pattern,
        sw_ptr_out address_out
    );

    /**
     * @brief Find a class's virtual function table in a library.
     *
     * @param[in]   self          Memory interface, must not be NULL.
     * @param[in]   library       Null-terminated binary name, e.g. "server" or "engine2".
     *                            must not be NULL.
     * @param[in]   vtable        Null-terminated class name used to identify
     *                            the virtual function table, must not be NULL.
     * @param[out]  address_out   Pointer storage, must not be NULL. Receives
     *                            the table's runtime address on success.
     *
     * @return Status code.
     * @retval      `SW_E_INVALID_ARG`  A required pointer is NULL.
     * @retval      `SW_OK`             A non-NULL table address was resolved.
     * @retval      `SW_EFAILED`        Lookup failed or no address was resolved.
     *
     * @note The output is only valid on success. The table belongs to the
     * library and must not be freed.
     * @see hook_vtable
     */
    sw_status (*find_vtable)(
        const sw_memory_00001* self,
        const char* library,
        const char* vtable,
        sw_ptr_out address_out
    );

    /**
     * @brief Look up a Valve interface.
     *
     * @param[in]   self            Memory interface, must not be NULL.
     * @param[in]   interface_name  Null-terminated interface version name,
     *                              must not be NULL.
     * @param[out]  interface_out   Pointer storage, must not be NULL. Receives
     *                              the interface, or NULL if it was not found.
     *                              (Game object, use external SDK for its type)
     *
     * @retval      `SW_OK`             A non-NULL interface was found.
     * @retval      `SW_E_FAILED`       Interface lookup failed.
     * @retval      `SW_E_INVALID_ARG`  A required pointer is NULL.
     *
     * @note The returned interface belongs to the game and must not be freed.
     */
    sw_status (*get_valve_interface)(
        const sw_memory_00001* self,
        const char* interface_name,
        sw_ptr_out interface_out
    );

};

typedef sw_memory_00001 sw_memory;

/** @brief Schema API interface type. */
typedef struct sw_schema_00001 sw_schema_00001;

/** @brief Schema field lookup and network state change APIs. */
struct sw_schema_00001 {

    /**
     * @brief Look up a schema field's byte offset within its declaring class.
     *
     * @param[in]   self        Schema interface, must not be NULL.
     * @param[in]   class_name  Null-terminated schema class name, must not be NULL.
     * @param[in]   field_name  Null-terminated schema field name, must not be NULL.
     * @param[out]  offset_out  Result storage, must not be NULL. Receives the
     *                          byte offset on success; unchanged on failure.
     *
     * @retval      `SW_OK`             Field was found; its offset may be zero.
     * @retval      `SW_E_INVALID_ARG`  A required pointer is NULL or the class or field does not exist.
     *
     * @note Class and field names are case-sensitive. For inherited fields,
     * use the class that declares the field.
     */
    sw_status (*get_schema_offset)(
        const sw_schema_00001* self,
        const char* class_name,
        const char* field_name,
        uint32_t* offset_out
    );

    /**
     * @brief Notify the game that a schema field's value has changed.
     *
     * @param[in]  self        Schema interface, must not be NULL.
     * @param[in]  object      Live instance of the declaring class, must not be NULL.
     *                         (Game object, use external SDK for its type)
     * @param[in]  class_name  Null-terminated schema class name, must not be NULL.
     * @param[in]  field_name  Null-terminated schema field name, must not be NULL.
     *
     * @retval      `SW_OK`             The field exists and the notification was submitted.
     * @retval      `SW_E_INVALID_ARG`  A required pointer is NULL or the class or field does not exist.
     *
     * @note Call after modifying the field, on the game thread. Names are
     * case-sensitive; use the class that declares the field.
     */
    sw_status (*set_state_changed)(
        const sw_schema_00001* self,
        void* object,
        const char* class_name,
        const char* field_name
    );
};

/** @brief Extension schema API. */
typedef sw_schema_00001 sw_schema;

/** @brief Core event API interface type. */
typedef struct sw_event_00001 sw_event_00001;

/**
 * @brief Opaque handle to a registered core event listener.
 *
 * @note `SW_INVALID_LISTENER` (`0`) is never a valid handle. Active listeners can be
 * unregistered explicitly with `sw_event::unregister`, and any remaining listeners
 * owned by an extension are automatically unregistered by the host before unload.
 */
typedef uint64_t sw_event_listener;

/** @brief Sentinel value representing an absent or invalid event listener handle. */
#define SW_INVALID_LISTENER ((sw_event_listener)0)

/**
 * @brief Invoked after the server processes a game tick (not invoked during hibernation).
 * @param[in] simulating  Nonzero when the server is simulating entities this tick, 0 otherwise.
 * @param[in] first_tick  Nonzero if this is the first tick simulated in the current frame.
 * @param[in] last_tick   Nonzero if this is the last tick simulated in the current frame.
 * @param[in] user_data   User data supplied at registration.
 */
typedef void (*sw_on_tick_00001_fn)(
    int32_t simulating,
    int32_t first_tick,
    int32_t last_tick,
    void* user_data
);
typedef sw_on_tick_00001_fn sw_on_tick_fn;

/**
 * @brief Invoked on each pre-world update frame, including while the server is hibernating.
 * @param[in] simulating  Nonzero when the world is simulating, 0 otherwise.
 * @param[in] user_data   User data supplied at registration.
 */
typedef void (*sw_on_world_update_00001_fn)(
    int32_t simulating,
    void* user_data
);
typedef sw_on_world_update_00001_fn sw_on_world_update_fn;

/**
 * @brief Invoked when the network game server session starts up.
 * @param[in] user_data   User data supplied at registration.
 */
typedef void (*sw_on_startup_server_00001_fn)(
    void* user_data
);
typedef sw_on_startup_server_00001_fn sw_on_startup_server_fn;

/**
 * @brief Invoked after a map level finishes loading.
 * @param[in] map_name    Null-terminated level name, valid for the duration of the callback.
 * @param[in] user_data   User data supplied at registration.
 */
typedef void (*sw_on_map_load_00001_fn)(
    const char* map_name,
    void* user_data
);
typedef sw_on_map_load_00001_fn sw_on_map_load_fn;

/**
 * @brief Invoked before the currently loaded map level is unloaded.
 * @param[in] map_name    Null-terminated level name, valid for the duration of the callback.
 * @param[in] user_data   User data supplied at registration.
 */
typedef void (*sw_on_map_unload_00001_fn)(
    const char* map_name,
    void* user_data
);
typedef sw_on_map_unload_00001_fn sw_on_map_unload_fn;

/**
 * @brief Invoked when the game server's Steamworks API is activated.
 * @param[in] user_data   User data supplied at registration.
 */
typedef void (*sw_on_steam_api_activated_00001_fn)(
    void* user_data
);
typedef sw_on_steam_api_activated_00001_fn sw_on_steam_api_activated_fn;

/**
 * @brief Invoked while building the game session resource manifest for precaching.
 * @param[in] resource_manifest  Pointer to `IEntityResourceManifest` to pass to `sw_event::add_precache_resource`. (Game object, use external SDK for its type)
 * @param[in] user_data          User data supplied at registration.
 */
typedef void (*sw_on_precache_resource_00001_fn)(
    void* resource_manifest,
    void* user_data
);
typedef sw_on_precache_resource_00001_fn sw_on_precache_resource_fn;

/**
 * @brief Invoked when a client initiates a connection to the server.
 * @param[in] player_id   Zero-based player slot index.
 * @param[in] steam_id    Unverified 64-bit SteamID supplied during connection, or 0 for bots.
 * @param[in] name        Null-terminated client name, valid for the duration of the callback.
 * @param[in] network_id  Null-terminated network ID string, valid for the duration of the callback.
 * @param[in] user_data   User data supplied at registration.
 * @return Return `SW_HOOK_STOP` or `SW_HOOK_CANCEL_ORIGINAL` to reject the connection.
 */
typedef sw_hook_result (*sw_on_client_connected_00001_fn)(
    int32_t player_id,
    uint64_t steam_id,
    const char* name,
    const char* network_id,
    void* user_data
);
typedef sw_on_client_connected_00001_fn sw_on_client_connected_fn;

/**
 * @brief Invoked when a client's connection to the server is established.
 * @param[in] player_id       Zero-based player slot index.
 * @param[in] steam_id        64-bit SteamID associated with the client, or 0 for fake clients.
 * @param[in] is_fake_player  Nonzero for bots / fake clients, 0 for human clients.
 * @param[in] user_data       User data supplied at registration.
 */
typedef void (*sw_on_client_connection_established_00001_fn)(
    int32_t player_id,
    uint64_t steam_id,
    int32_t is_fake_player,
    void* user_data
);
typedef sw_on_client_connection_established_00001_fn sw_on_client_connection_established_fn;

/**
 * @brief Invoked after a client is fully put into the server.
 * @param[in] player_id    Zero-based player slot index.
 * @param[in] client_kind  Client category (`SW_CLIENT_PLAYER`, `SW_CLIENT_BOT`, `SW_CLIENT_HLTV`).
 * @param[in] user_data    User data supplied at registration.
 */
typedef void (*sw_on_client_put_in_server_00001_fn)(
    int32_t player_id,
    sw_client_kind client_kind,
    void* user_data
);
typedef sw_on_client_put_in_server_00001_fn sw_on_client_put_in_server_fn;

/**
 * @brief Invoked when a client disconnects from the server.
 * @param[in] player_id  Zero-based player slot index.
 * @param[in] reason     Engine network disconnection reason (`ENetworkDisconnectionReason`).
 * @param[in] user_data  User data supplied at registration.
 */
typedef void (*sw_on_client_disconnected_00001_fn)(
    int32_t player_id,
    int32_t reason,
    void* user_data
);
typedef sw_on_client_disconnected_00001_fn sw_on_client_disconnected_fn;

/**
 * @brief Invoked when a player's input button state transitions between pressed and released.
 * @param[in] player_id   Zero-based player slot index.
 * @param[in] key         Host-mapped key identifier, or `SW_KEY_UNKNOWN` if unmapped.
 * @param[in] raw_button  Zero-based bit index (`0..63`) in `CInButtonState`.
 * @param[in] pressed     1 if the button is now pressed, 0 if released.
 * @param[in] user_data   User data supplied at registration.
 */
typedef void (*sw_on_client_key_state_changed_00001_fn)(
    int32_t player_id,
    sw_key_kind key,
    uint32_t raw_button,
    int32_t pressed,
    void* user_data
);
typedef sw_on_client_key_state_changed_00001_fn sw_on_client_key_state_changed_fn;

/**
 * @brief Invoked when a client transmits a voice packet.
 * @param[in] player_id  Zero-based player slot index.
 * @param[in] user_data  User data supplied at registration.
 */
typedef void (*sw_on_client_voice_00001_fn)(
    int32_t player_id,
    void* user_data
);
typedef sw_on_client_voice_00001_fn sw_on_client_voice_fn;

/**
 * @brief Invoked when a client updates replicated userinfo settings (such as name).
 * @param[in] player_id  Zero-based player slot index.
 * @param[in] user_data  User data supplied at registration.
 */
typedef void (*sw_on_client_settings_changed_00001_fn)(
    int32_t player_id,
    void* user_data
);
typedef sw_on_client_settings_changed_00001_fn sw_on_client_settings_changed_fn;

/**
 * @brief Invoked when a client passes Steam authentication.
 * @param[in] player_id  Zero-based player slot index.
 * @param[in] steam_id   Authenticated 64-bit SteamID.
 * @param[in] user_data  User data supplied at registration.
 */
typedef void (*sw_on_client_steam_authorize_00001_fn)(
    int32_t player_id,
    uint64_t steam_id,
    void* user_data
);
typedef sw_on_client_steam_authorize_00001_fn sw_on_client_steam_authorize_fn;

/**
 * @brief Invoked when a client's Steam authentication fails or is revoked.
 * @param[in] player_id              Zero-based player slot index.
 * @param[in] steam_id               64-bit SteamID from the failed ticket.
 * @param[in] auth_session_response  Steam `EAuthSessionResponse` code.
 * @param[in] user_data              User data supplied at registration.
 */
typedef void (*sw_on_client_steam_authorize_fail_00001_fn)(
    int32_t player_id,
    uint64_t steam_id,
    int32_t auth_session_response,
    void* user_data
);
typedef sw_on_client_steam_authorize_fail_00001_fn sw_on_client_steam_authorize_fail_fn;

/**
 * @brief Invoked when an entity instance is allocated (not yet fully spawned).
 * @param[in] entity     Pointer to `CEntityInstance`. (Game object, use external SDK for its type)
 * @param[in] user_data  User data supplied at registration.
 */
typedef void (*sw_on_entity_created_00001_fn)(
    void* entity,
    void* user_data
);
typedef sw_on_entity_created_00001_fn sw_on_entity_created_fn;

/**
 * @brief Invoked when an entity instance finishes spawning.
 * @param[in] entity     Pointer to `CEntityInstance`. (Game object, use external SDK for its type)
 * @param[in] user_data  User data supplied at registration.
 */
typedef void (*sw_on_entity_spawned_00001_fn)(
    void* entity,
    void* user_data
);
typedef sw_on_entity_spawned_00001_fn sw_on_entity_spawned_fn;

/**
 * @brief Invoked before an entity instance is deleted.
 * @param[in] entity     Pointer to `CEntityInstance`. (Game object, use external SDK for its type)
 * @param[in] user_data  User data supplied at registration.
 */
typedef void (*sw_on_entity_deleted_00001_fn)(
    void* entity,
    void* user_data
);
typedef sw_on_entity_deleted_00001_fn sw_on_entity_deleted_fn;

/**
 * @brief Invoked when an entity's hierarchy parent changes.
 * @param[in] entity      Pointer to `CEntityInstance`. (Game object, use external SDK for its type)
 * @param[in] new_parent  Pointer to the new parent `CEntityInstance`, or NULL if detached. (Game object, use external SDK for its type)
 * @param[in] user_data   User data supplied at registration.
 */
typedef void (*sw_on_entity_parent_changed_00001_fn)(
    void* entity,
    void* new_parent,
    void* user_data
);
typedef sw_on_entity_parent_changed_00001_fn sw_on_entity_parent_changed_fn;

/**
 * @brief Invoked before or after a console command (`ConCommand`) is executed.
 * @param[in] argc            Number of tokenized arguments (`argv[0]` is the command name).
 * @param[in] argv            Array of `argc` null-terminated argument strings, valid during callback.
 * @param[in] command_string  Null-terminated full command line string, valid during callback.
 * @param[in] command         Pointer to the underlying `CCommand` instance. (Game object, use external SDK for its type)
 * @param[in] mode            `SW_HOOK_MODE_PRE` or `SW_HOOK_MODE_POST`.
 * @param[in] user_data       User data supplied at registration.
 * @return In `SW_HOOK_MODE_PRE`, return `SW_HOOK_STOP` or `SW_HOOK_CANCEL_ORIGINAL` to block execution;
 *         ignored in `SW_HOOK_MODE_POST`.
 */
typedef sw_hook_result (*sw_on_command_execute_00001_fn)(
    int32_t argc,
    const char* const* argv,
    const char* command_string,
    void* command,
    sw_hook_mode mode,
    void* user_data
);
typedef sw_on_command_execute_00001_fn sw_on_command_execute_fn;

/**
 * @brief Invoked when a ConVar's value changes.
 * @param[in] convar_name  Null-terminated ConVar name, valid during the callback.
 * @param[in] player_id    Player slot index responsible for the change, or -1 for server.
 * @param[in] new_value    Null-terminated new string value, valid during the callback.
 * @param[in] old_value    Null-terminated previous string value, valid during the callback.
 * @param[in] user_data    User data supplied at registration.
 */
typedef void (*sw_on_convar_value_changed_00001_fn)(
    const char* convar_name,
    int32_t player_id,
    const char* new_value,
    const char* old_value,
    void* user_data
);
typedef sw_on_convar_value_changed_00001_fn sw_on_convar_value_changed_fn;

/**
 * @brief Invoked when a new ConVar is registered with the engine.
 * @param[in] convar_name  Null-terminated ConVar name, valid during the callback.
 * @param[in] user_data    User data supplied at registration.
 */
typedef void (*sw_on_convar_created_00001_fn)(
    const char* convar_name,
    void* user_data
);
typedef sw_on_convar_created_00001_fn sw_on_convar_created_fn;

/**
 * @brief Invoked when a new ConCommand is registered with the engine.
 * @param[in] command_name  Null-terminated ConCommand name, valid during the callback.
 * @param[in] user_data     User data supplied at registration.
 */
typedef void (*sw_on_concommand_created_00001_fn)(
    const char* command_name,
    void* user_data
);
typedef sw_on_concommand_created_00001_fn sw_on_concommand_created_fn;

/**
 * @brief Invoked when the engine outputs a log message.
 * @param[in] message    Null-terminated log message, valid during the callback.
 * @param[in] user_data  User data supplied at registration.
 * @note Dispatched asynchronously on the host's dedicated console output worker thread.
 * Synchronize before accessing game-thread-only state.
 */
typedef void (*sw_on_console_output_00001_fn)(
    const char* message,
    void* user_data
);
typedef sw_on_console_output_00001_fn sw_on_console_output_fn;

/**
 * @brief Core engine, player, entity, and console event subscription APIs.
 *
 * @note Obtain this interface via `core->query_interface(core, SW_IFACE_EVENT, &event)`.
 * All `listener_out` parameters are optional (`NULL` may be passed when manual
 * unregistration is not needed). Any listeners still active when the owning
 * extension unloads are automatically unregistered by the host after the unload
 * callback returns and before the extension binary is unmapped.
 */
struct sw_event_00001 {

    /**
     * @brief Unregister an active event listener owned by this extension.
     *
     * @param[in]  self      Event interface, must not be NULL.
     * @param[in]  listener  Live listener handle returned by this interface, must not be 0.
     *
     * @return Status code.
     * @retval      `SW_OK`             Listener was unregistered.
     * @retval      `SW_E_INVALID_ARG`  Self is NULL, or the handle is invalid, already
     *                                  unregistered, or owned by another extension.
     */
    sw_status (*unregister)(
        const sw_event_00001* self,
        sw_event_listener listener
    );

    /**
     * @brief Add a resource path to a manifest during `on_precache_resource`.
     *
     * @param[in]  self               Event interface, must not be NULL.
     * @param[in]  resource_manifest  Pointer to `IEntityResourceManifest` received in `on_precache_resource`,
     *                                must not be NULL. (Game object, use external SDK for its type)
     * @param[in]  path               Null-terminated non-empty asset path, must not be NULL.
     *
     * @return Status code.
     * @retval      `SW_OK`             Resource was added to the manifest.
     * @retval      `SW_E_INVALID_ARG`  Self, manifest, or path is NULL, or path is empty.
     * @retval      `SW_E_FAILED`       Required engine gamedata offset is unavailable.
     */
    sw_status (*add_precache_resource)(
        const sw_event_00001* self,
        void* resource_manifest,
        const char* path
    );

    /**
     * @brief Subscribe to server game ticks (hot path; not called during hibernation).
     *
     * @param[in]   self          Event interface, must not be NULL.
     * @param[in]   callback      Callback to invoke, must not be NULL.
     * @param[in]   user_data     User data passed to callback, can be NULL.
     * @param[out]  listener_out  Optional handle storage, can be NULL.
     *
     * @retval      `SW_OK`             Listener was registered.
     * @retval      `SW_E_INVALID_ARG`  Self or callback is NULL.
     */
    sw_status (*on_tick)(
        const sw_event_00001* self,
        sw_on_tick_00001_fn callback,
        void* user_data,
        sw_event_listener* listener_out
    );

    /**
     * @brief Subscribe to pre-world update frames (hot path; includes hibernation).
     *
     * @param[in]   self          Event interface, must not be NULL.
     * @param[in]   callback      Callback to invoke, must not be NULL.
     * @param[in]   user_data     User data passed to callback, can be NULL.
     * @param[out]  listener_out  Optional handle storage, can be NULL.
     *
     * @retval      `SW_OK`             Listener was registered.
     * @retval      `SW_E_INVALID_ARG`  Self or callback is NULL.
     */
    sw_status (*on_world_update)(
        const sw_event_00001* self,
        sw_on_world_update_00001_fn callback,
        void* user_data,
        sw_event_listener* listener_out
    );

    /**
     * @brief Subscribe to network game server startup notifications.
     *
     * @param[in]   self          Event interface, must not be NULL.
     * @param[in]   callback      Callback to invoke, must not be NULL.
     * @param[in]   user_data     User data passed to callback, can be NULL.
     * @param[out]  listener_out  Optional handle storage, can be NULL.
     *
     * @retval      `SW_OK`             Listener was registered.
     * @retval      `SW_E_INVALID_ARG`  Self or callback is NULL.
     */
    sw_status (*on_startup_server)(
        const sw_event_00001* self,
        sw_on_startup_server_00001_fn callback,
        void* user_data,
        sw_event_listener* listener_out
    );

    /**
     * @brief Subscribe to map load notifications.
     *
     * @param[in]   self          Event interface, must not be NULL.
     * @param[in]   callback      Callback to invoke, must not be NULL.
     * @param[in]   user_data     User data passed to callback, can be NULL.
     * @param[out]  listener_out  Optional handle storage, can be NULL.
     *
     * @retval      `SW_OK`             Listener was registered.
     * @retval      `SW_E_INVALID_ARG`  Self or callback is NULL.
     */
    sw_status (*on_map_load)(
        const sw_event_00001* self,
        sw_on_map_load_00001_fn callback,
        void* user_data,
        sw_event_listener* listener_out
    );

    /**
     * @brief Subscribe to map unload notifications.
     *
     * @param[in]   self          Event interface, must not be NULL.
     * @param[in]   callback      Callback to invoke, must not be NULL.
     * @param[in]   user_data     User data passed to callback, can be NULL.
     * @param[out]  listener_out  Optional handle storage, can be NULL.
     *
     * @retval      `SW_OK`             Listener was registered.
     * @retval      `SW_E_INVALID_ARG`  Self or callback is NULL.
     */
    sw_status (*on_map_unload)(
        const sw_event_00001* self,
        sw_on_map_unload_00001_fn callback,
        void* user_data,
        sw_event_listener* listener_out
    );

    /**
     * @brief Subscribe to game server Steamworks API activation notifications.
     *
     * @param[in]   self          Event interface, must not be NULL.
     * @param[in]   callback      Callback to invoke, must not be NULL.
     * @param[in]   user_data     User data passed to callback, can be NULL.
     * @param[out]  listener_out  Optional handle storage, can be NULL.
     *
     * @retval      `SW_OK`             Listener was registered.
     * @retval      `SW_E_INVALID_ARG`  Self or callback is NULL.
     */
    sw_status (*on_steam_api_activated)(
        const sw_event_00001* self,
        sw_on_steam_api_activated_00001_fn callback,
        void* user_data,
        sw_event_listener* listener_out
    );

    /**
     * @brief Subscribe to resource manifest precache callbacks.
     *
     * @param[in]   self          Event interface, must not be NULL.
     * @param[in]   callback      Callback to invoke, must not be NULL.
     * @param[in]   user_data     User data passed to callback, can be NULL.
     * @param[out]  listener_out  Optional handle storage, can be NULL.
     *
     * @retval      `SW_OK`             Listener was registered.
     * @retval      `SW_E_INVALID_ARG`  Self or callback is NULL.
     * @see add_precache_resource
     */
    sw_status (*on_precache_resource)(
        const sw_event_00001* self,
        sw_on_precache_resource_00001_fn callback,
        void* user_data,
        sw_event_listener* listener_out
    );

    /**
     * @brief Subscribe to client connection attempts (interceptable).
     *
     * @param[in]   self          Event interface, must not be NULL.
     * @param[in]   callback      Callback to invoke, must not be NULL.
     * @param[in]   user_data     User data passed to callback, can be NULL.
     * @param[out]  listener_out  Optional handle storage, can be NULL.
     *
     * @retval      `SW_OK`             Listener was registered.
     * @retval      `SW_E_INVALID_ARG`  Self or callback is NULL.
     */
    sw_status (*on_client_connected)(
        const sw_event_00001* self,
        sw_on_client_connected_00001_fn callback,
        void* user_data,
        sw_event_listener* listener_out
    );

    /**
     * @brief Subscribe to client connection established notifications.
     *
     * @param[in]   self          Event interface, must not be NULL.
     * @param[in]   callback      Callback to invoke, must not be NULL.
     * @param[in]   user_data     User data passed to callback, can be NULL.
     * @param[out]  listener_out  Optional handle storage, can be NULL.
     *
     * @retval      `SW_OK`             Listener was registered.
     * @retval      `SW_E_INVALID_ARG`  Self or callback is NULL.
     */
    sw_status (*on_client_connection_established)(
        const sw_event_00001* self,
        sw_on_client_connection_established_00001_fn callback,
        void* user_data,
        sw_event_listener* listener_out
    );

    /**
     * @brief Subscribe to client put-in-server notifications.
     *
     * @param[in]   self          Event interface, must not be NULL.
     * @param[in]   callback      Callback to invoke, must not be NULL.
     * @param[in]   user_data     User data passed to callback, can be NULL.
     * @param[out]  listener_out  Optional handle storage, can be NULL.
     *
     * @retval      `SW_OK`             Listener was registered.
     * @retval      `SW_E_INVALID_ARG`  Self or callback is NULL.
     */
    sw_status (*on_client_put_in_server)(
        const sw_event_00001* self,
        sw_on_client_put_in_server_00001_fn callback,
        void* user_data,
        sw_event_listener* listener_out
    );

    /**
     * @brief Subscribe to client disconnection notifications.
     *
     * @param[in]   self          Event interface, must not be NULL.
     * @param[in]   callback      Callback to invoke, must not be NULL.
     * @param[in]   user_data     User data passed to callback, can be NULL.
     * @param[out]  listener_out  Optional handle storage, can be NULL.
     *
     * @retval      `SW_OK`             Listener was registered.
     * @retval      `SW_E_INVALID_ARG`  Self or callback is NULL.
     */
    sw_status (*on_client_disconnected)(
        const sw_event_00001* self,
        sw_on_client_disconnected_00001_fn callback,
        void* user_data,
        sw_event_listener* listener_out
    );

    /**
     * @brief Subscribe to player button press and release transitions.
     *
     * @param[in]   self          Event interface, must not be NULL.
     * @param[in]   callback      Callback to invoke, must not be NULL.
     * @param[in]   user_data     User data passed to callback, can be NULL.
     * @param[out]  listener_out  Optional handle storage, can be NULL.
     *
     * @retval      `SW_OK`             Listener was registered.
     * @retval      `SW_E_INVALID_ARG`  Self or callback is NULL.
     */
    sw_status (*on_client_key_state_changed)(
        const sw_event_00001* self,
        sw_on_client_key_state_changed_00001_fn callback,
        void* user_data,
        sw_event_listener* listener_out
    );

    /**
     * @brief Subscribe to client voice packet notifications.
     *
     * @param[in]   self          Event interface, must not be NULL.
     * @param[in]   callback      Callback to invoke, must not be NULL.
     * @param[in]   user_data     User data passed to callback, can be NULL.
     * @param[out]  listener_out  Optional handle storage, can be NULL.
     *
     * @retval      `SW_OK`             Listener was registered.
     * @retval      `SW_E_INVALID_ARG`  Self or callback is NULL.
     */
    sw_status (*on_client_voice)(
        const sw_event_00001* self,
        sw_on_client_voice_00001_fn callback,
        void* user_data,
        sw_event_listener* listener_out
    );

    /**
     * @brief Subscribe to client userinfo settings change notifications.
     *
     * @param[in]   self          Event interface, must not be NULL.
     * @param[in]   callback      Callback to invoke, must not be NULL.
     * @param[in]   user_data     User data passed to callback, can be NULL.
     * @param[out]  listener_out  Optional handle storage, can be NULL.
     *
     * @retval      `SW_OK`             Listener was registered.
     * @retval      `SW_E_INVALID_ARG`  Self or callback is NULL.
     */
    sw_status (*on_client_settings_changed)(
        const sw_event_00001* self,
        sw_on_client_settings_changed_00001_fn callback,
        void* user_data,
        sw_event_listener* listener_out
    );

    /**
     * @brief Subscribe to client Steam authentication success notifications.
     *
     * @param[in]   self          Event interface, must not be NULL.
     * @param[in]   callback      Callback to invoke, must not be NULL.
     * @param[in]   user_data     User data passed to callback, can be NULL.
     * @param[out]  listener_out  Optional handle storage, can be NULL.
     *
     * @retval      `SW_OK`             Listener was registered.
     * @retval      `SW_E_INVALID_ARG`  Self or callback is NULL.
     */
    sw_status (*on_client_steam_authorize)(
        const sw_event_00001* self,
        sw_on_client_steam_authorize_00001_fn callback,
        void* user_data,
        sw_event_listener* listener_out
    );

    /**
     * @brief Subscribe to client Steam authentication failure notifications.
     *
     * @param[in]   self          Event interface, must not be NULL.
     * @param[in]   callback      Callback to invoke, must not be NULL.
     * @param[in]   user_data     User data passed to callback, can be NULL.
     * @param[out]  listener_out  Optional handle storage, can be NULL.
     *
     * @retval      `SW_OK`             Listener was registered.
     * @retval      `SW_E_INVALID_ARG`  Self or callback is NULL.
     */
    sw_status (*on_client_steam_authorize_fail)(
        const sw_event_00001* self,
        sw_on_client_steam_authorize_fail_00001_fn callback,
        void* user_data,
        sw_event_listener* listener_out
    );

    /**
     * @brief Subscribe to entity allocation notifications.
     *
     * @param[in]   self          Event interface, must not be NULL.
     * @param[in]   callback      Callback to invoke, must not be NULL.
     * @param[in]   user_data     User data passed to callback, can be NULL.
     * @param[out]  listener_out  Optional handle storage, can be NULL.
     *
     * @retval      `SW_OK`             Listener was registered.
     * @retval      `SW_E_INVALID_ARG`  Self or callback is NULL.
     */
    sw_status (*on_entity_created)(
        const sw_event_00001* self,
        sw_on_entity_created_00001_fn callback,
        void* user_data,
        sw_event_listener* listener_out
    );

    /**
     * @brief Subscribe to entity spawn notifications.
     *
     * @param[in]   self          Event interface, must not be NULL.
     * @param[in]   callback      Callback to invoke, must not be NULL.
     * @param[in]   user_data     User data passed to callback, can be NULL.
     * @param[out]  listener_out  Optional handle storage, can be NULL.
     *
     * @retval      `SW_OK`             Listener was registered.
     * @retval      `SW_E_INVALID_ARG`  Self or callback is NULL.
     */
    sw_status (*on_entity_spawned)(
        const sw_event_00001* self,
        sw_on_entity_spawned_00001_fn callback,
        void* user_data,
        sw_event_listener* listener_out
    );

    /**
     * @brief Subscribe to entity deletion notifications.
     *
     * @param[in]   self          Event interface, must not be NULL.
     * @param[in]   callback      Callback to invoke, must not be NULL.
     * @param[in]   user_data     User data passed to callback, can be NULL.
     * @param[out]  listener_out  Optional handle storage, can be NULL.
     *
     * @retval      `SW_OK`             Listener was registered.
     * @retval      `SW_E_INVALID_ARG`  Self or callback is NULL.
     */
    sw_status (*on_entity_deleted)(
        const sw_event_00001* self,
        sw_on_entity_deleted_00001_fn callback,
        void* user_data,
        sw_event_listener* listener_out
    );

    /**
     * @brief Subscribe to entity hierarchy parent change notifications.
     *
     * @param[in]   self          Event interface, must not be NULL.
     * @param[in]   callback      Callback to invoke, must not be NULL.
     * @param[in]   user_data     User data passed to callback, can be NULL.
     * @param[out]  listener_out  Optional handle storage, can be NULL.
     *
     * @retval      `SW_OK`             Listener was registered.
     * @retval      `SW_E_INVALID_ARG`  Self or callback is NULL.
     */
    sw_status (*on_entity_parent_changed)(
        const sw_event_00001* self,
        sw_on_entity_parent_changed_00001_fn callback,
        void* user_data,
        sw_event_listener* listener_out
    );

    /**
     * @brief Subscribe to pre or post `ConCommand` execution hooks.
     *
     * @param[in]   self          Event interface, must not be NULL.
     * @param[in]   mode          `SW_HOOK_MODE_PRE` or `SW_HOOK_MODE_POST`.
     * @param[in]   callback      Callback to invoke, must not be NULL.
     * @param[in]   user_data     User data passed to callback, can be NULL.
     * @param[out]  listener_out  Optional handle storage, can be NULL.
     *
     * @retval      `SW_OK`             Listener was registered.
     * @retval      `SW_E_INVALID_ARG`  Self or callback is NULL, or `mode` is invalid.
     */
    sw_status (*on_command_execute)(
        const sw_event_00001* self,
        sw_hook_mode mode,
        sw_on_command_execute_00001_fn callback,
        void* user_data,
        sw_event_listener* listener_out
    );

    /**
     * @brief Subscribe to ConVar value change notifications.
     *
     * @param[in]   self          Event interface, must not be NULL.
     * @param[in]   callback      Callback to invoke, must not be NULL.
     * @param[in]   user_data     User data passed to callback, can be NULL.
     * @param[out]  listener_out  Optional handle storage, can be NULL.
     *
     * @retval      `SW_OK`             Listener was registered.
     * @retval      `SW_E_INVALID_ARG`  Self or callback is NULL.
     */
    sw_status (*on_convar_value_changed)(
        const sw_event_00001* self,
        sw_on_convar_value_changed_00001_fn callback,
        void* user_data,
        sw_event_listener* listener_out
    );

    /**
     * @brief Subscribe to ConVar creation notifications.
     *
     * @param[in]   self          Event interface, must not be NULL.
     * @param[in]   callback      Callback to invoke, must not be NULL.
     * @param[in]   user_data     User data passed to callback, can be NULL.
     * @param[out]  listener_out  Optional handle storage, can be NULL.
     *
     * @retval      `SW_OK`             Listener was registered.
     * @retval      `SW_E_INVALID_ARG`  Self or callback is NULL.
     */
    sw_status (*on_convar_created)(
        const sw_event_00001* self,
        sw_on_convar_created_00001_fn callback,
        void* user_data,
        sw_event_listener* listener_out
    );

    /**
     * @brief Subscribe to ConCommand creation notifications.
     *
     * @param[in]   self          Event interface, must not be NULL.
     * @param[in]   callback      Callback to invoke, must not be NULL.
     * @param[in]   user_data     User data passed to callback, can be NULL.
     * @param[out]  listener_out  Optional handle storage, can be NULL.
     *
     * @retval      `SW_OK`             Listener was registered.
     * @retval      `SW_E_INVALID_ARG`  Self or callback is NULL.
     */
    sw_status (*on_concommand_created)(
        const sw_event_00001* self,
        sw_on_concommand_created_00001_fn callback,
        void* user_data,
        sw_event_listener* listener_out
    );

    /**
     * @brief Subscribe to asynchronous engine console output messages.
     *
     * @param[in]   self          Event interface, must not be NULL.
     * @param[in]   callback      Callback to invoke on the console worker thread, must not be NULL.
     * @param[in]   user_data     User data passed to callback, can be NULL.
     * @param[out]  listener_out  Optional handle storage, can be NULL.
     *
     * @retval      `SW_OK`             Listener was registered.
     * @retval      `SW_E_INVALID_ARG`  Self or callback is NULL.
     *
     * @note Callbacks execute on the dedicated console output dispatch thread.
     */
    sw_status (*on_console_output)(
        const sw_event_00001* self,
        sw_on_console_output_00001_fn callback,
        void* user_data,
        sw_event_listener* listener_out
    );

};

/** @brief Extension core event API. */
typedef sw_event_00001 sw_event;

// ----- Entity Constants & Types -----
    /**
     * @brief Raw 32-bit Source 2 entity reference handle (`CEntityHandle` / `CHandle<T>`).
     *
     * @note Binary layout matches schema `CHandle` fields (`uint32_t`) 1:1, so handles
     * read via `sw_schema` can be passed directly to `sw_entity` without conversion.
     */
    typedef uint32_t sw_entity_handle;

    /** @brief Sentinel value representing an invalid `sw_entity_handle`. */
    #define SW_INVALID_ENTITY_HANDLE ((sw_entity_handle)0xFFFFFFFFu)

    /** @brief Sentinel value representing an invalid 24-bit network-packed entity handle. */
    #define SW_INVALID_PACKED_ENTITY_HANDLE ((uint32_t)0x00FFFFFFu)

    /** @brief Sentinel value representing an invalid entity index. */
    #define SW_INVALID_ENTITY_INDEX ((uint32_t)0xFFFFFFFFu)

    /** @brief Pass as `player_id` in `set_transmit_state` to target all connected players. */
    #define SW_ALL_PLAYERS (-1)

    /**
     * @brief Stack-allocated iterator state for `sw_entity_00001` (64 bytes, 1 cache line).
     *
     * @note Initialize with `sw_entity::iter_init`. Owns no heap memory and requires
     * no cleanup or destroy call; loops may break or return early at any point without
     * leaking resources. Treat `opaque` as host-private storage.
     */
    typedef struct sw_entity_iter_00001 {
        uint64_t opaque[8];
    } sw_entity_iter_00001;

    /** @brief Extension entity iterator state. */
    typedef sw_entity_iter_00001 sw_entity_iter;
// ------------------------------------

/** @brief Entity API interface type. */
typedef struct sw_entity_00001 sw_entity_00001;

/**
 * @brief High-performance entity iteration, lookup, metadata, lifecycle, and transmit APIs.
 *
 * @note Obtain this interface via `core->query_interface(core, SW_IFACE_ENTITY, &entity)`.
 * Unless noted otherwise, entity iteration, lookup, and lifecycle operations must be called
 * on the game thread after the entity system becomes active (`on_startup_server`).
 */
struct sw_entity_00001 {

    /**
     * @brief Initialize a stack-allocated entity iterator with an optional designer-name filter.
     *
     * @param[in]   self              Entity interface, must not be NULL.
     * @param[out]  iter              Caller-allocated iterator storage, must not be NULL.
     * @param[in]   designer_pattern  Optional null-terminated filter pattern. Pass NULL, `""`,
     *                                or `"*"` to match all live entities; pass an exact name
     *                                (e.g. `"weapon_ak47"`, `"cs_gamerules"`) for O(K) bucket
     *                                lookup; or use `*` (zero or more characters) and `?`
     *                                (any single character) wildcards (e.g. `"weapon_*"`,
     *                                `"*_projectile"`). Case-sensitive. If non-NULL, the string
     *                                must remain valid while advancing `iter`.
     *
     * @return Status code.
     * @retval      `SW_OK`                  Iterator is initialized and ready to advance.
     * @retval      `SW_E_INVALID_ARG`       Self or `iter` is NULL.
     * @retval      `SW_E_INVALID_OPERATION` Entity system is not yet initialized.
     */
    sw_status (*iter_init)(
        const sw_entity_00001* self,
        sw_entity_iter_00001* iter,
        const char* designer_pattern
    );

    /**
     * @brief Rewind an already-initialized iterator back to its starting position.
     *
     * @param[in]      self  Entity interface, must not be NULL.
     * @param[in,out]  iter  Previously initialized iterator, must not be NULL.
     *
     * @return Status code.
     * @retval      `SW_OK`                  Iterator was rewound.
     * @retval      `SW_E_INVALID_ARG`       Self or `iter` is NULL, or `iter` was not initialized.
     * @retval      `SW_E_INVALID_OPERATION` Entity system is not active.
     */
    sw_status (*iter_reset)(
        const sw_entity_00001* self,
        sw_entity_iter_00001* iter
    );

    /**
     * @brief Advance the iterator and return the next matching live `CEntityInstance*`.
     *
     * @param[in]      self  Entity interface, must not be NULL.
     * @param[in,out]  iter  Initialized iterator, must not be NULL.
     *
     * @return Pointer to `CEntityInstance`, or NULL when iteration is complete or args are invalid.
     *         (Game object, use external SDK for its type)
     *
     * @note Safe against entity creation and `despawn` inside the loop body.
     */
    void* (*iter_next)(
        const sw_entity_00001* self,
        sw_entity_iter_00001* iter
    );

    /**
     * @brief Advance the iterator and return the next matching live entity handle.
     *
     * @param[in]      self  Entity interface, must not be NULL.
     * @param[in,out]  iter  Initialized iterator, must not be NULL.
     *
     * @return Live `sw_entity_handle`, or `SW_INVALID_ENTITY_HANDLE` when iteration is complete
     *         or args are invalid.
     *
     * @note Safe against entity creation and `despawn` inside the loop body.
     */
    sw_entity_handle (*iter_next_handle)(
        const sw_entity_00001* self,
        sw_entity_iter_00001* iter
    );

    /**
     * @brief Advance the iterator and fill up to `capacity` matching `CEntityInstance*` pointers.
     *
     * @param[in]      self          Entity interface, must not be NULL.
     * @param[in,out]  iter          Initialized iterator, must not be NULL.
     * @param[out]     entities_out  Array of at least `capacity` pointer elements, must not be NULL
     *                               when `capacity > 0`. Receives `CEntityInstance*` pointers.
     *                               (Game object, use external SDK for its type)
     * @param[in]      capacity      Maximum number of pointers to write.
     *
     * @return Number of entity pointers written (`0` when exhausted or on invalid arguments).
     */
    uint32_t (*iter_next_batch)(
        const sw_entity_00001* self,
        sw_entity_iter_00001* iter,
        sw_ptr_out entities_out,
        uint32_t capacity
    );

    /**
     * @brief Advance the iterator and fill up to `capacity` matching live entity handles.
     *
     * @param[in]      self         Entity interface, must not be NULL.
     * @param[in,out]  iter         Initialized iterator, must not be NULL.
     * @param[out]     handles_out  Array of at least `capacity` `sw_entity_handle` elements, must
     *                              not be NULL when `capacity > 0`.
     * @param[in]      capacity     Maximum number of handles to write.
     *
     * @return Number of handles written (`0` when exhausted or on invalid arguments).
     */
    uint32_t (*iter_next_handle_batch)(
        const sw_entity_00001* self,
        sw_entity_iter_00001* iter,
        sw_entity_handle* handles_out,
        uint32_t capacity
    );

    /**
     * @brief Check whether a raw entity pointer refers to a currently live entity.
     *
     * @param[in]  self    Entity interface, must not be NULL.
     * @param[in]  entity  Candidate `CEntityInstance*` address, can be NULL or stale.
     *                     (Game object, use external SDK for its type)
     *
     * @return `1` if `entity` is tracked, live, and not marked for deletion; `0` otherwise.
     *
     * @note Verified through the host's tracked-address table before touching entity memory,
     * so passing NULL or a previously freed entity address will not fault.
     */
    int32_t (*is_valid)(
        const sw_entity_00001* self,
        const void* entity
    );

    /**
     * @brief Check whether a `sw_entity_handle` resolves to a currently live entity.
     *
     * @param[in]  self    Entity interface, must not be NULL.
     * @param[in]  handle  Entity handle to validate.
     *
     * @return `1` if valid and live, `0` otherwise (becomes `0` immediately upon `despawn`).
     */
    int32_t (*is_handle_valid)(
        const sw_entity_00001* self,
        sw_entity_handle handle
    );

    /**
     * @brief Resolve an entity handle to its `CEntityInstance*` in O(1).
     *
     * @param[in]  self    Entity interface, must not be NULL.
     * @param[in]  handle  Entity handle to resolve.
     *
     * @return Pointer to `CEntityInstance`, or NULL if the handle is invalid or expired.
     *         (Game object, use external SDK for its type)
     */
    void* (*get_by_handle)(
        const sw_entity_00001* self,
        sw_entity_handle handle
    );

    /**
     * @brief Look up a live entity by its slot index (`0 .. 32767`) in O(1).
     *
     * @param[in]  self   Entity interface, must not be NULL.
     * @param[in]  index  Entity slot index.
     *
     * @return Pointer to `CEntityInstance`, or NULL if the slot is empty, pending deletion,
     *         or out of range. (Game object, use external SDK for its type)
     */
    void* (*get_by_index)(
        const sw_entity_00001* self,
        uint32_t index
    );

    /**
     * @brief Obtain the 32-bit reference handle (`CEntityHandle`) for a live entity pointer.
     *
     * @param[in]  self    Entity interface, must not be NULL.
     * @param[in]  entity  Pointer to `CEntityInstance`. (Game object, use external SDK for its type)
     *
     * @return Valid `sw_entity_handle`, or `SW_INVALID_ENTITY_HANDLE` if `entity` is invalid.
     */
    sw_entity_handle (*get_handle)(
        const sw_entity_00001* self,
        const void* entity
    );

    /**
     * @brief Unpack a 24-bit network/event packed entity handle into a full `sw_entity_handle`.
     *
     * @param[in]  self           Entity interface, must not be NULL.
     * @param[in]  packed_handle  24-bit packed handle (`0x00FFFFFF` denotes invalid).
     *
     * @return Valid `sw_entity_handle` if the packed index and 10-bit serial match a live
     *         entity, or `SW_INVALID_ENTITY_HANDLE` otherwise.
     */
    sw_entity_handle (*handle_from_packed)(
        const sw_entity_00001* self,
        uint32_t packed_handle
    );

    /**
     * @brief Pack a live `sw_entity_handle` into Source 2's 24-bit network integer format.
     *
     * @param[in]  self    Entity interface, must not be NULL.
     * @param[in]  handle  Full 32-bit entity handle.
     *
     * @return 24-bit packed handle, or `SW_INVALID_PACKED_ENTITY_HANDLE` (`0x00FFFFFF`) if invalid.
     */
    uint32_t (*handle_to_packed)(
        const sw_entity_00001* self,
        sw_entity_handle handle
    );

    /**
     * @brief Return the active `CGameEntitySystem*` instance, or NULL if not yet initialized.
     *
     * @param[in]  self  Entity interface, must not be NULL.
     *
     * @return Pointer to `CGameEntitySystem`, or NULL.
     *         (Game object, use external SDK for its type)
     */
    void* (*get_entity_system)(
        const sw_entity_00001* self
    );

    /**
     * @brief Return the active `CCSGameRules*` singleton, or NULL if no game rules are active.
     *
     * @param[in]  self  Entity interface, must not be NULL.
     *
     * @return Pointer to `CCSGameRules`, or NULL.
     *         (Game object, use external SDK for its type)
     */
    void* (*get_game_rules)(
        const sw_entity_00001* self
    );

    /**
     * @brief Return the slot index (`0 .. 32767`) of a live entity.
     *
     * @param[in]  self    Entity interface, must not be NULL.
     * @param[in]  entity  Pointer to `CEntityInstance`. (Game object, use external SDK for its type)
     *
     * @return Entity slot index, or `SW_INVALID_ENTITY_INDEX` if `entity` is invalid.
     */
    uint32_t (*get_index)(
        const sw_entity_00001* self,
        const void* entity
    );

    /**
     * @brief Return the interned designer/class name (e.g. `"weapon_ak47"`) of a live entity.
     *
     * @param[in]  self    Entity interface, must not be NULL.
     * @param[in]  entity  Pointer to `CEntityInstance`. (Game object, use external SDK for its type)
     *
     * @return Borrowed null-terminated string (`""` if unset), or NULL if `entity` is invalid.
     *         Backed by the engine symbol table; do not free.
     */
    const char* (*get_designer_name)(
        const sw_entity_00001* self,
        const void* entity
    );

    /**
     * @brief Return the targetname (`m_name`) of a live entity.
     *
     * @param[in]  self    Entity interface, must not be NULL.
     * @param[in]  entity  Pointer to `CEntityInstance`. (Game object, use external SDK for its type)
     *
     * @return Borrowed null-terminated string (`""` if unnamed), or NULL if `entity` is invalid.
     *         Backed by the engine symbol table; do not free.
     */
    const char* (*get_name)(
        const sw_entity_00001* self,
        const void* entity
    );

    /**
     * @brief Allocate an unspawned entity instance by designer name (`UTIL::CreateEntityByName`).
     *
     * @param[in]   self           Entity interface, must not be NULL.
     * @param[in]   designer_name  Null-terminated non-empty designer name, must not be NULL.
     * @param[in]   forced_index   Requested entity index, or `-1` for automatic assignment.
     * @param[out]  entity_out     Pointer storage, must not be NULL. Receives the allocated
     *                             `CEntityInstance*` on success, or NULL on failure.
     *                             (Game object, use external SDK for its type)
     *
     * @return Status code.
     * @retval      `SW_OK`                  Entity was allocated; call `spawn` to finish spawning.
     * @retval      `SW_E_INVALID_ARG`       Self, `designer_name` (or empty), or `entity_out` is NULL,
     *                                       or `forced_index < -1`.
     * @retval      `SW_E_INVALID_OPERATION` Entity system is not active or called off the game thread.
     * @retval      `SW_E_FAILED`            Creation failed (unknown designer name or occupied index);
     *                                       `entity_out` is set to NULL.
     */
    sw_status (*create_by_name)(
        const sw_entity_00001* self,
        const char* designer_name,
        int32_t forced_index,
        sw_ptr_out entity_out
    );

    /**
     * @brief Dispatch spawn on an entity created with `create_by_name` (`CBaseEntity::DispatchSpawn`).
     *
     * @param[in]  self               Entity interface, must not be NULL.
     * @param[in]  entity             Live `CEntityInstance*`, must not be NULL.
     *                                (Game object, use external SDK for its type)
     * @param[in]  entity_key_values  Optional `CEntityKeyValues*` spawn parameters, can be NULL.
     *                                (Game object, use external SDK for its type)
     *
     * @return Status code.
     * @retval      `SW_OK`                  Spawn was dispatched.
     * @retval      `SW_E_INVALID_ARG`       Self is NULL, or `entity` is NULL or invalid.
     * @retval      `SW_E_INVALID_OPERATION` Entity system is not active or called off the game thread.
     * @retval      `SW_E_FAILED`            Underlying engine function could not be resolved.
     */
    sw_status (*spawn)(
        const sw_entity_00001* self,
        void* entity,
        void* entity_key_values
    );

    /**
     * @brief Mark and remove a live entity via `UTIL::Remove`.
     *
     * @param[in]  self    Entity interface, must not be NULL.
     * @param[in]  entity  Live `CEntityInstance*`, must not be NULL.
     *                     (Game object, use external SDK for its type)
     *
     * @return Status code.
     * @retval      `SW_OK`                  Removal was dispatched.
     * @retval      `SW_E_INVALID_ARG`       Self is NULL, or `entity` is NULL or invalid.
     * @retval      `SW_E_INVALID_OPERATION` Entity system is not active or called off the game thread.
     * @retval      `SW_E_FAILED`            Underlying engine function could not be resolved.
     */
    sw_status (*despawn)(
        const sw_entity_00001* self,
        void* entity
    );

    /**
     * @brief Block or allow network transmission of a networked entity (`index < 16384`).
     *
     * @param[in]  self          Entity interface, must not be NULL.
     * @param[in]  entity        Live networked `CEntityInstance*`, must not be NULL.
     *                           (Game object, use external SDK for its type)
     * @param[in]  player_id     Target player slot (`0 .. max_players - 1`), or `SW_ALL_PLAYERS` (`-1`).
     * @param[in]  transmitting  Nonzero to allow transmission, `0` to block transmission.
     *
     * @return Status code.
     * @retval      `SW_OK`                  Transmit state was updated.
     * @retval      `SW_E_INVALID_ARG`       Self is NULL, `entity` is invalid, or `player_id` is invalid.
     * @retval      `SW_E_INVALID_OPERATION` Entity is non-networkable (`index >= 16384`).
     */
    sw_status (*set_transmit_state)(
        const sw_entity_00001* self,
        const void* entity,
        int32_t player_id,
        int32_t transmitting
    );

    /**
     * @brief Check whether a networked entity is allowed to transmit to a specific player.
     *
     * @param[in]   self              Entity interface, must not be NULL.
     * @param[in]   entity            Live networked `CEntityInstance*`, must not be NULL.
     *                                (Game object, use external SDK for its type)
     * @param[in]   player_id         Target player slot (`0 .. max_players - 1`).
     * @param[out]  transmitting_out  Result storage, must not be NULL. Receives `1` if
     *                                transmitting, or `0` if blocked.
     *
     * @return Status code.
     * @retval      `SW_OK`                  Result was written to `transmitting_out`.
     * @retval      `SW_E_INVALID_ARG`       Self or `transmitting_out` is NULL, `entity` is invalid,
     *                                       or `player_id` does not refer to an active player slot.
     * @retval      `SW_E_INVALID_OPERATION` Entity is non-networkable (`index >= 16384`).
     */
    sw_status (*is_transmitting)(
        const sw_entity_00001* self,
        const void* entity,
        int32_t player_id,
        int32_t* transmitting_out
    );

};

/** @brief Extension entity API. */
typedef sw_entity_00001 sw_entity;

/** @brief Legacy v1 core API (`SW_IFACE_CORE_00001`). */
struct sw_core_00001 {
    /** @brief Extension metadata registration APIs. */
    sw_init_00001* init;
    /** @brief Memory allocation, hooks, and address lookup APIs. */
    sw_memory_00001* memory;
    /** @brief Schema field lookup and network state change APIs. */
    sw_schema_00001* schema;
    /** @brief Shared pointer registry API. */
    sw_shared_00001* shared;
};

/**
 * @brief Modular extension core API (`SW_IFACE_CORE_00002`).
 *
 * @note Subsystem interfaces (`SW_IFACE_MEMORY`, `SW_IFACE_SCHEMA`, `SW_IFACE_SHARED`,
 * `SW_IFACE_EVENT`, `SW_IFACE_ENTITY`, etc.) are queried on demand via `query_interface` so each
 * subsystem can evolve its version independently without changing `sw_core_00002`.
 */
struct sw_core_00002 {
    /** @brief Extension metadata registration and lifecycle APIs. */
    sw_init_00001* init;

    /**
     * @brief Query a versioned subsystem interface from the host.
     *
     * @param[in]   self       Core interface, must not be NULL.
     * @param[in]   iface      Null-terminated interface identifier (e.g. `SW_IFACE_MEMORY`,
     *                         `SW_IFACE_SCHEMA`, `SW_IFACE_SHARED`, `SW_IFACE_EVENT`,
     *                         `SW_IFACE_ENTITY`), must not be NULL.
     * @param[out]  iface_out  Pointer storage, must not be NULL. Receives the requested
     *                         interface on success, or NULL if it was not found.
     *
     * @return Status code.
     * @retval      `SW_OK`             Interface was found.
     * @retval      `SW_E_INVALID_ARG`  Self, iface, or output storage is NULL.
     * @retval      `SW_E_FAILED`       Interface was not found; `iface_out` is set to NULL.
     *
     * @note Returned interfaces belong to the host and remain valid until the extension
     * is unloaded, including during its unload callback. Do not free them.
     */
    sw_status (*query_interface)(
        const sw_core_00002* self,
        const char* iface,
        sw_ptr_out iface_out
    );
};

#endif
