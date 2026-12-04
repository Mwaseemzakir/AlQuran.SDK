using AlQuran.SDK.Data;
using AlQuran.SDK.Enums;
using AlQuran.SDK.Exceptions;
using AlQuran.SDK.Models;

namespace AlQuran.SDK;

public static partial class Quran
{
    #region Ruku Methods

    /// <summary>
    /// The total number of Rukus (sections) in the Quran: 556.
    /// </summary>
    public const int TotalRukus = 556;

    // Ruku boundaries are identical in both scripts; build them once from the Uthmani data.
    private static readonly Lazy<Ruku[]> AllRukus = new(BuildRukus, isThreadSafe: true);

    private static Ruku[] BuildRukus()
    {
        var rukus = new List<Ruku>(TotalRukus);
        int numberInSurah = 0;
        int previousSurah = 0;

        for (int number = 1; number <= TotalRukus; number++)
        {
            var ayahs = QuranTextProvider.GetAyahsByRuku(number, ScriptType.Uthmani);
            if (ayahs.Count == 0)
                continue;

            var first = ayahs[0];
            numberInSurah = first.SurahNumber == previousSurah ? numberInSurah + 1 : 1;
            previousSurah = first.SurahNumber;

            rukus.Add(new Ruku(number, first.SurahNumber, numberInSurah, first.AyahNumber, ayahs[ayahs.Count - 1].AyahNumber));
        }

        return rukus.ToArray();
    }

    /// <summary>
    /// Gets a Ruku (section) by its number across the whole Quran.
    /// </summary>
    /// <param name="number">The Ruku number (1-556).</param>
    /// <returns>The Ruku.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the number is outside 1-556.</exception>
    public static Ruku GetRuku(int number)
    {
        if (!IsValidRuku(number))
            throw new ArgumentOutOfRangeException(nameof(number), $"Ruku number must be between 1 and {TotalRukus}.");

        return AllRukus.Value[number - 1];
    }

    /// <summary>
    /// Gets all 556 Rukus in Mushaf order.
    /// </summary>
    /// <returns>A list of all Rukus.</returns>
    public static List<Ruku> GetAllRukus()
    {
        return new List<Ruku>(AllRukus.Value);
    }

    /// <summary>
    /// Gets the Rukus of a Surah, in order.
    /// </summary>
    /// <param name="surahNumber">The Surah number (1-114).</param>
    /// <returns>The Surah's Rukus.</returns>
    /// <exception cref="SurahNotFoundException">Thrown when the Surah number is invalid.</exception>
    public static List<Ruku> GetRukusBySurah(int surahNumber)
    {
        if (!IsValidSurah(surahNumber))
            throw new SurahNotFoundException($"Surah with number {surahNumber} was not found. Valid range is 1-114.");

        return AllRukus.Value.Where(r => r.SurahNumber == surahNumber).ToList();
    }

    /// <summary>
    /// Gets the number of the Ruku that contains an Ayah, or 0 if the Ayah does not exist.
    /// </summary>
    /// <param name="surahNumber">The Surah number (1-114).</param>
    /// <param name="ayahNumber">The Ayah number within the Surah.</param>
    /// <returns>The Ruku number (1-556), or 0.</returns>
    public static int GetRukuNumber(int surahNumber, int ayahNumber)
    {
        return QuranTextProvider.GetAyah(surahNumber, ayahNumber, ScriptType.Uthmani)?.Ruku ?? 0;
    }

    /// <summary>
    /// Gets all Ayahs in a Ruku.
    /// </summary>
    /// <param name="rukuNumber">The Ruku number (1-556).</param>
    /// <param name="scriptType">The script type (default: Uthmani).</param>
    /// <returns>The Ayahs of the Ruku, in order.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the number is outside 1-556.</exception>
    public static List<Ayah> GetAyahsByRuku(int rukuNumber, ScriptType scriptType = ScriptType.Uthmani)
    {
        if (!IsValidRuku(rukuNumber))
            throw new ArgumentOutOfRangeException(nameof(rukuNumber), $"Ruku number must be between 1 and {TotalRukus}.");

        return new List<Ayah>(QuranTextProvider.GetAyahsByRuku(rukuNumber, scriptType));
    }

    /// <summary>
    /// Checks whether a Ruku number is valid (1-556).
    /// </summary>
    /// <param name="number">The Ruku number.</param>
    /// <returns>True if valid.</returns>
    public static bool IsValidRuku(int number)
    {
        return number >= 1 && number <= TotalRukus;
    }

    #endregion

    #region Global Ayah Numbering

    private static readonly Lazy<int[]> AyahsBeforeSurah = new(() =>
    {
        var offsets = new int[TotalSurahs + 1];
        for (int i = 1; i < TotalSurahs; i++)
            offsets[i + 1] = offsets[i] + SurahMetadata.AllSurahs[i - 1].AyahCount;

        return offsets;
    }, isThreadSafe: true);

    /// <summary>
    /// Converts a Surah and Ayah number to the Ayah's position in the whole Quran
    /// (1 for 1:1 through 6236 for 114:6). Audio CDNs and many Quran APIs use this number.
    /// </summary>
    /// <param name="surahNumber">The Surah number (1-114).</param>
    /// <param name="ayahNumber">The Ayah number within the Surah.</param>
    /// <returns>The global Ayah number (1-6236).</returns>
    /// <exception cref="SurahNotFoundException">Thrown when the Surah number is invalid.</exception>
    /// <exception cref="AyahNotFoundException">Thrown when the Ayah number is invalid.</exception>
    public static int GetGlobalAyahNumber(int surahNumber, int ayahNumber)
    {
        var surah = GetSurah(surahNumber);
        if (ayahNumber < 1 || ayahNumber > surah.AyahCount)
            throw new AyahNotFoundException($"Ayah {ayahNumber} was not found in Surah {surahNumber}. Valid range is 1-{surah.AyahCount}.");

        return AyahsBeforeSurah.Value[surahNumber] + ayahNumber;
    }

    /// <summary>
    /// Gets an Ayah by its position in the whole Quran (1-6236).
    /// </summary>
    /// <param name="globalNumber">The global Ayah number (1-6236).</param>
    /// <param name="scriptType">The script type (default: Uthmani).</param>
    /// <returns>The Ayah.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the number is outside 1-6236.</exception>
    public static Ayah GetAyahByGlobalNumber(int globalNumber, ScriptType scriptType = ScriptType.Uthmani)
    {
        return QuranTextProvider.GetAyahByGlobalNumber(globalNumber, scriptType)
            ?? throw new ArgumentOutOfRangeException(nameof(globalNumber), $"Global Ayah number must be between 1 and {TotalAyahs}.");
    }

    #endregion
}
