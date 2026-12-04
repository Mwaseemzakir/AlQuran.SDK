using AlQuran.SDK.Enums;
using AlQuran.SDK.Models;

namespace AlQuran.SDK.Data;

/// <summary>
/// Provides lazy-loaded Quran text from embedded gzip-compressed JSON resources.
/// </summary>
internal static class QuranTextProvider
{
    private static readonly Lazy<QuranTextStore> UthmaniStore = new(
        () => LoadAyahs("AlQuran.SDK.Data.Resources.quran_uthmani.json.gz"), isThreadSafe: true);

    private static readonly Lazy<QuranTextStore> SimpleStore = new(
        () => LoadAyahs("AlQuran.SDK.Data.Resources.quran_simple.json.gz"), isThreadSafe: true);

    private static QuranTextStore GetStore(ScriptType scriptType)
    {
        return scriptType == ScriptType.Uthmani ? UthmaniStore.Value : SimpleStore.Value;
    }

    /// <summary>
    /// Gets all Ayahs for a specific Surah. The returned list is shared/cached internally —
    /// callers that hand it back to public API consumers must copy it first.
    /// </summary>
    internal static List<Ayah> GetAyahsForSurah(int surahNumber, ScriptType scriptType)
    {
        var store = GetStore(scriptType);
        return store.BySurah.TryGetValue(surahNumber, out var ayahs) ? ayahs : new List<Ayah>();
    }

    /// <summary>
    /// Gets a specific Ayah.
    /// </summary>
    internal static Ayah? GetAyah(int surahNumber, int ayahNumber, ScriptType scriptType)
    {
        var ayahs = GetAyahsForSurah(surahNumber, scriptType);
        return ayahs.Count == 0 ? null : FindByAyahNumber(ayahs, ayahNumber);
    }

    /// <summary>
    /// Gets all Ayahs across the entire Quran, in natural Mushaf order. The returned list is
    /// shared/cached internally — callers that hand it back to public API consumers must copy it first.
    /// </summary>
    internal static List<Ayah> GetAllAyahs(ScriptType scriptType)
    {
        return GetStore(scriptType).All;
    }

    /// <summary>
    /// Gets all Ayahs on a specific page of the standard Madani Mushaf. The returned list is
    /// shared/cached internally — callers that hand it back to public API consumers must copy it first.
    /// </summary>
    internal static List<Ayah> GetAyahsByPage(int page, ScriptType scriptType)
    {
        var store = GetStore(scriptType);
        return store.ByPage.TryGetValue(page, out var ayahs) ? ayahs : new List<Ayah>();
    }

    /// <summary>
    /// Gets all Ayahs in a specific Hizb quarter. The returned list is shared/cached internally —
    /// callers that hand it back to public API consumers must copy it first.
    /// </summary>
    internal static List<Ayah> GetAyahsByHizbQuarter(int hizbQuarter, ScriptType scriptType)
    {
        var store = GetStore(scriptType);
        return store.ByHizbQuarter.TryGetValue(hizbQuarter, out var ayahs) ? ayahs : new List<Ayah>();
    }

    /// <summary>
    /// Gets all Ayahs in a specific Ruku (section, 1-556). The returned list is shared/cached internally —
    /// callers that hand it back to public API consumers must copy it first.
    /// </summary>
    internal static List<Ayah> GetAyahsByRuku(int ruku, ScriptType scriptType)
    {
        var store = GetStore(scriptType);
        return store.ByRuku.TryGetValue(ruku, out var ayahs) ? ayahs : new List<Ayah>();
    }

    /// <summary>
    /// Gets an Ayah by its position in the whole Quran (1-6236), or null when out of range.
    /// </summary>
    internal static Ayah? GetAyahByGlobalNumber(int globalNumber, ScriptType scriptType)
    {
        var all = GetStore(scriptType).All;
        int index = globalNumber - 1;
        return (uint)index < (uint)all.Count ? all[index] : null;
    }

    /// <summary>
    /// Checks whether Quran text data is loaded and available.
    /// </summary>
    internal static bool IsDataAvailable(ScriptType scriptType)
    {
        return GetStore(scriptType).BySurah.Count > 0;
    }

    /// <summary>
    /// Finds an Ayah by number within a Surah's Ayah list. Ayahs are loaded in sequential order
    /// (1..N) within a Surah, so this is normally an O(1) direct index hit; it only falls back to
    /// a linear scan if that ordering assumption is ever violated by the source data.
    /// </summary>
    private static Ayah? FindByAyahNumber(List<Ayah> ayahs, int ayahNumber)
    {
        int index = ayahNumber - 1;
        if ((uint)index < (uint)ayahs.Count && ayahs[index].AyahNumber == ayahNumber)
            return ayahs[index];

        return ayahs.Find(a => a.AyahNumber == ayahNumber);
    }

    private static QuranTextStore LoadAyahs(string resourceName)
    {
        try
        {
            var entries = ResourceLoader.Read(typeof(QuranTextProvider).Assembly, resourceName, QuranJsonContext.Default.ListAyahEntry);
            if (entries == null)
                return QuranTextStore.Empty;

            var bySurah = new Dictionary<int, List<Ayah>>();

            foreach (var entry in entries)
            {
                var ayah = new Ayah(
                    entry.Surah,
                    entry.Ayah,
                    entry.Text ?? string.Empty,
                    entry.Juz,
                    entry.Page,
                    entry.HizbQuarter,
                    entry.Ruku,
                    entry.Manzil);

                if (!bySurah.TryGetValue(entry.Surah, out var surahAyahs))
                {
                    surahAyahs = new List<Ayah>();
                    bySurah[entry.Surah] = surahAyahs;
                }

                surahAyahs.Add(ayah);
            }

            // Mark sajda ayahs
            foreach (var sajda in SajdaMetadata.AllSajdas)
            {
                if (bySurah.TryGetValue(sajda.SurahNumber, out var surahAyahs))
                {
                    var sajdaAyah = FindByAyahNumber(surahAyahs, sajda.AyahNumber);
                    if (sajdaAyah != null)
                        sajdaAyah.HasSajda = true;
                }
            }

            // Flatten in Surah order (1..TotalSurahs) to match the natural Mushaf order, and build
            // the Page / Hizb-quarter indexes once so those lookups are O(1) instead of a full scan.
            var all = new List<Ayah>();
            for (int i = 1; i <= SurahMetadata.TotalSurahs; i++)
            {
                if (bySurah.TryGetValue(i, out var surahAyahs))
                    all.AddRange(surahAyahs);
            }

            for (int i = 0; i < all.Count; i++)
                all[i].GlobalNumber = i + 1;

            var byPage = BuildIndex(all, a => a.Page);
            var byHizbQuarter = BuildIndex(all, a => a.HizbQuarter);
            var byRuku = BuildIndex(all, a => a.Ruku);

            return new QuranTextStore(bySurah, all, byPage, byHizbQuarter, byRuku);
        }
        catch
        {
            // If data files are not present, return empty - allows metadata-only usage
            return QuranTextStore.Empty;
        }
    }

    private static Dictionary<int, List<Ayah>> BuildIndex(List<Ayah> ayahs, Func<Ayah, int> keySelector)
    {
        var index = new Dictionary<int, List<Ayah>>();

        foreach (var ayah in ayahs)
        {
            var key = keySelector(ayah);
            if (!index.TryGetValue(key, out var list))
            {
                list = new List<Ayah>();
                index[key] = list;
            }

            list.Add(ayah);
        }

        return index;
    }

    /// <summary>
    /// Internal DTO for JSON deserialization.
    /// </summary>
    internal sealed class AyahEntry
    {
        public int Surah { get; set; }
        public int Ayah { get; set; }
        public string? Text { get; set; }
        public int Juz { get; set; }
        public int Page { get; set; }
        public int HizbQuarter { get; set; }
        public int Ruku { get; set; }
        public int Manzil { get; set; }
    }

    /// <summary>
    /// Holds all the indexes built once from a loaded Quran text resource.
    /// </summary>
    private sealed class QuranTextStore
    {
        internal static readonly QuranTextStore Empty = new(new(), new(), new(), new(), new());

        internal QuranTextStore(
            Dictionary<int, List<Ayah>> bySurah,
            List<Ayah> all,
            Dictionary<int, List<Ayah>> byPage,
            Dictionary<int, List<Ayah>> byHizbQuarter,
            Dictionary<int, List<Ayah>> byRuku)
        {
            BySurah = bySurah;
            All = all;
            ByPage = byPage;
            ByHizbQuarter = byHizbQuarter;
            ByRuku = byRuku;
        }

        internal Dictionary<int, List<Ayah>> BySurah { get; }
        internal List<Ayah> All { get; }
        internal Dictionary<int, List<Ayah>> ByPage { get; }
        internal Dictionary<int, List<Ayah>> ByHizbQuarter { get; }
        internal Dictionary<int, List<Ayah>> ByRuku { get; }
    }
}
