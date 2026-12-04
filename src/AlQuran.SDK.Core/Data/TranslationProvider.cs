using System.Collections.Concurrent;
using AlQuran.SDK.Enums;
using AlQuran.SDK.Models;

namespace AlQuran.SDK.Data;

/// <summary>
/// Provides lazy-loaded translation text from the AlQuran.SDK.Translations.* packages.
/// Thread-safe with per-edition caching.
/// </summary>
internal static class TranslationProvider
{
    private static readonly ConcurrentDictionary<TranslationEdition, Lazy<Dictionary<int, List<TranslatedAyah>>>> Cache = new();

    /// <summary>
    /// Gets all translated Ayahs for a specific Surah and edition. The returned list is
    /// shared/cached internally — callers that hand it back to public API consumers must copy it first.
    /// </summary>
    internal static List<TranslatedAyah> GetAyahsForSurah(int surahNumber, TranslationEdition edition)
    {
        var store = GetStore(edition);
        return store.TryGetValue(surahNumber, out var ayahs) ? ayahs : new List<TranslatedAyah>();
    }

    /// <summary>
    /// Gets a specific translated Ayah.
    /// </summary>
    internal static TranslatedAyah? GetAyah(int surahNumber, int ayahNumber, TranslationEdition edition)
    {
        var ayahs = GetAyahsForSurah(surahNumber, edition);
        if (ayahs.Count == 0)
            return null;

        // Ayahs are loaded in sequential order (1..N) within a Surah, so this is normally an O(1)
        // direct index hit; it only falls back to a linear scan if that assumption is ever violated.
        int index = ayahNumber - 1;
        if ((uint)index < (uint)ayahs.Count && ayahs[index].AyahNumber == ayahNumber)
            return ayahs[index];

        return ayahs.Find(a => a.AyahNumber == ayahNumber);
    }

    /// <summary>
    /// Gets all translated Ayahs across the entire Quran for a specific edition.
    /// </summary>
    internal static List<TranslatedAyah> GetAllAyahs(TranslationEdition edition)
    {
        var store = GetStore(edition);
        var all = new List<TranslatedAyah>();
        for (int i = 1; i <= SurahMetadata.TotalSurahs; i++)
        {
            if (store.TryGetValue(i, out var ayahs))
                all.AddRange(ayahs);
        }
        return all;
    }

    /// <summary>
    /// Checks whether translation data is loaded and available for the specified edition.
    /// </summary>
    internal static bool IsAvailable(TranslationEdition edition)
    {
        return GetStore(edition).Count > 0;
    }

    /// <summary>
    /// Checks whether an edition's package and resource are present, without loading the text.
    /// </summary>
    internal static bool IsInstalled(TranslationEdition edition)
    {
        var info = TranslationCatalog.GetInfo(edition);
        if (info == null)
            return false;

        var assembly = ResourceLoader.FindAssembly(info.PackageId);
        return assembly?.GetManifestResourceInfo($"{info.ResourceName}.json.gz") != null;
    }

    private static Dictionary<int, List<TranslatedAyah>> GetStore(TranslationEdition edition)
    {
        var lazy = Cache.GetOrAdd(edition, e =>
            new Lazy<Dictionary<int, List<TranslatedAyah>>>(() => Load(e), true));
        return lazy.Value;
    }

    private static Dictionary<int, List<TranslatedAyah>> Load(TranslationEdition edition)
    {
        var result = new Dictionary<int, List<TranslatedAyah>>();

        try
        {
            var info = TranslationCatalog.GetInfo(edition);
            if (info == null) return result;

            // Each language lives in its own resource-only package (AlQuran.SDK.Translations.<Language>).
            var assembly = ResourceLoader.FindAssembly(info.PackageId);
            if (assembly == null) return result;

            var entries = ResourceLoader.Read(assembly, $"{info.ResourceName}.json.gz", QuranJsonContext.Default.ListTranslationEntry);
            if (entries == null) return result;

            foreach (var entry in entries)
            {
                if (!result.TryGetValue(entry.Surah, out var surahAyahs))
                {
                    surahAyahs = new List<TranslatedAyah>();
                    result[entry.Surah] = surahAyahs;
                }

                surahAyahs.Add(new TranslatedAyah(entry.Surah, entry.Ayah, entry.Text ?? string.Empty, edition));
            }
        }
        catch
        {
            // If translation data is not available, return empty — allows graceful degradation
        }

        return result;
    }

    /// <summary>
    /// Internal DTO for JSON deserialization of translation files.
    /// </summary>
    internal sealed class TranslationEntry
    {
        public int Surah { get; set; }
        public int Ayah { get; set; }
        public string? Text { get; set; }
    }
}
