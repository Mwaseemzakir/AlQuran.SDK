using AlQuran.SDK.Data;
using AlQuran.SDK.Enums;
using AlQuran.SDK.Models;

namespace AlQuran.SDK;

public static partial class Quran
{
    #region Reading Plans

    /// <summary>
    /// Builds a plan to read the whole Quran in a number of days, splitting the 604 Mushaf pages as
    /// evenly as possible. For example, 30 days gives about 20 pages a day, a common Ramadan plan.
    /// </summary>
    /// <param name="days">The number of days (1-604).</param>
    /// <returns>One entry per day, in order, covering every Ayah exactly once.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when days is outside 1-604.</exception>
    public static List<ReadingPlanDay> GetReadingPlan(int days)
    {
        if (days < 1 || days > TotalPages)
            throw new ArgumentOutOfRangeException(nameof(days), $"A reading plan must have between 1 and {TotalPages} days.");

        var plan = new List<ReadingPlanDay>(days);
        for (int day = 1; day <= days; day++)
        {
            int startPage = (int)((long)(day - 1) * TotalPages / days) + 1;
            int endPage = (int)((long)day * TotalPages / days);

            var first = QuranTextProvider.GetAyahsByPage(startPage, ScriptType.Uthmani);
            var last = QuranTextProvider.GetAyahsByPage(endPage, ScriptType.Uthmani);
            if (first.Count == 0 || last.Count == 0)
                break;

            var start = first[0];
            var end = last[last.Count - 1];

            plan.Add(new ReadingPlanDay(
                day,
                startPage,
                endPage,
                start.SurahNumber,
                start.AyahNumber,
                end.SurahNumber,
                end.AyahNumber,
                end.GlobalNumber - start.GlobalNumber + 1));
        }

        return plan;
    }

    /// <summary>
    /// Gets the Ayahs to read on one day of a reading plan.
    /// </summary>
    /// <param name="day">A day from <see cref="GetReadingPlan(int)"/>.</param>
    /// <param name="scriptType">The script type (default: Uthmani).</param>
    /// <returns>The day's Ayahs, in order.</returns>
    /// <exception cref="ArgumentNullException">Thrown when day is null.</exception>
    public static List<Ayah> GetReadingPlanAyahs(ReadingPlanDay day, ScriptType scriptType = ScriptType.Uthmani)
    {
        if (day == null)
            throw new ArgumentNullException(nameof(day));

        var result = new List<Ayah>();
        for (int page = day.StartPage; page <= day.EndPage; page++)
            result.AddRange(QuranTextProvider.GetAyahsByPage(page, scriptType));

        return result;
    }

    #endregion

    #region Rabbana Duas

    // Supplications in the Quran that begin with "Rabbana" (our Lord). A few continue into the next Ayah,
    // so each entry is a verse range. Every entry is checked against the Arabic text in the tests.
    private static readonly (int Surah, int Start, int End)[] RabbanaDuas =
    {
        (2, 127, 127), (2, 128, 128), (2, 201, 201), (2, 250, 250), (2, 286, 286),
        (3, 8, 8), (3, 9, 9), (3, 16, 16), (3, 53, 53), (3, 147, 147),
        (3, 191, 191), (3, 192, 192), (3, 193, 193), (3, 194, 194),
        (4, 75, 75), (5, 83, 83), (5, 114, 114),
        (7, 23, 23), (7, 47, 47), (7, 89, 89), (7, 126, 126),
        (10, 85, 86), (14, 38, 38), (14, 40, 40), (14, 41, 41),
        (18, 10, 10), (20, 45, 45), (23, 109, 109),
        (25, 65, 66), (25, 74, 74),
        (40, 7, 7), (40, 8, 9),
        (59, 10, 10), (60, 4, 4), (60, 5, 5), (66, 8, 8),
    };

    /// <summary>
    /// Gets the well-known "Rabbana" supplications: the duas in the Quran that begin with
    /// "رَبَّنَا" (our Lord), in Mushaf order. Pass an entry to <see cref="GetAyahRange(string, ScriptType)"/>
    /// or <see cref="GetAyahRangeWithTranslations(string, TranslationEdition[])"/> using its
    /// <see cref="VerseReference.ToString()"/> value.
    /// </summary>
    /// <returns>The verse references of the duas.</returns>
    public static List<VerseReference> GetRabbanaDuas()
    {
        return RabbanaDuas
            .Select(d => d.Start == d.End
                ? new VerseReference(d.Surah, d.Start)
                : new VerseReference(d.Surah, d.Start, d.End))
            .ToList();
    }

    #endregion
}
