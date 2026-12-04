using AlQuran.SDK.Enums;
using AlQuran.SDK.Models;

namespace AlQuran.SDK;

/// <summary>
/// An injectable, mockable view of the static <see cref="Quran"/> API. Every member forwards to the
/// <see cref="Quran"/> method of the same name. Register it with <c>services.AddAlQuran()</c> from the
/// AlQuran.SDK.Extensions.DependencyInjection package, or create a <see cref="QuranService"/> directly.
/// </summary>
public interface IQuranService
{
    /// <inheritdoc cref="Quran.GetReciters()"/>
    List<ReciterInfo> GetReciters();

    /// <inheritdoc cref="Quran.GetReciter(Reciter)"/>
    ReciterInfo GetReciter(Reciter reciter);

    /// <inheritdoc cref="Quran.GetAudioUrl(int, int, Reciter)"/>
    string GetAudioUrl(int surahNumber, int ayahNumber, Reciter reciter = Reciter.Alafasy);

    /// <inheritdoc cref="Quran.GetAudioUrl(string, Reciter)"/>
    string GetAudioUrl(string verseReference, Reciter reciter = Reciter.Alafasy);

    /// <inheritdoc cref="Quran.GetAudioUrls(int, Reciter)"/>
    List<string> GetAudioUrls(int surahNumber, Reciter reciter = Reciter.Alafasy);

    /// <inheritdoc cref="Quran.GetSurahAudioUrl(int, Reciter)"/>
    string GetSurahAudioUrl(int surahNumber, Reciter reciter = Reciter.Alafasy);

    /// <inheritdoc cref="Quran.GetAyahWithTranslations(int, int, TranslationEdition[])"/>
    AyahWithTranslations GetAyahWithTranslations(int surahNumber, int ayahNumber, params TranslationEdition[] editions);

    /// <inheritdoc cref="Quran.GetAyahWithTranslations(int, int, ScriptType, TranslationEdition[])"/>
    AyahWithTranslations GetAyahWithTranslations(int surahNumber, int ayahNumber, ScriptType scriptType, params TranslationEdition[] editions);

    /// <inheritdoc cref="Quran.GetAyahsWithTranslations(int, TranslationEdition[])"/>
    List<AyahWithTranslations> GetAyahsWithTranslations(int surahNumber, params TranslationEdition[] editions);

    /// <inheritdoc cref="Quran.GetAyahsWithTranslations(int, ScriptType, TranslationEdition[])"/>
    List<AyahWithTranslations> GetAyahsWithTranslations(int surahNumber, ScriptType scriptType, params TranslationEdition[] editions);

    /// <inheritdoc cref="Quran.GetAyahRangeWithTranslations(string, TranslationEdition[])"/>
    List<AyahWithTranslations> GetAyahRangeWithTranslations(string verseReference, params TranslationEdition[] editions);

    /// <inheritdoc cref="Quran.GetAyahsByPage(int, ScriptType)"/>
    List<Ayah> GetAyahsByPage(int page, ScriptType scriptType = ScriptType.Uthmani);

    /// <inheritdoc cref="Quran.GetPageNumber(int, int, ScriptType)"/>
    int GetPageNumber(int surahNumber, int ayahNumber, ScriptType scriptType = ScriptType.Uthmani);

    /// <inheritdoc cref="Quran.GetAyahsByHizbQuarter(int, ScriptType)"/>
    List<Ayah> GetAyahsByHizbQuarter(int hizbQuarter, ScriptType scriptType = ScriptType.Uthmani);

    /// <inheritdoc cref="Quran.GetHizbQuarter(int, int, ScriptType)"/>
    int GetHizbQuarter(int surahNumber, int ayahNumber, ScriptType scriptType = ScriptType.Uthmani);

    /// <inheritdoc cref="Quran.GetManzil(int)"/>
    Manzil GetManzil(int number);

    /// <inheritdoc cref="Quran.GetManzilOrDefault(int)"/>
    Manzil? GetManzilOrDefault(int number);

    /// <inheritdoc cref="Quran.GetAllManzils()"/>
    List<Manzil> GetAllManzils();

    /// <inheritdoc cref="Quran.GetManzilNumber(int, int)"/>
    int GetManzilNumber(int surahNumber, int ayahNumber);

    /// <inheritdoc cref="Quran.GetAyahsByManzil(int, ScriptType)"/>
    List<Ayah> GetAyahsByManzil(int manzilNumber, ScriptType scriptType = ScriptType.Uthmani);

    /// <inheritdoc cref="Quran.IsValidManzil(int)"/>
    bool IsValidManzil(int number);

    /// <inheritdoc cref="Quran.GetReadingPlan(int)"/>
    List<ReadingPlanDay> GetReadingPlan(int days);

    /// <inheritdoc cref="Quran.GetReadingPlanAyahs(ReadingPlanDay, ScriptType)"/>
    List<Ayah> GetReadingPlanAyahs(ReadingPlanDay day, ScriptType scriptType = ScriptType.Uthmani);

    /// <inheritdoc cref="Quran.GetRabbanaDuas()"/>
    List<VerseReference> GetRabbanaDuas();

    /// <inheritdoc cref="Quran.GetRuku(int)"/>
    Ruku GetRuku(int number);

    /// <inheritdoc cref="Quran.GetAllRukus()"/>
    List<Ruku> GetAllRukus();

    /// <inheritdoc cref="Quran.GetRukusBySurah(int)"/>
    List<Ruku> GetRukusBySurah(int surahNumber);

    /// <inheritdoc cref="Quran.GetRukuNumber(int, int)"/>
    int GetRukuNumber(int surahNumber, int ayahNumber);

    /// <inheritdoc cref="Quran.GetAyahsByRuku(int, ScriptType)"/>
    List<Ayah> GetAyahsByRuku(int rukuNumber, ScriptType scriptType = ScriptType.Uthmani);

    /// <inheritdoc cref="Quran.IsValidRuku(int)"/>
    bool IsValidRuku(int number);

    /// <inheritdoc cref="Quran.GetGlobalAyahNumber(int, int)"/>
    int GetGlobalAyahNumber(int surahNumber, int ayahNumber);

    /// <inheritdoc cref="Quran.GetAyahByGlobalNumber(int, ScriptType)"/>
    Ayah GetAyahByGlobalNumber(int globalNumber, ScriptType scriptType = ScriptType.Uthmani);

    /// <inheritdoc cref="Quran.GetTranslation(int, int, TranslationEdition)"/>
    TranslatedAyah GetTranslation(int surahNumber, int ayahNumber, TranslationEdition edition);

    /// <inheritdoc cref="Quran.GetTranslation(SurahName, int, TranslationEdition)"/>
    TranslatedAyah GetTranslation(SurahName surahName, int ayahNumber, TranslationEdition edition);

    /// <inheritdoc cref="Quran.GetTranslations(int, TranslationEdition)"/>
    List<TranslatedAyah> GetTranslations(int surahNumber, TranslationEdition edition);

    /// <inheritdoc cref="Quran.GetTranslations(SurahName, TranslationEdition)"/>
    List<TranslatedAyah> GetTranslations(SurahName surahName, TranslationEdition edition);

    /// <inheritdoc cref="Quran.GetTranslations(int, int, int, TranslationEdition)"/>
    List<TranslatedAyah> GetTranslations(int surahNumber, int startAyah, int endAyah, TranslationEdition edition);

    /// <inheritdoc cref="Quran.GetAvailableTranslations()"/>
    List<TranslationInfo> GetAvailableTranslations();

    /// <inheritdoc cref="Quran.GetAvailableTranslations(string)"/>
    List<TranslationInfo> GetAvailableTranslations(string language);

    /// <inheritdoc cref="Quran.GetInstalledTranslations()"/>
    List<TranslationInfo> GetInstalledTranslations();

    /// <inheritdoc cref="Quran.FindTranslation(string)"/>
    TranslationInfo? FindTranslation(string query);

    /// <inheritdoc cref="Quran.GetTranslationLanguages()"/>
    List<string> GetTranslationLanguages();

    /// <inheritdoc cref="Quran.GetTranslationInfo(TranslationEdition)"/>
    TranslationInfo GetTranslationInfo(TranslationEdition edition);

    /// <inheritdoc cref="Quran.IsTranslationAvailable(TranslationEdition)"/>
    bool IsTranslationAvailable(TranslationEdition edition);

    /// <inheritdoc cref="Quran.SearchTranslation(string, TranslationEdition)"/>
    List<TranslationSearchResult> SearchTranslation(string searchTerm, TranslationEdition edition);

    /// <inheritdoc cref="Quran.SearchTranslation(string, int, TranslationEdition)"/>
    List<TranslationSearchResult> SearchTranslation(string searchTerm, int surahNumber, TranslationEdition edition);

    /// <inheritdoc cref="Quran.SearchTranslation(string, SurahName, TranslationEdition)"/>
    List<TranslationSearchResult> SearchTranslation(string searchTerm, SurahName surahName, TranslationEdition edition);

    /// <inheritdoc cref="Quran.SearchTranslations(string, TranslationEdition[])"/>
    List<TranslationSearchResult> SearchTranslations(string searchTerm, params TranslationEdition[] editions);

    /// <inheritdoc cref="Quran.SearchAllTranslations(string)"/>
    List<TranslationSearchResult> SearchAllTranslations(string searchTerm);

    /// <inheritdoc cref="Quran.SearchTranslationPaged(string, TranslationEdition, int, int)"/>
    PagedResult<TranslationSearchResult> SearchTranslationPaged(string searchTerm, TranslationEdition edition, int pageNumber, int pageSize = 20);

    /// <inheritdoc cref="Quran.ParseVerseReference(string)"/>
    VerseReference ParseVerseReference(string reference);

    /// <inheritdoc cref="Quran.GetAyah(string, ScriptType)"/>
    Ayah GetAyah(string verseReference, ScriptType scriptType = ScriptType.Uthmani);

    /// <inheritdoc cref="Quran.GetAyahRange(string, ScriptType)"/>
    List<Ayah> GetAyahRange(string verseReference, ScriptType scriptType = ScriptType.Uthmani);

    /// <inheritdoc cref="Quran.GetRandomAyah(ScriptType)"/>
    Ayah GetRandomAyah(ScriptType scriptType = ScriptType.Uthmani);

    /// <inheritdoc cref="Quran.GetRandomAyah(int, ScriptType)"/>
    Ayah GetRandomAyah(int surahNumber, ScriptType scriptType = ScriptType.Uthmani);

    /// <inheritdoc cref="Quran.GetAyahOfTheDay(ScriptType)"/>
    Ayah GetAyahOfTheDay(ScriptType scriptType = ScriptType.Uthmani);

    /// <inheritdoc cref="Quran.GetAyahOfTheDay(DateTime, ScriptType)"/>
    Ayah GetAyahOfTheDay(DateTime date, ScriptType scriptType = ScriptType.Uthmani);

    /// <inheritdoc cref="Quran.GetMuqattaat()"/>
    List<MuqattaatSurah> GetMuqattaat();

    /// <inheritdoc cref="Quran.HasMuqattaat(int)"/>
    bool HasMuqattaat(int surahNumber);

    /// <inheritdoc cref="Quran.GetMuqattaatForSurah(int)"/>
    MuqattaatSurah? GetMuqattaatForSurah(int surahNumber);

    /// <inheritdoc cref="Quran.GetWordCount(int, ScriptType)"/>
    int GetWordCount(int surahNumber, ScriptType scriptType = ScriptType.Uthmani);

    /// <inheritdoc cref="Quran.GetWordCount(SurahName, ScriptType)"/>
    int GetWordCount(SurahName surahName, ScriptType scriptType = ScriptType.Uthmani);

    /// <inheritdoc cref="Quran.GetLetterCount(int, ScriptType)"/>
    int GetLetterCount(int surahNumber, ScriptType scriptType = ScriptType.Uthmani);

    /// <inheritdoc cref="Quran.GetTotalWordCount(ScriptType)"/>
    int GetTotalWordCount(ScriptType scriptType = ScriptType.Uthmani);

    /// <inheritdoc cref="Quran.GetTotalLetterCount(ScriptType)"/>
    int GetTotalLetterCount(ScriptType scriptType = ScriptType.Uthmani);

    /// <inheritdoc cref="Quran.GetUniqueWordCount(ScriptType)"/>
    int GetUniqueWordCount(ScriptType scriptType = ScriptType.Uthmani);

    /// <inheritdoc cref="Quran.GetUniqueWordCount(int, ScriptType)"/>
    int GetUniqueWordCount(int surahNumber, ScriptType scriptType = ScriptType.Uthmani);

    /// <inheritdoc cref="Quran.GetBismillah(ScriptType)"/>
    string GetBismillah(ScriptType scriptType = ScriptType.Uthmani);

    /// <inheritdoc cref="Quran.GetSurah(int)"/>
    Surah GetSurah(int number);

    /// <inheritdoc cref="Quran.GetSurah(SurahName)"/>
    Surah GetSurah(SurahName name);

    /// <inheritdoc cref="Quran.GetSurah(string)"/>
    Surah GetSurah(string englishName);

    /// <inheritdoc cref="Quran.GetSurahOrDefault(int)"/>
    Surah? GetSurahOrDefault(int number);

    /// <inheritdoc cref="Quran.GetSurahOrDefault(string)"/>
    Surah? GetSurahOrDefault(string englishName);

    /// <inheritdoc cref="Quran.GetSurahByArabicName(string)"/>
    Surah GetSurahByArabicName(string arabicName);

    /// <inheritdoc cref="Quran.GetAllSurahs()"/>
    List<Surah> GetAllSurahs();

    /// <inheritdoc cref="Quran.GetMeccanSurahs()"/>
    List<Surah> GetMeccanSurahs();

    /// <inheritdoc cref="Quran.GetMedinanSurahs()"/>
    List<Surah> GetMedinanSurahs();

    /// <inheritdoc cref="Quran.GetSurahsByRevelationOrder()"/>
    List<Surah> GetSurahsByRevelationOrder();

    /// <inheritdoc cref="Quran.GetSurahsByJuz(int)"/>
    List<Surah> GetSurahsByJuz(int juzNumber);

    /// <inheritdoc cref="Quran.IsValidSurah(int)"/>
    bool IsValidSurah(int number);

    /// <inheritdoc cref="Quran.IsValidSurah(string)"/>
    bool IsValidSurah(string englishName);

    /// <inheritdoc cref="Quran.GetAyah(int, int, ScriptType)"/>
    Ayah GetAyah(int surahNumber, int ayahNumber, ScriptType scriptType = ScriptType.Uthmani);

    /// <inheritdoc cref="Quran.GetAyah(SurahName, int, ScriptType)"/>
    Ayah GetAyah(SurahName surahName, int ayahNumber, ScriptType scriptType = ScriptType.Uthmani);

    /// <inheritdoc cref="Quran.GetAyahs(int, ScriptType)"/>
    List<Ayah> GetAyahs(int surahNumber, ScriptType scriptType = ScriptType.Uthmani);

    /// <inheritdoc cref="Quran.GetAyahs(SurahName, ScriptType)"/>
    List<Ayah> GetAyahs(SurahName surahName, ScriptType scriptType = ScriptType.Uthmani);

    /// <inheritdoc cref="Quran.GetAyahs(int, int, int, ScriptType)"/>
    List<Ayah> GetAyahs(int surahNumber, int startAyah, int endAyah, ScriptType scriptType = ScriptType.Uthmani);

    /// <inheritdoc cref="Quran.IsTextDataAvailable(ScriptType)"/>
    bool IsTextDataAvailable(ScriptType scriptType = ScriptType.Uthmani);

    /// <inheritdoc cref="Quran.GetJuz(int)"/>
    Juz GetJuz(int number);

    /// <inheritdoc cref="Quran.GetJuzOrDefault(int)"/>
    Juz? GetJuzOrDefault(int number);

    /// <inheritdoc cref="Quran.GetAllJuz()"/>
    List<Juz> GetAllJuz();

    /// <inheritdoc cref="Quran.GetJuzNumber(int, int)"/>
    int GetJuzNumber(int surahNumber, int ayahNumber);

    /// <inheritdoc cref="Quran.IsValidJuz(int)"/>
    bool IsValidJuz(int number);

    /// <inheritdoc cref="Quran.GetAllSajdas()"/>
    List<SajdaVerse> GetAllSajdas();

    /// <inheritdoc cref="Quran.GetObligatorySajdas()"/>
    List<SajdaVerse> GetObligatorySajdas();

    /// <inheritdoc cref="Quran.GetRecommendedSajdas()"/>
    List<SajdaVerse> GetRecommendedSajdas();

    /// <inheritdoc cref="Quran.IsSajdaAyah(int, int)"/>
    bool IsSajdaAyah(int surahNumber, int ayahNumber);

    /// <inheritdoc cref="Quran.GetSajda(int, int)"/>
    SajdaVerse? GetSajda(int surahNumber, int ayahNumber);

    /// <inheritdoc cref="Quran.Search(string, ScriptType)"/>
    List<SearchResult> Search(string searchTerm, ScriptType scriptType = ScriptType.Uthmani);

    /// <inheritdoc cref="Quran.Search(string, int, ScriptType)"/>
    List<SearchResult> Search(string searchTerm, int surahNumber, ScriptType scriptType = ScriptType.Uthmani);

    /// <inheritdoc cref="Quran.Search(string, SurahName, ScriptType)"/>
    List<SearchResult> Search(string searchTerm, SurahName surahName, ScriptType scriptType = ScriptType.Uthmani);

    /// <inheritdoc cref="Quran.SearchPaged(string, int, int, ScriptType)"/>
    PagedResult<SearchResult> SearchPaged(string searchTerm, int pageNumber, int pageSize = 20, ScriptType scriptType = ScriptType.Uthmani);

    /// <inheritdoc cref="Quran.GetSurahNames(int, int)"/>
    List<(int Number, string EnglishName, string ArabicName)> GetSurahNames(int start = 1, int end = 114);

    /// <inheritdoc cref="Quran.GetAyahCount(int)"/>
    int GetAyahCount(int surahNumber);

    /// <inheritdoc cref="Quran.GetAyahCount(SurahName)"/>
    int GetAyahCount(SurahName surahName);
}
