using AlQuran.SDK.Enums;

namespace AlQuran.SDK.Models;

/// <summary>
/// Describes a Quran reciter whose recitation audio is available online.
/// </summary>
public sealed class ReciterInfo
{
    /// <summary>
    /// The reciter enum identifier.
    /// </summary>
    public Reciter Reciter { get; }

    /// <summary>
    /// The reciter's name in English (e.g., "Mishary Rashid Alafasy").
    /// </summary>
    public string EnglishName { get; }

    /// <summary>
    /// The reciter's name in Arabic script.
    /// </summary>
    public string ArabicName { get; }

    /// <summary>
    /// The edition identifier used by the audio CDN (e.g., "ar.alafasy").
    /// </summary>
    public string Identifier { get; }

    /// <summary>
    /// The MP3 bitrate in kbps used for verse-by-verse audio URLs.
    /// </summary>
    public int Bitrate { get; }

    /// <summary>
    /// Whether a single audio file per Surah is available for this reciter
    /// (see <see cref="Quran.GetSurahAudioUrl(int, Reciter)"/>).
    /// </summary>
    public bool HasSurahAudio { get; }

    internal int SurahBitrate { get; }

    internal ReciterInfo(Reciter reciter, string englishName, string arabicName, string identifier, int bitrate, int surahBitrate = 0)
    {
        Reciter = reciter;
        EnglishName = englishName;
        ArabicName = arabicName;
        Identifier = identifier;
        Bitrate = bitrate;
        SurahBitrate = surahBitrate;
        HasSurahAudio = surahBitrate > 0;
    }

    /// <inheritdoc />
    public override string ToString() => $"{EnglishName} ({ArabicName})";
}
