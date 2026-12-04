using SwiftlyS2.Core.Natives;
using SwiftlyS2.Core.Extensions;
using System.Collections.Frozen;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text;
using System.Buffers;
using SwiftlyS2.Shared.Natives;
using SwiftlyS2.Core.Scheduler;
using SwiftlyS2.Core.Misc;

namespace SwiftlyS2.Core.Schemas;

internal static class Schema
{
    private static readonly FrozenSet<ulong> dangerousFields = new ulong[] {
        0x509D90A88DFCB984, // CMaterialAttributeAnimTag.m_flValue
        0xCB1D2D708DFCB984, // CNmConstFloatNode__CDefinition.m_flValue
        0xB6A452E28DFCB984, // MaterialParamFloat_t.m_flValue
        0x37D4D7108DFCB984, // CAudioEmphasisSample.m_flValue
        0xF12966B68DFCB984, // NmPercent_t.m_flValue
        0x5EC3BE448DFCB984, // CSeqPoseSetting.m_flValue
        0xF4BEF78E8DFCB984, // ConstantInfo_t.m_flValue
        0x6295CF65B14BF634, // CCSGameRules.m_bIsValveDS
        0x6295CF65814483B8, // CCSGameRules.m_bIsQuestEligible
        0xBB0F80FC8DAFCD73, // CEconItemAttribute.m_iAttributeDefinitionIndex
        0xBB0F80FC8DFCB984, // CEconItemAttribute.m_flValue
        0xBB0F80FCE2DBFFF2, // CEconItemAttribute.m_flInitialValue
        0xBB0F80FC1021E694, // CEconItemAttribute.m_nRefundableCurrency
        0xBB0F80FCA5E9EA96, // CEconItemAttribute.m_bSetBonus
        0x28ECD7A1D82CC087, // CCSPlayerController.m_iCompetitiveRanking
        0x28ECD7A192776C10, // CCSPlayerController.m_iCompetitiveWins
        0x28ECD7A15803DF71, // CCSPlayerController.m_iCompetitiveRankType
        0x28ECD7A1C32AD2BC, // CCSPlayerController.m_iCompetitiveRankingPredicted_Win
        0x28ECD7A1BDCCE5ED, // CCSPlayerController.m_iCompetitiveRankingPredicted_Loss
        0x28ECD7A138CA4C74, // CCSPlayerController.m_iCompetitiveRankingPredicted_Tie
        0xE1A93F256A67D4C4, // CEconItemView.m_iEntityQuality
        0xE1A93F2555EF3B5F, // CEconItemView.m_iEntityLevel
        0xE1A93F25373EE446, // CEconItemView.m_iItemIDHigh
        0xE1A93F250DF29C2C, // CEconItemView.m_iItemIDLow
        0xE1A93F25C65DE986, // CEconItemView.m_iAccountID
        0xE1A93F250710ABDD, // CEconItemView.m_bInitialized
        0xE1A93F25AFD12EE8, // CEconItemView.m_szCustomName
        0xCD91F6843C990CE3, // CEconEntity.m_OriginalOwnerXuidLow
        0xCD91F6842628947F, // CEconEntity.m_OriginalOwnerXuidHigh
        0xCD91F6840A12D48F, // CEconEntity.m_nFallbackPaintKit
        0xCD91F684A1B165B2, // CEconEntity.m_nFallbackSeed
        0xCD91F68486253266, // CEconEntity.m_flFallbackWear
        0xCD91F68467ECC1E7, // CEconEntity.m_nFallbackStatTrak
    }.ToFrozenSet();

    private static readonly ulong[] dangerousBloom = BuildDangerousBloom();

    private static ulong[] BuildDangerousBloom()
    {
        var bloom = new ulong[4]; // 256-bit 2-hash Bloom filter
        foreach (var h in dangerousFields)
        {
            var b1 = (int)(((h ^ (h >> 32)) * 0x9E3779B97F4A7C15UL) >> 56);
            var b2 = (int)(((h ^ (h >> 29)) * 0xBF58476D1CE4E5B9UL) >> 56);
            bloom[b1 >> 6] |= 1UL << (b1 & 63);
            bloom[b2 >> 6] |= 1UL << (b2 & 63);
        }
        return bloom;
    }

    public static bool isFollowingServerGuidelines = GlobalState.IsFollowingServerGuidelines;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool IsDangerousField( ulong hash )
    {
        var b1 = (int)(((hash ^ (hash >> 32)) * 0x9E3779B97F4A7C15UL) >> 56);
        if ((dangerousBloom[b1 >> 6] & (1UL << (b1 & 63))) == 0)
            return false;

        var b2 = (int)(((hash ^ (hash >> 29)) * 0xBF58476D1CE4E5B9UL) >> 56);
        if ((dangerousBloom[b2 >> 6] & (1UL << (b2 & 63))) == 0)
            return false;

        return dangerousFields.Contains(hash);
    }

    [DoesNotReturn]
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void ThrowDangerousField( ulong hash ) =>
        throw new InvalidOperationException($"Cannot get or set 0x{hash:X16} while \"FollowCS2ServerGuidelines\" is enabled.\n\tTo use this operation, disable the option in core.jsonc.");

    [DoesNotReturn]
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void ThrowFieldNotFound( ulong hash ) =>
        throw new InvalidOperationException($"Field with hash 0x{hash:X16} ({hash}) not found in schema.");

    [DoesNotReturn]
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void ThrowNullHandle() =>
        throw new InvalidOperationException("Schema instance cannot be null.");

    [DoesNotReturn]
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void ThrowFixedStringTooLong( int maxSize ) =>
        throw new ArgumentException("Value is too long. Max size is " + maxSize);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static nint GetOffset( ulong hash )
    {
        if (isFollowingServerGuidelines && IsDangerousField(hash))
        {
            ThrowDangerousField(hash);
        }

        var fieldOffset = NativeSchema.GetOffset(hash);
        if (fieldOffset == -1)
        {
            ThrowFieldNotFound(hash);
        }

        return fieldOffset;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void Update( nint handle, ulong hash )
    {
        if (handle == 0) ThrowNullHandle();

        if (isFollowingServerGuidelines && IsDangerousField(hash))
        {
            ThrowDangerousField(hash);
        }
        if (NativeBinding.IsMainThread)
        {
            NativeSchema.SetStateChanged(handle, hash);
            return;
        }

        ScheduleUpdate(handle, hash);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void ScheduleUpdate( nint handle, ulong hash )
    {
        _ = SchedulerManager.QueueOrNow(() => NativeSchema.SetStateChanged(handle, hash), true);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void SetString( nint handle, nint offset, string value )
    {
        if (handle == 0) ThrowNullHandle();
        handle.Write(offset, StringPool.Allocate(value));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static unsafe void SetFixedString( nint handle, nint offset, string value, int maxSize )
    {
        if (handle == 0) ThrowNullHandle();
        if (maxSize <= 0) ThrowFixedStringTooLong(maxSize);

        var destPtr = (byte*)(handle + offset);
        var maxContentBytes = maxSize - 1;

        if ((long)value.Length * 3L <= maxContentBytes)
        {
            var written = Encoding.UTF8.GetBytes(value.AsSpan(), new Span<byte>(destPtr, maxContentBytes));
            destPtr[written] = 0;
            return;
        }

        SetFixedStringChecked(destPtr, value, maxSize);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static unsafe void SetFixedStringChecked( byte* destPtr, string value, int maxSize )
    {
        var size = Encoding.UTF8.GetByteCount(value);
        if (size + 1 > maxSize)
        {
            ThrowFixedStringTooLong(maxSize);
        }

        var written = Encoding.UTF8.GetBytes(value.AsSpan(), new Span<byte>(destPtr, size));
        destPtr[written] = 0;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static string GetString( nint handle )
    {
        return handle == 0 ? string.Empty : StringAlloc.CreateCSharpString(handle);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static string GetCUtlString( nint handle )
    {
        return handle == 0 ? string.Empty : StringAlloc.CreateCSharpString(handle);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void SetCUtlString( nint handle, nint offset, string value )
    {
        if (handle == 0) ThrowNullHandle();

        handle.AsRef<CUtlString>(offset).Value = value;
    }

}