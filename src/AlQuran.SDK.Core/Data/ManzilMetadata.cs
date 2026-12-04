using AlQuran.SDK.Models;

namespace AlQuran.SDK.Data;

/// <summary>
/// Contains metadata for all 7 Manzils (weekly divisions) of the Holy Quran.
/// Reading one Manzil per day allows completion of the entire Quran in one week.
/// </summary>
internal static class ManzilMetadata
{
    // The traditional seven Manzils, remembered by the mnemonic "Fami bi shawq" (فمي بشوق): each one
    // starts at the beginning of the Surah whose initial letter is in the mnemonic. These boundaries
    // match the Manzil numbers in the embedded Tanzil data (see Ayah.Manzil).
    // Format: number, startSurah, startAyah, endSurah, endAyah

    internal static readonly Manzil[] AllManzils =
    {
        new(1, 1,  1, 4,   176),  // Al-Fatiha 1:1      to An-Nisa 4:176
        new(2, 5,  1, 9,   129),  // Al-Ma'idah 5:1     to At-Tawbah 9:129
        new(3, 10, 1, 16,  128),  // Yunus 10:1         to An-Nahl 16:128
        new(4, 17, 1, 25,  77),   // Al-Isra 17:1       to Al-Furqan 25:77
        new(5, 26, 1, 36,  83),   // Ash-Shu'ara 26:1   to Ya-Sin 36:83
        new(6, 37, 1, 49,  18),   // As-Saffat 37:1     to Al-Hujurat 49:18
        new(7, 50, 1, 114, 6),    // Qaf 50:1           to An-Nas 114:6
    };

    /// <summary>
    /// Total number of Manzils in the Quran.
    /// </summary>
    internal const int TotalManzils = 7;

    private static readonly Dictionary<int, Manzil> Lookup =
        AllManzils.ToDictionary(m => m.Number);

    internal static Manzil? GetByNumber(int number)
    {
        Lookup.TryGetValue(number, out var result);
        return result;
    }
}
