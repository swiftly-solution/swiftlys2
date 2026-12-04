using System.Globalization;
using System.Runtime.CompilerServices;
using SwiftlyS2.Core.Extensions;
using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.Scheduler;
using SwiftlyS2.Shared.Convars;
using SwiftlyS2.Shared.Natives;

namespace SwiftlyS2.Core.Convars;

internal class ConVar : IConVar
{
    private readonly IConVarService conVarService;

    private string name;
    private nint nativeRef;
    private nint minValuePtrPtr;
    private nint maxValuePtrPtr;

    protected nint NativeRef {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => nativeRef != 0 ? nativeRef : ResolveNativeRef();
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private nint ResolveNativeRef()
    {
        nativeRef = NativeConvars.FindConvarRef(name, out _, out _);
        return nativeRef;
    }

    protected nint MinValuePtrPtr => minValuePtrPtr != 0
        ? minValuePtrPtr
        : (minValuePtrPtr = NativeRef != 0 ? NativeConvars.GetMinValuePtrPtrByRef(nativeRef) : NativeConvars.GetMinValuePtrPtr(Name));

    protected nint MaxValuePtrPtr => maxValuePtrPtr != 0
        ? maxValuePtrPtr
        : (maxValuePtrPtr = NativeRef != 0 ? NativeConvars.GetMaxValuePtrPtrByRef(nativeRef) : NativeConvars.GetMaxValuePtrPtr(Name));

    public EConVarType Type { get; }
    public nint ValuePtr { get; }
    public string Name {
        get => name;
        set {
            if (!string.Equals(name, value, StringComparison.Ordinal))
            {
                name = value;
                nativeRef = 0;
                minValuePtrPtr = 0;
                maxValuePtrPtr = 0;
            }
        }
    }
    public string HelpText => NativeConvars.GetDescription(Name);
    public bool HasDefaultValue => NativeRef != 0 ? NativeConvars.HasDefaultValueByRef(nativeRef) : NativeConvars.HasDefaultValue(Name);
    public bool HasMinValue => MinValuePtrPtr.Read<nint>() != 0;
    public bool HasMaxValue => MaxValuePtrPtr.Read<nint>() != 0;

    public string ValueAsString {
        get => NativeRef != 0 ? NativeConvars.GetValueAsStringByRef(nativeRef) : NativeConvars.GetValueAsString(Name);
        set => EnsureSet(NativeRef != 0 ? NativeConvars.SetValueAsStringByRef(nativeRef, value) : NativeConvars.SetValueAsString(Name, value), "value", value);
    }

    public string MaxValueAsString {
        get => GetMaxValueAsString();
        set => EnsureSet(NativeConvars.SetMaxValueAsString(Name, value), "max value", value);
    }

    public string MinValueAsString {
        get => GetMinValueAsString();
        set => EnsureSet(NativeConvars.SetMinValueAsString(Name, value), "min value", value);
    }

    public string DefaultValueAsString {
        get => GetDefaultValueAsString();
        set => EnsureSet(NativeConvars.SetDefaultValueAsString(Name, value), "default value", value);
    }

    public ConvarFlags Flags {
        get => (ConvarFlags)(NativeRef != 0 ? NativeConvars.GetFlagsByRef(nativeRef) : NativeConvars.GetFlags(Name));
        set {
            if (NativeRef != 0)
            {
                NativeConvars.SetFlagsByRef(nativeRef, (ulong)value);
            }
            else
            {
                NativeConvars.SetFlags(Name, (ulong)value);
            }
        }
    }

    internal ConVar( string name, IConVarService conVarService )
    {
        this.name = name;
        this.conVarService = conVarService;

        nativeRef = NativeConvars.FindConvarRef(name, out var rawType, out var valuePtr);
        Type = nativeRef != 0 ? (EConVarType)rawType : (EConVarType)NativeConvars.GetConvarType(name);

        if (Type == EConVarType.EConVarType_Invalid)
        {
            throw new Exception($"Convar {Name} is of invalid type.");
        }

        ValuePtr = nativeRef != 0 ? valuePtr : NativeConvars.GetValuePtr(Name);
    }

    internal ConVar( string name, IConVarService conVarService, EConVarType type )
    {
        this.name = name;
        Type = type;

        if (Type == EConVarType.EConVarType_Invalid)
        {
            throw new Exception($"Convar {Name} is of invalid type.");
        }

        nativeRef = NativeConvars.FindConvarRef(name, out _, out var valuePtr);
        ValuePtr = nativeRef != 0 ? valuePtr : NativeConvars.GetValuePtr(Name);
        this.conVarService = conVarService;
    }

    internal ConVar( string name, IConVarService conVarService, EConVarType type, nint nativeRef, nint valuePtr )
    {
        this.name = name;
        this.nativeRef = nativeRef;
        Type = type;

        if (Type == EConVarType.EConVarType_Invalid)
        {
            throw new Exception($"Convar {Name} is of invalid type.");
        }

        ValuePtr = valuePtr;
        this.conVarService = conVarService;
    }

    public void SetInternalAsString( string value )
    {
        if (NativeRef != 0)
        {
            NativeConvars.SetValueInternalAsStringByRef(nativeRef, value);
            return;
        }
        NativeConvars.SetValueInternalAsString(Name, value);
    }

    public void QueryClient( int clientId, Action<string> callback )
    {
        conVarService.QueryClient(clientId, Name, callback);
    }

    public void ReplicateToClientAsString( int clientId, string value )
    {
        conVarService.ReplicateToClient(clientId, Name, value);
    }

    public bool TryGetDefaultValueAsString( out string defaultValue )
    {
        var hasDefaultValue = HasDefaultValue;
        defaultValue = hasDefaultValue ? GetDefaultValueAsString() : string.Empty;
        return hasDefaultValue;
    }

    public bool TryGetMinValueAsString( out string minValue )
    {
        var hasMinValue = HasMinValue;
        minValue = hasMinValue ? GetMinValueAsString() : string.Empty;
        return hasMinValue;
    }

    public bool TryGetMaxValueAsString( out string maxValue )
    {
        var hasMaxValue = HasMaxValue;
        maxValue = hasMaxValue ? GetMaxValueAsString() : string.Empty;
        return hasMaxValue;
    }

    private string GetDefaultValueAsString() => NativeConvars.GetDefaultValueAsString(Name);

    private string GetMinValueAsString() => NativeConvars.GetMinValueAsString(Name);

    private string GetMaxValueAsString() => NativeConvars.GetMaxValueAsString(Name);

    private void EnsureSet( bool succeeded, string what, string value )
    {
        if (!succeeded)
        {
            throw new ArgumentException($"Failed to set {what} of convar {Name} (type {Type}) to {value}.");
        }
    }
}

internal class ConVar<T> : ConVar, IConVar<T>
{
    private bool IsValidType => Type is > EConVarType.EConVarType_Invalid and < EConVarType.EConVarType_MAX;

    // im not sure
    private bool IsMinMaxType => IsValidType && Type is not (EConVarType.EConVarType_String or EConVarType.EConVarType_Color);

    public T MinValue {
        get => GetMinValue();
        set => SetMinValue(value);
    }

    public T MaxValue {
        get => GetMaxValue();
        set => SetMaxValue(value);
    }

    public T DefaultValue {
        get => GetDefaultValue();
        set => SetDefaultValue(value);
    }

    public T Value {
        get => GetValue();
        set => SetValue(value);
    }

    internal ConVar( string name, IConVarService conVarService ) : base(name, conVarService)
    {
        ValidateType();
    }

    internal ConVar( string name, IConVarService conVarService, EConVarType type ) : base(name, conVarService, type)
    {
        ValidateType();
    }

    internal ConVar( string name, IConVarService conVarService, EConVarType type, nint nativeRef, nint valuePtr )
        : base(name, conVarService, type, nativeRef, valuePtr)
    {
        ValidateType();
    }

    public void ValidateType()
    {
        if (!IsCompatibleWith(Type))
        {
            throw new Exception($"Type mismatch for convar {Name}. The real type is {Type}.");
        }
    }

    public void ReplicateToClient( int clientId, T value )
    {
        var text = value switch {
            bool v => v ? "1" : "0",
            short v => Format(v),
            ushort v => Format(v),
            int v => Format(v),
            uint v => Format(v),
            float v => Format(v),
            long v => Format(v),
            ulong v => Format(v),
            double v => Format(v),
            Color v => $"{v.R},{v.G},{v.B}",
            QAngle v => string.Create(CultureInfo.InvariantCulture, $"{v.Pitch},{v.Yaw},{v.Roll}"),
            Vector v => string.Create(CultureInfo.InvariantCulture, $"{v.X},{v.Y},{v.Z}"),
            Vector2D v => string.Create(CultureInfo.InvariantCulture, $"{v.X},{v.Y}"),
            Vector4D v => string.Create(CultureInfo.InvariantCulture, $"{v.X},{v.Y},{v.Z},{v.W}"),
            string v => v,
            _ => throw new ArgumentException($"Invalid type {typeof(T).Name}")
        };

        ReplicateToClientAsString(clientId, text);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public unsafe T GetValue()
    {
        return Type != EConVarType.EConVarType_String ? Unsafe.Read<T>((void*)ValuePtr) : (T)(object)ValueAsString;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public unsafe void SetValue( T value )
    {
        var cvarRef = NativeRef;
        if (Type != EConVarType.EConVarType_String)
        {
            var valuePtr = (nint)Unsafe.AsPointer(ref value);
            if (cvarRef != 0)
            {
                NativeConvars.SetValueByRef(cvarRef, valuePtr);
            }
            else
            {
                NativeConvars.SetValuePtr(Name, valuePtr);
            }
        }
        else if (value is string text)
        {
            CUtlString str = new() { Value = text };
            if (cvarRef != 0)
            {
                NativeConvars.SetValueByRef(cvarRef, (nint)(&str));
            }
            else
            {
                NativeConvars.SetValuePtr(Name, (nint)(&str));
            }
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public unsafe void SetInternal( T value )
    {
        var cvarRef = NativeRef;
        if (Type != EConVarType.EConVarType_String)
        {
            var valuePtr = (nint)Unsafe.AsPointer(ref value);
            if (cvarRef != 0)
            {
                NativeConvars.SetValueInternalByRef(cvarRef, valuePtr);
            }
            else
            {
                NativeConvars.SetValueInternalPtr(Name, valuePtr);
            }
        }
        else
        {
            CUtlString str = new() { Value = (string)(object)value! };
            if (cvarRef != 0)
            {
                NativeConvars.SetValueInternalByRef(cvarRef, (nint)(&str));
            }
            else
            {
                NativeConvars.SetValueInternalPtr(Name, (nint)(&str));
            }
        }
    }

    public T GetMinValue()
    {
        EnsureMinMaxType();

        if (!HasMinValue)
        {
            throw new InvalidOperationException($"Convar {Name} doesn't have a min value.");
        }

        return ReadThroughPointer(MinValuePtrPtr);
    }

    public T GetMaxValue()
    {
        EnsureMinMaxType();

        if (!HasMaxValue)
        {
            throw new InvalidOperationException($"Convar {Name} doesn't have a max value.");
        }

        return ReadThroughPointer(MaxValuePtrPtr);
    }

    public void SetMinValue( T minValue )
    {
        EnsureMinMaxType();
        WriteThroughPointer(MinValuePtrPtr, minValue);
    }

    public void SetMaxValue( T maxValue )
    {
        EnsureMinMaxType();
        WriteThroughPointer(MaxValuePtrPtr, maxValue);
    }

    public unsafe T GetDefaultValue()
    {
        var ptr = GetDefaultValuePtr();

        return Type != EConVarType.EConVarType_String ? Unsafe.Read<T>((void*)ptr) : (T)(object)(*(CUtlString*)ptr).Value;
    }

    public unsafe void SetDefaultValue( T defaultValue )
    {
        var ptr = GetDefaultValuePtr();

        if (Type != EConVarType.EConVarType_String)
        {
            Unsafe.Write((void*)ptr, defaultValue);
        }
        else
        {
            ptr.Write(StringPool.Allocate((string)(object)defaultValue!));
        }
    }

    public bool TryGetMinValue( out T minValue )
    {
        if (IsMinMaxType && HasMinValue)
        {
            minValue = GetMinValue();
            return true;
        }

        minValue = default!;
        return false;
    }

    public bool TryGetMaxValue( out T maxValue )
    {
        if (IsMinMaxType && HasMaxValue)
        {
            maxValue = GetMaxValue();
            return true;
        }

        maxValue = default!;
        return false;
    }

    public bool TryGetDefaultValue( out T defaultValue )
    {
        if (HasDefaultValue)
        {
            defaultValue = GetDefaultValue();
            return true;
        }

        defaultValue = default!;
        return false;
    }

    private static bool IsCompatibleWith( EConVarType type )
    {
        if (!ConVarTypes.TryGet<T>(out var expected)) return true;

        return expected is EConVarType.EConVarType_Vector3 or EConVarType.EConVarType_VectorWS
            ? type is EConVarType.EConVarType_Vector3 or EConVarType.EConVarType_VectorWS
            : type == expected;
    }

    private static string Format<TNumber>( TNumber value ) where TNumber : IFormattable =>
        value.ToString(null, CultureInfo.InvariantCulture);

    private void EnsureMinMaxType()
    {
        if (!IsMinMaxType)
        {
            throw new InvalidOperationException($"Convar {Name} is not a min/max type.");
        }
    }

    private nint GetDefaultValuePtr()
    {
        var cvarRef = NativeRef;
        var ptr = cvarRef != 0 ? NativeConvars.GetDefaultValuePtrByRef(cvarRef) : NativeConvars.GetDefaultValuePtr(Name);
        return ptr != nint.Zero ? ptr : throw new Exception($"Convar {Name} doesn't have a default value.");
    }

    private static unsafe T ReadThroughPointer( nint pointerAddress ) =>
        Unsafe.Read<T>((void*)pointerAddress.Read<nint>());

    private static unsafe void WriteThroughPointer( nint pointerAddress, T value )
    {
        if (pointerAddress.Read<nint>() == nint.Zero)
        {
            pointerAddress.Write(NativeAllocator.Alloc(16));
        }

        Unsafe.Write((void*)pointerAddress.Read<nint>(), value);
    }
}
