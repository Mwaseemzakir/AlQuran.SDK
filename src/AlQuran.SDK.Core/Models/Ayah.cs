using AlQuran.SDK.Extensions;

namespace AlQuran.SDK.Models;

/// <summary>
/// Represents an Ayah (verse) of the Holy Quran.
/// </summary>
public sealed class Ayah
{
    /// <summary>
    /// The Surah (chapter) number this Ayah belongs to (1-114).
    /// </summary>
    public int SurahNumber { get; }

    /// <summary>
    /// The Ayah (verse) number within the Surah.
    /// </summary>
    public int AyahNumber { get; }

    /// <summary>
    /// The Arabic text of the Ayah.
    /// </summary>
    public string Text { get; }

    /// <summary>
    /// The Juz (part) number this Ayah belongs to (1-30).
    /// </summary>
    public int Juz { get; }

    /// <summary>
    /// The page number in the standard Madani Mushaf.
    /// </summary>
    public int Page { get; }

    /// <summary>
    /// The Hizb quarter this Ayah belongs to (1-240).
    /// </summary>
    public int HizbQuarter { get; }

    /// <summary>
    /// The Ruku (section) this Ayah belongs to, numbered across the whole Quran (1-556).
    /// </summary>
    public int Ruku { get; }

    /// <summary>
    /// The Manzil (one of seven weekly reading portions) this Ayah belongs to (1-7).
    /// </summary>
    public int Manzil { get; }

    /// <summary>
    /// The position of this Ayah in the whole Quran, from 1 (Al-Fatiha 1:1) to 6236 (An-Nas 114:6).
    /// Audio CDNs and many Quran APIs identify verses by this number.
    /// </summary>
    public int GlobalNumber { get; internal set; }

    /// <summary>
    /// Whether this Ayah contains a Sajda (prostration) mark.
    /// </summary>
    public bool HasSajda { get; internal set; }

    /// <summary>
    /// Tashkeel-stripped, Alef-normalized form of <see cref="Text"/>, precomputed once when the
    /// Ayah is loaded so repeated searches don't have to re-run the normalization regexes on every call.
    /// </summary>
    internal string NormalizedText { get; }

    internal Ayah(int surahNumber, int ayahNumber, string text, int juz = 0, int page = 0, int hizbQuarter = 0, int ruku = 0, int manzil = 0)
    {
        SurahNumber = surahNumber;
        AyahNumber = ayahNumber;
        Text = text;
        Juz = juz;
        Page = page;
        HizbQuarter = hizbQuarter;
        Ruku = ruku;
        Manzil = manzil;
        NormalizedText = text.NormalizeForSearch();
    }

    /// <inheritdoc />
    public override string ToString() => $"[{SurahNumber}:{AyahNumber}] {(Text.Length > 50 ? Text.Substring(0, 50) + "..." : Text)}";
}
