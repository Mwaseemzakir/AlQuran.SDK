using AlQuran.SDK.Enums;
using AlQuran.SDK.Models;

namespace AlQuran.SDK.Data;

/// <summary>
/// Contains the metadata catalog for every supported translation edition.
/// Maps each <see cref="TranslationEdition"/> to its API identifier, resource name, package, and display metadata.
/// </summary>
internal static class TranslationCatalog
{
    private const string English = "AlQuran.SDK.Translations.English";
    private const string Urdu = "AlQuran.SDK.Translations.Urdu";

    // Keep in sync with tools/QuranDataFetcher/Program.cs.
    internal static readonly TranslationInfo[] AllTranslations =
    {
        new(TranslationEdition.EnglishSaheehInternational, "en.sahih",           "en_sahih",           "Saheeh International",         "Saheeh International",                      "English",    "en", "ltr", English),
        new(TranslationEdition.EnglishYusufAli,            "en.yusufali",        "en_yusufali",        "Abdullah Yusuf Ali",           "Abdullah Yusuf Ali",                        "English",    "en", "ltr", English),
        new(TranslationEdition.EnglishPickthall,           "en.pickthall",       "en_pickthall",       "Mohammed Marmaduke Pickthall", "Mohammed Marmaduke William Pickthall",      "English",    "en", "ltr", English),
        new(TranslationEdition.EnglishClearQuran,          "en.itani",           "en_itani",           "Clear Quran - Talal Itani",    "Talal Itani",                               "English",    "en", "ltr", English),
        new(TranslationEdition.EnglishMaududi,             "en.maududi",         "en_maududi",         "Abul Ala Maududi",             "Abul Ala Maududi",                          "English",    "en", "ltr", English),
        new(TranslationEdition.EnglishTransliteration,     "en.transliteration", "en_transliteration", "English Transliteration",      "English Transliteration",                   "English",    "en", "ltr", English, "transliteration"),
        new(TranslationEdition.UrduJalandhry,              "ur.jalandhry",       "ur_jalandhry",       "Fateh Muhammad Jalandhry",     "Fateh Muhammad Jalandhry",                  "Urdu",       "ur", "rtl", Urdu),
        new(TranslationEdition.UrduJunagarhi,              "ur.junagarhi",       "ur_junagarhi",       "Muhammad Junagarhi",           "Muhammad Junagarhi",                        "Urdu",       "ur", "rtl", Urdu),
        new(TranslationEdition.UrduMaududi,                "ur.maududi",         "ur_maududi",         "Abul A'ala Maududi",           "Abul A'ala Maududi",                        "Urdu",       "ur", "rtl", Urdu),
        new(TranslationEdition.IndonesianMinistryOfReligiousAffairs, "id.indonesian", "id_indonesian", "Indonesian Ministry of Religious Affairs", "Indonesian Ministry of Religious Affairs", "Indonesian", "id", "ltr", "AlQuran.SDK.Translations.Indonesian"),
        new(TranslationEdition.TurkishDiyanet,             "tr.diyanet",         "tr_diyanet",         "Diyanet İşleri",               "Diyanet İşleri",                            "Turkish",    "tr", "ltr", "AlQuran.SDK.Translations.Turkish"),
        new(TranslationEdition.BengaliMuhiuddinKhan,       "bn.bengali",         "bn_bengali",         "Muhiuddin Khan",               "Muhiuddin Khan",                            "Bengali",    "bn", "ltr", "AlQuran.SDK.Translations.Bengali"),
        new(TranslationEdition.FrenchHamidullah,           "fr.hamidullah",      "fr_hamidullah",      "Muhammad Hamidullah",          "Muhammad Hamidullah",                       "French",     "fr", "ltr", "AlQuran.SDK.Translations.French"),
        new(TranslationEdition.MalayBasmeih,               "ms.basmeih",         "ms_basmeih",         "Abdullah Muhammad Basmeih",    "Abdullah Muhammad Basmeih",                 "Malay",      "ms", "ltr", "AlQuran.SDK.Translations.Malay"),
        new(TranslationEdition.PersianMakarem,             "fa.makarem",         "fa_makarem",         "Naser Makarem Shirazi",        "Naser Makarem Shirazi",                     "Persian",    "fa", "rtl", "AlQuran.SDK.Translations.Persian"),
        new(TranslationEdition.HindiFarooqKhan,            "hi.hindi",           "hi_hindi",           "Suhel Farooq Khan and Saifur Rahman Nadwi", "Suhel Farooq Khan and Saifur Rahman Nadwi", "Hindi", "hi", "ltr", "AlQuran.SDK.Translations.Hindi"),
        new(TranslationEdition.SpanishCortes,              "es.cortes",          "es_cortes",          "Julio Cortés",                 "Julio Cortés",                              "Spanish",    "es", "ltr", "AlQuran.SDK.Translations.Spanish"),
        new(TranslationEdition.GermanBubenheim,            "de.bubenheim",       "de_bubenheim",       "Bubenheim & Elyas",            "A. S. F. Bubenheim and N. Elyas",           "German",     "de", "ltr", "AlQuran.SDK.Translations.German"),
        new(TranslationEdition.RussianKuliev,              "ru.kuliev",          "ru_kuliev",          "Elmir Kuliev",                 "Elmir Kuliev",                              "Russian",    "ru", "ltr", "AlQuran.SDK.Translations.Russian"),
    };

    private static readonly Dictionary<TranslationEdition, TranslationInfo> Lookup =
        AllTranslations.ToDictionary(t => t.Edition);

    /// <summary>
    /// Gets the translation info for a specific edition, or null if not found.
    /// </summary>
    internal static TranslationInfo? GetInfo(TranslationEdition edition)
    {
        Lookup.TryGetValue(edition, out var info);
        return info;
    }

    /// <summary>
    /// Builds the message used when an edition's data cannot be loaded, naming the package to install.
    /// </summary>
    internal static string NotAvailableMessage(TranslationEdition edition)
    {
        var info = GetInfo(edition);
        return info == null
            ? $"Translation '{edition}' is not a known translation edition."
            : $"Translation '{edition}' is not available. Install the {info.PackageId} NuGet package: dotnet add package {info.PackageId}";
    }
}
