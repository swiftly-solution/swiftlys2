using System.Globalization;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Primitives;
using SwiftlyS2.Core.Scheduler;
using SwiftlyS2.Shared.Sounds;

namespace SwiftlyS2.Core.Menu;

internal enum MenuSound
{
    Scroll,
    Select,
    Exit,
    Fail
}

internal sealed class MenuSoundPlayer : IDisposable
{
    private const string Section = "MenuSounds";

    private static readonly (string Key, string DefaultName)[] Defaults = [
        ("Scroll", "UI.ContractType"),
        ("Select", "Vote.Cast.Yes"),
        ("Exit", "Vote.Failed"),
        ("Fail", "Vote.Cast.No")
    ];

    private sealed class SoundSettings( int version, (string Name, float Volume)[] entries )
    {
        public int Version { get; } = version;
        public (string Name, float Volume)[] Entries { get; } = entries;
    }

    private readonly IConfiguration configuration;
    private readonly ILogger<MenuSoundPlayer> logger;
    private readonly SoundEvent?[] effects = new SoundEvent?[Defaults.Length];
    private readonly int[] effectVersions = new int[Defaults.Length];
    private readonly Lock soundLock = new();
    private readonly Lock reloadLock = new();
    private readonly IDisposable reloadRegistration;

    private int configVersion = 1;
    private volatile SoundSettings settings;
    private int disposed;

    public MenuSoundPlayer( IConfiguration configuration, ILogger<MenuSoundPlayer> logger )
    {
        this.configuration = configuration;
        this.logger = logger;

        settings = BuildSettings(configuration, 1);
        reloadRegistration = ChangeToken.OnChange(
            configuration.GetReloadToken,
            () =>
            {
                lock (reloadLock)
                {
                    settings = BuildSettings(this.configuration, ++configVersion);
                }
            });
    }

    public void Play( MenuSound sound, int playerId )
    {
        if ((uint)playerId >= 64u)
        {
            return;
        }

        SchedulerManager.PostOrNow(
            (player: this, sound, playerId),
            static s => s.player.PlayOnMainThread(s.sound, s.playerId));
    }

    private void PlayOnMainThread( MenuSound sound, int playerId )
    {
        var index = ToIndex(sound);
        var snapshot = settings;
        var (name, volume) = snapshot.Entries[index];

        if (string.IsNullOrWhiteSpace(name))
        {
            return;
        }

        try
        {
            lock (soundLock)
            {
                if (Volatile.Read(ref disposed) != 0)
                {
                    return;
                }

                var effect = effects[index] ??= new();

                if (effectVersions[index] != snapshot.Version)
                {
                    effect.Name = name;
                    effect.Volume = volume;
                    effectVersions[index] = snapshot.Version;
                }

                effect.Recipients.RecipientsMask = 1UL << playerId;
                try
                {
                    _ = effect.Emit();
                }
                finally
                {
                    effect.Recipients.RecipientsMask = 0;
                }
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to play menu sound '{Sound}' for player {PlayerId}.", sound, playerId);
        }
    }

    public void Dispose()
    {
        if (Interlocked.Exchange(ref disposed, 1) != 0)
        {
            return;
        }

        reloadRegistration.Dispose();

        lock (soundLock)
        {
            for (var i = 0; i < effects.Length; i++)
            {
                effects[i]?.Dispose();
                effects[i] = null;
            }
        }
    }

    private static int ToIndex( MenuSound sound ) => sound switch {
        MenuSound.Scroll => 0,
        MenuSound.Select => 1,
        MenuSound.Exit => 2,
        MenuSound.Fail => 3,
        _ => 2
    };

    private static SoundSettings BuildSettings( IConfiguration configuration, int version )
    {
        var entries = new (string Name, float Volume)[Defaults.Length];
        for (var i = 0; i < Defaults.Length; i++)
        {
            var (key, defaultName) = Defaults[i];
            var section = configuration.GetSection($"{Section}:{key}");
            entries[i] = (
                section["Name"] ?? defaultName,
                float.TryParse(section["Volume"], NumberStyles.Float, CultureInfo.InvariantCulture, out var parsed) ? parsed : 0.75f);
        }

        return new(version, entries);
    }
}
