namespace AlQuran.SDK.Models;

/// <summary>
/// Represents a Ruku: a thematic section of a Surah, traditionally marked with ع in the Mushaf margin.
/// Boundaries follow the Tanzil data: 556 Rukus, each within a single Surah. Some Indo-Pak Mushafs
/// mark 558 (see <see cref="Surah.RukuCount"/>).
/// </summary>
public sealed class Ruku
{
    /// <summary>
    /// The Ruku number across the whole Quran (1-556).
    /// </summary>
    public int Number { get; }

    /// <summary>
    /// The Surah this Ruku belongs to (1-114).
    /// </summary>
    public int SurahNumber { get; }

    /// <summary>
    /// The position of this Ruku within its Surah, starting at 1.
    /// </summary>
    public int NumberInSurah { get; }

    /// <summary>
    /// The first Ayah of the Ruku.
    /// </summary>
    public int StartAyah { get; }

    /// <summary>
    /// The last Ayah of the Ruku.
    /// </summary>
    public int EndAyah { get; }

    /// <summary>
    /// The number of Ayahs in the Ruku.
    /// </summary>
    public int AyahCount => EndAyah - StartAyah + 1;

    internal Ruku(int number, int surahNumber, int numberInSurah, int startAyah, int endAyah)
    {
        Number = number;
        SurahNumber = surahNumber;
        NumberInSurah = numberInSurah;
        StartAyah = startAyah;
        EndAyah = endAyah;
    }

    /// <inheritdoc />
    public override string ToString() => $"Ruku {Number}: {SurahNumber}:{StartAyah}-{EndAyah}";
}
