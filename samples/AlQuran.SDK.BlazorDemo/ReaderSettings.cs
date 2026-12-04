using AlQuran.SDK.Enums;

namespace AlQuran.SDK.BlazorDemo;

/// <summary>
/// The reader's choices, shared by every page for the lifetime of the browser tab.
/// </summary>
public sealed class ReaderSettings
{
    public TranslationEdition Edition { get; set; } = TranslationEdition.EnglishSaheehInternational;

    public Reciter Reciter { get; set; } = Reciter.Alafasy;

    /// <summary>The MP3 currently playing, shown in the player bar.</summary>
    public string? NowPlaying { get; private set; }

    public string? NowPlayingLabel { get; private set; }

    public event Action? Changed;

    public void Play(string url, string label)
    {
        NowPlaying = url;
        NowPlayingLabel = label;
        Changed?.Invoke();
    }
}
