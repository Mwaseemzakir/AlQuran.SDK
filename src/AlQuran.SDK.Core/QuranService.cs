using AlQuran.SDK.Enums;
using AlQuran.SDK.Models;

namespace AlQuran.SDK;

/// <summary>
/// The default <see cref="IQuranService"/> implementation. It holds no state and forwards every call to
/// <see cref="Quran"/>, so a single shared instance is safe to use from any thread.
/// </summary>
public sealed class QuranService : IQuranService
{
    /// <summary>
    /// A shared instance, for code that does not use dependency injection.
    /// </summary>
    public static QuranService Instance { get; } = new();

    /// <inheritdoc/>
    public List<ReciterInfo> GetReciters() => Quran.GetReciters();

    /// <inheritdoc/>
    public ReciterInfo GetReciter(Reciter reciter) => Quran.GetReciter(reciter);

    /// <inheritdoc/>
    public string GetAudioUrl(int surahNumber, int ayahNumber, Reciter reciter = Reciter.Alafasy) => Quran.GetAudioUrl(surahNumber, ayahNumber, reciter);

    /// <inheritdoc/>
    public string GetAudioUrl(string verseReference, Reciter reciter = Reciter.Alafasy) => Quran.GetAudioUrl(verseReference, reciter);

    /// <inheritdoc/>
    public List<string> GetAudioUrls(int surahNumber, Reciter reciter = Reciter.Alafasy) => Quran.GetAudioUrls(surahNumber, reciter);

    /// <inheritdoc/>
    public string GetSurahAudioUrl(int surahNumber, Reciter reciter = Reciter.Alafasy) => Quran.GetSurahAudioUrl(surahNumber, reciter);

    /// <inheritdoc/>
    public AyahWithTranslations GetAyahWithTranslations(int surahNumber, int ayahNumber, params TranslationEdition[] editions) => Quran.GetAyahWithTranslations(surahNumber, ayahNumber, editions);

    /// <inheritdoc/>
    public AyahWithTranslations GetAyahWithTranslations(int surahNumber, int ayahNumber, ScriptType scriptType, params TranslationEdition[] editions) => Quran.GetAyahWithTranslations(surahNumber, ayahNumber, scriptType, editions);

    /// <inheritdoc/>
    public List<AyahWithTranslations> GetAyahsWithTranslations(int surahNumber, params TranslationEdition[] editions) => Quran.GetAyahsWithTranslations(surahNumber, editions);

    /// <inheritdoc/>
    public List<AyahWithTranslations> GetAyahsWithTranslations(int surahNumber, ScriptType scriptType, params TranslationEdition[] editions) => Quran.GetAyahsWithTranslations(surahNumber, scriptType, editions);

    /// <inheritdoc/>
    public List<AyahWithTranslations> GetAyahRangeWithTranslations(string verseReference, params TranslationEdition[] editions) => Quran.GetAyahRangeWithTranslations(verseReference, editions);

    /// <inheritdoc/>
    public List<Ayah> GetAyahsByPage(int page, ScriptType scriptType = ScriptType.Uthmani) => Quran.GetAyahsByPage(page, scriptType);

    /// <inheritdoc/>
    public int GetPageNumber(int surahNumber, int ayahNumber, ScriptType scriptType = ScriptType.Uthmani) => Quran.GetPageNumber(surahNumber, ayahNumber, scriptType);

    /// <inheritdoc/>
    public List<Ayah> GetAyahsByHizbQuarter(int hizbQuarter, ScriptType scriptType = ScriptType.Uthmani) => Quran.GetAyahsByHizbQuarter(hizbQuarter, scriptType);

    /// <inheritdoc/>
    public int GetHizbQuarter(int surahNumber, int ayahNumber, ScriptType scriptType = ScriptType.Uthmani) => Quran.GetHizbQuarter(surahNumber, ayahNumber, scriptType);

    /// <inheritdoc/>
    public Manzil GetManzil(int number) => Quran.GetManzil(number);

    /// <inheritdoc/>
    public Manzil? GetManzilOrDefault(int number) => Quran.GetManzilOrDefault(number);

    /// <inheritdoc/>
    public List<Manzil> GetAllManzils() => Quran.GetAllManzils();

    /// <inheritdoc/>
    public int GetManzilNumber(int surahNumber, int ayahNumber) => Quran.GetManzilNumber(surahNumber, ayahNumber);

    /// <inheritdoc/>
    public List<Ayah> GetAyahsByManzil(int manzilNumber, ScriptType scriptType = ScriptType.Uthmani) => Quran.GetAyahsByManzil(manzilNumber, scriptType);

    /// <inheritdoc/>
    public bool IsValidManzil(int number) => Quran.IsValidManzil(number);

    /// <inheritdoc/>
    public List<ReadingPlanDay> GetReadingPlan(int days) => Quran.GetReadingPlan(days);

    /// <inheritdoc/>
    public List<Ayah> GetReadingPlanAyahs(ReadingPlanDay day, ScriptType scriptType = ScriptType.Uthmani) => Quran.GetReadingPlanAyahs(day, scriptType);

    /// <inheritdoc/>
    public List<VerseReference> GetRabbanaDuas() => Quran.GetRabbanaDuas();

    /// <inheritdoc/>
    public Ruku GetRuku(int number) => Quran.GetRuku(number);

    /// <inheritdoc/>
    public List<Ruku> GetAllRukus() => Quran.GetAllRukus();

    /// <inheritdoc/>
    public List<Ruku> GetRukusBySurah(int surahNumber) => Quran.GetRukusBySurah(surahNumber);

    /// <inheritdoc/>
    public int GetRukuNumber(int surahNumber, int ayahNumber) => Quran.GetRukuNumber(surahNumber, ayahNumber);

    /// <inheritdoc/>
    public List<Ayah> GetAyahsByRuku(int rukuNumber, ScriptType scriptType = ScriptType.Uthmani) => Quran.GetAyahsByRuku(rukuNumber, scriptType);

    /// <inheritdoc/>
    public bool IsValidRuku(int number) => Quran.IsValidRuku(number);

    /// <inheritdoc/>
    public int GetGlobalAyahNumber(int surahNumber, int ayahNumber) => Quran.GetGlobalAyahNumber(surahNumber, ayahNumber);

    /// <inheritdoc/>
    public Ayah GetAyahByGlobalNumber(int globalNumber, ScriptType scriptType = ScriptType.Uthmani) => Quran.GetAyahByGlobalNumber(globalNumber, scriptType);

    /// <inheritdoc/>
    public TranslatedAyah GetTranslation(int surahNumber, int ayahNumber, TranslationEdition edition) => Quran.GetTranslation(surahNumber, ayahNumber, edition);

    /// <inheritdoc/>
    public TranslatedAyah GetTranslation(SurahName surahName, int ayahNumber, TranslationEdition edition) => Quran.GetTranslation(surahName, ayahNumber, edition);

    /// <inheritdoc/>
    public List<TranslatedAyah> GetTranslations(int surahNumber, TranslationEdition edition) => Quran.GetTranslations(surahNumber, edition);

    /// <inheritdoc/>
    public List<TranslatedAyah> GetTranslations(SurahName surahName, TranslationEdition edition) => Quran.GetTranslations(surahName, edition);

    /// <inheritdoc/>
    public List<TranslatedAyah> GetTranslations(int surahNumber, int startAyah, int endAyah, TranslationEdition edition) => Quran.GetTranslations(surahNumber, startAyah, endAyah, edition);

    /// <inheritdoc/>
    public List<TranslationInfo> GetAvailableTranslations() => Quran.GetAvailableTranslations();

    /// <inheritdoc/>
    public List<TranslationInfo> GetAvailableTranslations(string language) => Quran.GetAvailableTranslations(language);

    /// <inheritdoc/>
    public List<TranslationInfo> GetInstalledTranslations() => Quran.GetInstalledTranslations();

    /// <inheritdoc/>
    public TranslationInfo? FindTranslation(string query) => Quran.FindTranslation(query);

    /// <inheritdoc/>
    public List<string> GetTranslationLanguages() => Quran.GetTranslationLanguages();

    /// <inheritdoc/>
    public TranslationInfo GetTranslationInfo(TranslationEdition edition) => Quran.GetTranslationInfo(edition);

    /// <inheritdoc/>
    public bool IsTranslationAvailable(TranslationEdition edition) => Quran.IsTranslationAvailable(edition);

    /// <inheritdoc/>
    public List<TranslationSearchResult> SearchTranslation(string searchTerm, TranslationEdition edition) => Quran.SearchTranslation(searchTerm, edition);

    /// <inheritdoc/>
    public List<TranslationSearchResult> SearchTranslation(string searchTerm, int surahNumber, TranslationEdition edition) => Quran.SearchTranslation(searchTerm, surahNumber, edition);

    /// <inheritdoc/>
    public List<TranslationSearchResult> SearchTranslation(string searchTerm, SurahName surahName, TranslationEdition edition) => Quran.SearchTranslation(searchTerm, surahName, edition);

    /// <inheritdoc/>
    public List<TranslationSearchResult> SearchTranslations(string searchTerm, params TranslationEdition[] editions) => Quran.SearchTranslations(searchTerm, editions);

    /// <inheritdoc/>
    public List<TranslationSearchResult> SearchAllTranslations(string searchTerm) => Quran.SearchAllTranslations(searchTerm);

    /// <inheritdoc/>
    public PagedResult<TranslationSearchResult> SearchTranslationPaged(string searchTerm, TranslationEdition edition, int pageNumber, int pageSize = 20) => Quran.SearchTranslationPaged(searchTerm, edition, pageNumber, pageSize);

    /// <inheritdoc/>
    public VerseReference ParseVerseReference(string reference) => Quran.ParseVerseReference(reference);

    /// <inheritdoc/>
    public Ayah GetAyah(string verseReference, ScriptType scriptType = ScriptType.Uthmani) => Quran.GetAyah(verseReference, scriptType);

    /// <inheritdoc/>
    public List<Ayah> GetAyahRange(string verseReference, ScriptType scriptType = ScriptType.Uthmani) => Quran.GetAyahRange(verseReference, scriptType);

    /// <inheritdoc/>
    public Ayah GetRandomAyah(ScriptType scriptType = ScriptType.Uthmani) => Quran.GetRandomAyah(scriptType);

    /// <inheritdoc/>
    public Ayah GetRandomAyah(int surahNumber, ScriptType scriptType = ScriptType.Uthmani) => Quran.GetRandomAyah(surahNumber, scriptType);

    /// <inheritdoc/>
    public Ayah GetAyahOfTheDay(ScriptType scriptType = ScriptType.Uthmani) => Quran.GetAyahOfTheDay(scriptType);

    /// <inheritdoc/>
    public Ayah GetAyahOfTheDay(DateTime date, ScriptType scriptType = ScriptType.Uthmani) => Quran.GetAyahOfTheDay(date, scriptType);

    /// <inheritdoc/>
    public List<MuqattaatSurah> GetMuqattaat() => Quran.GetMuqattaat();

    /// <inheritdoc/>
    public bool HasMuqattaat(int surahNumber) => Quran.HasMuqattaat(surahNumber);

    /// <inheritdoc/>
    public MuqattaatSurah? GetMuqattaatForSurah(int surahNumber) => Quran.GetMuqattaatForSurah(surahNumber);

    /// <inheritdoc/>
    public int GetWordCount(int surahNumber, ScriptType scriptType = ScriptType.Uthmani) => Quran.GetWordCount(surahNumber, scriptType);

    /// <inheritdoc/>
    public int GetWordCount(SurahName surahName, ScriptType scriptType = ScriptType.Uthmani) => Quran.GetWordCount(surahName, scriptType);

    /// <inheritdoc/>
    public int GetLetterCount(int surahNumber, ScriptType scriptType = ScriptType.Uthmani) => Quran.GetLetterCount(surahNumber, scriptType);

    /// <inheritdoc/>
    public int GetTotalWordCount(ScriptType scriptType = ScriptType.Uthmani) => Quran.GetTotalWordCount(scriptType);

    /// <inheritdoc/>
    public int GetTotalLetterCount(ScriptType scriptType = ScriptType.Uthmani) => Quran.GetTotalLetterCount(scriptType);

    /// <inheritdoc/>
    public int GetUniqueWordCount(ScriptType scriptType = ScriptType.Uthmani) => Quran.GetUniqueWordCount(scriptType);

    /// <inheritdoc/>
    public int GetUniqueWordCount(int surahNumber, ScriptType scriptType = ScriptType.Uthmani) => Quran.GetUniqueWordCount(surahNumber, scriptType);

    /// <inheritdoc/>
    public string GetBismillah(ScriptType scriptType = ScriptType.Uthmani) => Quran.GetBismillah(scriptType);

    /// <inheritdoc/>
    public Surah GetSurah(int number) => Quran.GetSurah(number);

    /// <inheritdoc/>
    public Surah GetSurah(SurahName name) => Quran.GetSurah(name);

    /// <inheritdoc/>
    public Surah GetSurah(string englishName) => Quran.GetSurah(englishName);

    /// <inheritdoc/>
    public Surah? GetSurahOrDefault(int number) => Quran.GetSurahOrDefault(number);

    /// <inheritdoc/>
    public Surah? GetSurahOrDefault(string englishName) => Quran.GetSurahOrDefault(englishName);

    /// <inheritdoc/>
    public Surah GetSurahByArabicName(string arabicName) => Quran.GetSurahByArabicName(arabicName);

    /// <inheritdoc/>
    public List<Surah> GetAllSurahs() => Quran.GetAllSurahs();

    /// <inheritdoc/>
    public List<Surah> GetMeccanSurahs() => Quran.GetMeccanSurahs();

    /// <inheritdoc/>
    public List<Surah> GetMedinanSurahs() => Quran.GetMedinanSurahs();

    /// <inheritdoc/>
    public List<Surah> GetSurahsByRevelationOrder() => Quran.GetSurahsByRevelationOrder();

    /// <inheritdoc/>
    public List<Surah> GetSurahsByJuz(int juzNumber) => Quran.GetSurahsByJuz(juzNumber);

    /// <inheritdoc/>
    public bool IsValidSurah(int number) => Quran.IsValidSurah(number);

    /// <inheritdoc/>
    public bool IsValidSurah(string englishName) => Quran.IsValidSurah(englishName);

    /// <inheritdoc/>
    public Ayah GetAyah(int surahNumber, int ayahNumber, ScriptType scriptType = ScriptType.Uthmani) => Quran.GetAyah(surahNumber, ayahNumber, scriptType);

    /// <inheritdoc/>
    public Ayah GetAyah(SurahName surahName, int ayahNumber, ScriptType scriptType = ScriptType.Uthmani) => Quran.GetAyah(surahName, ayahNumber, scriptType);

    /// <inheritdoc/>
    public List<Ayah> GetAyahs(int surahNumber, ScriptType scriptType = ScriptType.Uthmani) => Quran.GetAyahs(surahNumber, scriptType);

    /// <inheritdoc/>
    public List<Ayah> GetAyahs(SurahName surahName, ScriptType scriptType = ScriptType.Uthmani) => Quran.GetAyahs(surahName, scriptType);

    /// <inheritdoc/>
    public List<Ayah> GetAyahs(int surahNumber, int startAyah, int endAyah, ScriptType scriptType = ScriptType.Uthmani) => Quran.GetAyahs(surahNumber, startAyah, endAyah, scriptType);

    /// <inheritdoc/>
    public bool IsTextDataAvailable(ScriptType scriptType = ScriptType.Uthmani) => Quran.IsTextDataAvailable(scriptType);

    /// <inheritdoc/>
    public Juz GetJuz(int number) => Quran.GetJuz(number);

    /// <inheritdoc/>
    public Juz? GetJuzOrDefault(int number) => Quran.GetJuzOrDefault(number);

    /// <inheritdoc/>
    public List<Juz> GetAllJuz() => Quran.GetAllJuz();

    /// <inheritdoc/>
    public int GetJuzNumber(int surahNumber, int ayahNumber) => Quran.GetJuzNumber(surahNumber, ayahNumber);

    /// <inheritdoc/>
    public bool IsValidJuz(int number) => Quran.IsValidJuz(number);

    /// <inheritdoc/>
    public List<SajdaVerse> GetAllSajdas() => Quran.GetAllSajdas();

    /// <inheritdoc/>
    public List<SajdaVerse> GetObligatorySajdas() => Quran.GetObligatorySajdas();

    /// <inheritdoc/>
    public List<SajdaVerse> GetRecommendedSajdas() => Quran.GetRecommendedSajdas();

    /// <inheritdoc/>
    public bool IsSajdaAyah(int surahNumber, int ayahNumber) => Quran.IsSajdaAyah(surahNumber, ayahNumber);

    /// <inheritdoc/>
    public SajdaVerse? GetSajda(int surahNumber, int ayahNumber) => Quran.GetSajda(surahNumber, ayahNumber);

    /// <inheritdoc/>
    public List<SearchResult> Search(string searchTerm, ScriptType scriptType = ScriptType.Uthmani) => Quran.Search(searchTerm, scriptType);

    /// <inheritdoc/>
    public List<SearchResult> Search(string searchTerm, int surahNumber, ScriptType scriptType = ScriptType.Uthmani) => Quran.Search(searchTerm, surahNumber, scriptType);

    /// <inheritdoc/>
    public List<SearchResult> Search(string searchTerm, SurahName surahName, ScriptType scriptType = ScriptType.Uthmani) => Quran.Search(searchTerm, surahName, scriptType);

    /// <inheritdoc/>
    public PagedResult<SearchResult> SearchPaged(string searchTerm, int pageNumber, int pageSize = 20, ScriptType scriptType = ScriptType.Uthmani) => Quran.SearchPaged(searchTerm, pageNumber, pageSize, scriptType);

    /// <inheritdoc/>
    public List<(int Number, string EnglishName, string ArabicName)> GetSurahNames(int start = 1, int end = 114) => Quran.GetSurahNames(start, end);

    /// <inheritdoc/>
    public int GetAyahCount(int surahNumber) => Quran.GetAyahCount(surahNumber);

    /// <inheritdoc/>
    public int GetAyahCount(SurahName surahName) => Quran.GetAyahCount(surahName);
}
