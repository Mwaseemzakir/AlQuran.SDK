using AlQuran.SDK.Data;
using AlQuran.SDK.Enums;
using AlQuran.SDK.Exceptions;
using AlQuran.SDK.Models;

namespace AlQuran.SDK;

public static partial class Quran
{
    #region Arabic With Translations

    /// <summary>
    /// Gets an Ayah's Uthmani Arabic text together with translations in one call.
    /// </summary>
    /// <param name="surahNumber">The Surah number (1-114).</param>
    /// <param name="ayahNumber">The Ayah number within the Surah.</param>
    /// <param name="editions">The translation editions to include, in display order.</param>
    /// <returns>The Arabic Ayah with the requested translations.</returns>
    /// <exception cref="SurahNotFoundException">Thrown when the Surah number is invalid.</exception>
    /// <exception cref="AyahNotFoundException">Thrown when the Ayah number is invalid.</exception>
    /// <exception cref="TranslationNotFoundException">Thrown when an edition's package is not installed.</exception>
    public static AyahWithTranslations GetAyahWithTranslations(int surahNumber, int ayahNumber, params TranslationEdition[] editions)
    {
        return GetAyahWithTranslations(surahNumber, ayahNumber, ScriptType.Uthmani, editions);
    }

    /// <summary>
    /// Gets an Ayah's Arabic text in the chosen script together with translations in one call.
    /// </summary>
    /// <param name="surahNumber">The Surah number (1-114).</param>
    /// <param name="ayahNumber">The Ayah number within the Surah.</param>
    /// <param name="scriptType">The Arabic script type.</param>
    /// <param name="editions">The translation editions to include, in display order.</param>
    /// <returns>The Arabic Ayah with the requested translations.</returns>
    /// <exception cref="SurahNotFoundException">Thrown when the Surah number is invalid.</exception>
    /// <exception cref="AyahNotFoundException">Thrown when the Ayah number is invalid.</exception>
    /// <exception cref="TranslationNotFoundException">Thrown when an edition's package is not installed.</exception>
    public static AyahWithTranslations GetAyahWithTranslations(int surahNumber, int ayahNumber, ScriptType scriptType, params TranslationEdition[] editions)
    {
        var arabic = GetAyah(surahNumber, ayahNumber, scriptType);
        var translations = new List<TranslatedAyah>(editions?.Length ?? 0);

        foreach (var edition in editions ?? Array.Empty<TranslationEdition>())
            translations.Add(GetTranslation(surahNumber, ayahNumber, edition));

        return new AyahWithTranslations(arabic, translations);
    }

    /// <summary>
    /// Gets every Ayah of a Surah in Uthmani Arabic together with translations.
    /// </summary>
    /// <param name="surahNumber">The Surah number (1-114).</param>
    /// <param name="editions">The translation editions to include, in display order.</param>
    /// <returns>One entry per Ayah.</returns>
    /// <exception cref="SurahNotFoundException">Thrown when the Surah number is invalid.</exception>
    /// <exception cref="TranslationNotFoundException">Thrown when an edition's package is not installed.</exception>
    public static List<AyahWithTranslations> GetAyahsWithTranslations(int surahNumber, params TranslationEdition[] editions)
    {
        return GetAyahsWithTranslations(surahNumber, ScriptType.Uthmani, editions);
    }

    /// <summary>
    /// Gets every Ayah of a Surah in the chosen script together with translations.
    /// </summary>
    /// <param name="surahNumber">The Surah number (1-114).</param>
    /// <param name="scriptType">The Arabic script type.</param>
    /// <param name="editions">The translation editions to include, in display order.</param>
    /// <returns>One entry per Ayah.</returns>
    /// <exception cref="SurahNotFoundException">Thrown when the Surah number is invalid.</exception>
    /// <exception cref="TranslationNotFoundException">Thrown when an edition's package is not installed.</exception>
    public static List<AyahWithTranslations> GetAyahsWithTranslations(int surahNumber, ScriptType scriptType, params TranslationEdition[] editions)
    {
        var arabic = GetAyahs(surahNumber, scriptType);
        return Combine(arabic, editions);
    }

    /// <summary>
    /// Gets the Ayahs of a verse reference such as "2:255" or "2:1-5" in Uthmani Arabic together with translations.
    /// </summary>
    /// <param name="verseReference">A verse or range reference.</param>
    /// <param name="editions">The translation editions to include, in display order.</param>
    /// <returns>One entry per Ayah.</returns>
    /// <exception cref="FormatException">Thrown when the reference is malformed.</exception>
    /// <exception cref="TranslationNotFoundException">Thrown when an edition's package is not installed.</exception>
    public static List<AyahWithTranslations> GetAyahRangeWithTranslations(string verseReference, params TranslationEdition[] editions)
    {
        return Combine(GetAyahRange(verseReference), editions);
    }

    private static List<AyahWithTranslations> Combine(List<Ayah> arabic, TranslationEdition[]? editions)
    {
        editions ??= Array.Empty<TranslationEdition>();

        foreach (var edition in editions)
        {
            if (!TranslationProvider.IsAvailable(edition))
                throw new TranslationNotFoundException(TranslationCatalog.NotAvailableMessage(edition));
        }

        var result = new List<AyahWithTranslations>(arabic.Count);
        foreach (var ayah in arabic)
        {
            var translations = new List<TranslatedAyah>(editions.Length);
            foreach (var edition in editions)
            {
                var translated = TranslationProvider.GetAyah(ayah.SurahNumber, ayah.AyahNumber, edition);
                if (translated != null)
                    translations.Add(translated);
            }

            result.Add(new AyahWithTranslations(ayah, translations));
        }

        return result;
    }

    #endregion
}
