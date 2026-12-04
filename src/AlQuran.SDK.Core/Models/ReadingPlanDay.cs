namespace AlQuran.SDK.Models;

/// <summary>
/// One day of a plan to read the whole Quran (a khatm) over a number of days.
/// Each day covers whole Mushaf pages, so a day never starts or ends mid-page.
/// </summary>
public sealed class ReadingPlanDay
{
    /// <summary>
    /// The 1-based day number.
    /// </summary>
    public int Day { get; }

    /// <summary>
    /// The first Mushaf page to read (1-604).
    /// </summary>
    public int StartPage { get; }

    /// <summary>
    /// The last Mushaf page to read (1-604).
    /// </summary>
    public int EndPage { get; }

    /// <summary>
    /// The number of pages to read on this day.
    /// </summary>
    public int PageCount => EndPage - StartPage + 1;

    /// <summary>
    /// The Surah of the first Ayah to read.
    /// </summary>
    public int StartSurah { get; }

    /// <summary>
    /// The first Ayah to read, within <see cref="StartSurah"/>.
    /// </summary>
    public int StartAyah { get; }

    /// <summary>
    /// The Surah of the last Ayah to read.
    /// </summary>
    public int EndSurah { get; }

    /// <summary>
    /// The last Ayah to read, within <see cref="EndSurah"/>.
    /// </summary>
    public int EndAyah { get; }

    /// <summary>
    /// The number of Ayahs to read on this day.
    /// </summary>
    public int AyahCount { get; }

    internal ReadingPlanDay(int day, int startPage, int endPage, int startSurah, int startAyah, int endSurah, int endAyah, int ayahCount)
    {
        Day = day;
        StartPage = startPage;
        EndPage = endPage;
        StartSurah = startSurah;
        StartAyah = startAyah;
        EndSurah = endSurah;
        EndAyah = endAyah;
        AyahCount = ayahCount;
    }

    /// <inheritdoc />
    public override string ToString() =>
        $"Day {Day}: pages {StartPage}-{EndPage} ({StartSurah}:{StartAyah} - {EndSurah}:{EndAyah})";
}
