using System.Reflection;
using SwiftlyS2.Shared;
using SwiftlyS2.Shared.Helpers;
using SwiftlyS2.Shared.Menu;
using Tester.Framework;
using static Tester.Framework.TestContext;

namespace Tester.Sections;

public sealed class HelpersSection( ISwiftlyCore core ) : Section(core)
{
    public override string Name => "helpers";

    private IHelpers H => Core.Helpers;

    private static void ClearVDataCache()
        => typeof(IHelpers).Assembly.GetType("SwiftlyS2.Core.Services.HelpersService")!
            .GetMethod("RenewVDataCache", BindingFlags.Public | BindingFlags.Static)!
            .Invoke(null, null);

    public override Task Test( TestContext t )
    {
        var h = H;
        var all = Enum.GetValues<ItemDefinitionIndex>();

        t.Test("ItemDefinitionIndex values are unique", () =>
        {
            var dupes = all.GroupBy(v => (int)v).Where(g => g.Count() > 1).Select(g => string.Join("/", g)).ToList();
            Expect(dupes.Count == 0, $"duplicate values: {string.Join(", ", dupes)}");
        });

        t.Test("Every ItemDefinitionIndex has a classname", () =>
        {
            var missing = all.Where(v => h.GetClassnameByDefinitionIndex(v) is null).ToList();
            Expect(missing.Count == 0, $"no classname for: {string.Join(", ", missing)}");
        });

        t.Test("Classname -> index -> classname round trip for every item", () =>
        {
            foreach (var v in all)
            {
                var name = h.GetClassnameByDefinitionIndex(v);
                if (name is null) continue;
                Equal((int)v, h.GetDefinitionIndexByClassname(name) ?? int.MinValue, $"index of {name}");
                Equal(name, h.GetClassnameByDefinitionIndex((int)v), $"classname of {(int)v}");
            }
        });

        t.Test("Enum and int overloads agree", () =>
        {
            foreach (var v in all) Equal(h.GetClassnameByDefinitionIndex((int)v), h.GetClassnameByDefinitionIndex(v), v.ToString());
        });

        t.Test("Well-known classnames", () =>
        {
            Equal(7, h.GetDefinitionIndexByClassname("weapon_ak47") ?? -1, "weapon_ak47");
            Equal(9, h.GetDefinitionIndexByClassname("weapon_awp") ?? -1, "weapon_awp");
            Equal(42, h.GetDefinitionIndexByClassname("weapon_knife") ?? -1, "weapon_knife");
            Equal(49, h.GetDefinitionIndexByClassname("weapon_c4") ?? -1, "weapon_c4");
            Equal("weapon_deagle", h.GetClassnameByDefinitionIndex(ItemDefinitionIndex.Deagle) ?? "", "Deagle");
            Equal("item_kevlar", h.GetClassnameByDefinitionIndex(ItemDefinitionIndex.ItemKevlar) ?? "", "Kevlar");
        });

        t.Test("Unknown index and classname resolve to null", () =>
        {
            Expect(h.GetClassnameByDefinitionIndex(99_999) is null, "unknown index");
            Expect(h.GetClassnameByDefinitionIndex(-1) is null, "negative index");
            Expect(h.GetDefinitionIndexByClassname("weapon_tester_nope") is null, "unknown classname");
            Expect(h.GetDefinitionIndexByClassname("") is null, "empty classname");
        });

        t.Test("Classname lookup is case-sensitive", () =>
            Expect(h.GetDefinitionIndexByClassname("WEAPON_AK47") is null, "upper-case name resolved"));

        t.Test("Null classname throws", () => Throws<ArgumentNullException>(() => h.GetDefinitionIndexByClassname(null!)));

        t.Test("GetWeaponCSDataFromKey returns data for a known weapon", () =>
        {
            ClearVDataCache();
            var data = h.GetWeaponCSDataFromKey(ItemDefinitionIndex.Ak47);
            NotNull(data, "AK-47 data");
            Expect(data!.Address != 0, "zero address");
        });

        t.Test("VData lookups are cached (same instance)", () =>
        {
            ClearVDataCache();
            var a = h.GetWeaponCSDataFromKey(ItemDefinitionIndex.Awp);
            NotNull(a, "first");
            Expect(ReferenceEquals(a, h.GetWeaponCSDataFromKey(ItemDefinitionIndex.Awp)), "enum overload not cached");
            Expect(ReferenceEquals(a, h.GetWeaponCSDataFromKey((int)ItemDefinitionIndex.Awp)), "int overload differs");
        });

        t.Test("Different weapons give different VData", () =>
        {
            ClearVDataCache();
            var ak = h.GetWeaponCSDataFromKey(ItemDefinitionIndex.Ak47);
            var awp = h.GetWeaponCSDataFromKey(ItemDefinitionIndex.Awp);
            NotNull(ak, "ak47");
            NotNull(awp, "awp");
            Expect(ak!.Address != awp!.Address, "same address for two weapons");
        });

        t.Test("Unknown item index returns null, repeatedly", () =>
        {
            ClearVDataCache();
            Expect(h.GetWeaponCSDataFromKey(99_999) is null, "unknown index");
            Expect(h.GetWeaponCSDataFromKey(99_999) is null, "unknown index (cached)");
        });

        t.Test("String-key lookup by classname describes the same weapon as the index lookup", () =>
        {
            ClearVDataCache();
            var byName = h.GetWeaponCSDataFromKey(-1, "weapon_ak47");
            NotNull(byName, "by name");
            var byIndex = h.GetWeaponCSDataFromKey(ItemDefinitionIndex.Ak47);
            NotNull(byIndex, "by index");
            Equal(byName!.Price, byIndex!.Price, "Price");
            Equal(byName.KillAward, byIndex.KillAward, "KillAward");
            Equal(byName.WeaponType, byIndex.WeaponType, "WeaponType");
            Equal(byName.PrimaryReserveAmmoMax, byIndex.PrimaryReserveAmmoMax, "PrimaryReserveAmmoMax");
        });

        t.Test("A classname lookup does not leak into the cache entry of item index 0", () =>
        {
            ClearVDataCache();
            var ak = h.GetWeaponCSDataFromKey(-1, "weapon_ak47");
            NotNull(ak, "ak47");
            var zero = h.GetWeaponCSDataFromKey(0);
            Expect(zero is null || zero.Address != ak!.Address, "index 0 resolved to the AK-47 data");
        });

        t.Test("Concurrent cached reads from pool threads", () =>
        {
            ClearVDataCache();
            var warm = h.GetWeaponCSDataFromKey(ItemDefinitionIndex.Ak47);
            NotNull(warm, "warm-up");
            var bad = new System.Collections.Concurrent.ConcurrentBag<string>();
            Task.WaitAll(Enumerable.Range(0, 8).Select(w => Task.Run(() =>
            {
                for (var i = 0; i < 1000; i++)
                    if (!ReferenceEquals(warm, h.GetWeaponCSDataFromKey(ItemDefinitionIndex.Ak47))) { bad.Add($"worker {w}"); return; }
            })).ToArray());
            Expect(bad.IsEmpty, string.Join(", ", bad));
        });

        t.Test("Helper.Colored handles plain, leading bracket, nested, unknown, case-sensitive, and long strings", () =>
        {
            Equal("", "".Colored(), "empty");
            var plain = "hello world";
            Expect(ReferenceEquals(plain, plain.Colored()), "plain string should return same instance");
            var unknownMid = "hello [unknown] world";
            Expect(ReferenceEquals(unknownMid, unknownMid.Colored()), "unknown mid-tag should return same instance");
            Equal(" [unknown]", "[unknown]".Colored(), "leading unknown bracket prepends space");
            Equal(" [RED]", "[RED]".Colored(), "color codes are case-sensitive");
            Equal(" \u0007hi \u000Bthere\u0001", "[red]hi [blue]there[/]".Colored(), "multiple color codes");
            Equal(" [\u0007", "[[red]".Colored(), "nested leading bracket");
            Equal("a[\u0004b", "a[[green]b".Colored(), "nested mid bracket");
            Equal(" \u0003x", "[lightpurple]x".Colored(), "max-length tag");
            var longText = new string('a', 600) + "[gold]" + new string('b', 600);
            Equal(new string('a', 600) + "\u0010" + new string('b', 600), longText.Colored(), "pooled buffer path");
        });

        t.Test("Helper.ParseHexColor parses RGB, RGBA, ARGB, 12-digit fallback, and rejects invalid", () =>
        {
            Equal((255, 128, 0, 255), Helper.ParseHexColor("#ff8000"), "RGB");
            Equal((15, 8, 0, 255), Helper.ParseHexColor("#f80"), "short RGB");
            Equal((17, 34, 51, 68), Helper.ParseHexColor("#11223344"), "RGBA");
            Equal((34, 51, 68, 17), Helper.ParseHexColor("#11223344", alphaFirst: true), "ARGB");
            Equal((15, 15, 15, 15), Helper.ParseHexColor("#00f00f00f00f"), "12-digit fallback to 4 groups");
            Equal(((int?)null, (int?)null, (int?)null, (int?)null), Helper.ParseHexColor("ff0000"), "missing #");
            Equal(((int?)null, (int?)null, (int?)null, (int?)null), Helper.ParseHexColor("#12345"), "invalid length");
            Equal(((int?)null, (int?)null, (int?)null, (int?)null), Helper.ParseHexColor("#gggggg"), "non-hex");
        });

        t.Test("MenuTextLayout overflow modes and NeedsRedraw match expected slices", () =>
        {
            var now = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            var s1 = new MenuTextScrollState { LastUpdate = now };
            Equal("abc...", MenuTextLayout.Apply("abcdefghij", MenuTextOverflow.TruncateEnd, 6f, s1, now), "TruncateEnd");
            Equal("cdefgh", MenuTextLayout.Apply("abcdefghij", MenuTextOverflow.TruncateBothEnds, 6f, s1, now), "TruncateBothEnds");

            var sLeft = new MenuTextScrollState { Offset = 2, LastUpdate = now };
            Equal("cdef", MenuTextLayout.Apply("abcdefgh", MenuTextOverflow.ScrollLeftFade, 4f, sLeft, now), "ScrollLeftFade");

            var sRight = new MenuTextScrollState { Offset = 2, LastUpdate = now };
            Equal("cdef", MenuTextLayout.Apply("abcdefgh", MenuTextOverflow.ScrollRightFade, 4f, sRight, now), "ScrollRightFade");

            var sRightEnd = new MenuTextScrollState { Offset = 8, LastUpdate = now };
            Equal("", MenuTextLayout.Apply("abcdefgh", MenuTextOverflow.ScrollRightFade, 4f, sRightEnd, now), "ScrollRightFade past head");

            var sLoopLeft = new MenuTextScrollState { Offset = 6, LastUpdate = now };
            Equal("gh a", MenuTextLayout.Apply("abcdefgh  ", MenuTextOverflow.ScrollLeftLoop, 4f, sLoopLeft, now), "ScrollLeftLoop wrap with trailing spaces");

            var sLoopRight = new MenuTextScrollState { Offset = 2, LastUpdate = now };
            Equal("gh a", MenuTextLayout.Apply("  abcdefgh", MenuTextOverflow.ScrollRightLoop, 4f, sLoopRight, now), "ScrollRightLoop wrap with leading spaces");

            Expect(!MenuTextLayout.NeedsRedraw("abcdefgh", MenuTextOverflow.ScrollLeftLoop, 4f, sLoopLeft, now.AddMilliseconds(50)), "NeedsRedraw before interval");
            Expect(MenuTextLayout.NeedsRedraw("abcdefgh", MenuTextOverflow.ScrollLeftLoop, 4f, sLoopLeft, now.AddMilliseconds(150)), "NeedsRedraw after interval");
        });

        return Task.CompletedTask;
    }

    public override bool ProfileInBackground => true;

    public override Task Profile( ProfileContext p )
    {
        var h = H;
        ClearVDataCache();
        _ = p.OnGame(() => h.GetWeaponCSDataFromKey(ItemDefinitionIndex.Ak47));

        p.Profile("Helpers.GetClassnameByDefinitionIndex (early entry)", () => _ = h.GetClassnameByDefinitionIndex(ItemDefinitionIndex.Deagle), 200_000);
        p.Profile("Helpers.GetClassnameByDefinitionIndex (late entry)", () => _ = h.GetClassnameByDefinitionIndex(ItemDefinitionIndex.KnifeKukri), 200_000);
        p.Profile("Helpers.GetClassnameByDefinitionIndex (unknown)", () => _ = h.GetClassnameByDefinitionIndex(99_999), 200_000);
        p.Profile("Helpers.GetDefinitionIndexByClassname (hit)", () => _ = h.GetDefinitionIndexByClassname("weapon_ak47"), 200_000);
        p.Profile("Helpers.GetDefinitionIndexByClassname (miss)", () => _ = h.GetDefinitionIndexByClassname("weapon_nope"), 200_000);
        p.Profile("Helpers.GetWeaponCSDataFromKey (cached, enum)", () => _ = h.GetWeaponCSDataFromKey(ItemDefinitionIndex.Ak47), 200_000);
        p.Profile("Helpers.GetWeaponCSDataFromKey (cached, int)", () => _ = h.GetWeaponCSDataFromKey(7), 200_000);

        p.ProfileOnGame("Helpers.GetWeaponCSDataFromKey (uncached, native)", () =>
        {
            ClearVDataCache();
            _ = p.OnGame(() => h.GetWeaponCSDataFromKey(ItemDefinitionIndex.Ak47));
        }, 5_000);
        return Task.CompletedTask;
    }
}
