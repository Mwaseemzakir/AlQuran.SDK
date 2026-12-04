namespace AlQuran.SDK.Enums;

/// <summary>
/// Quran translation editions supported by AlQuran.SDK.
/// Each language ships as its own NuGet package (for example <c>AlQuran.SDK.Translations.Indonesian</c>);
/// an edition is available once its package is installed. <see cref="Models.TranslationInfo.PackageId"/>
/// names the package for each edition. The <c>AlQuran.SDK</c> package includes English and Urdu.
/// </summary>
public enum TranslationEdition
{
    /// <summary>Saheeh International — Modern, clear English translation widely used worldwide.</summary>
    EnglishSaheehInternational = 1,

    /// <summary>Abdullah Yusuf Ali — Classic English translation with literary style.</summary>
    EnglishYusufAli = 2,

    /// <summary>Mohammed Marmaduke Pickthall — One of the earliest English translations by a Muslim scholar.</summary>
    EnglishPickthall = 3,

    /// <summary>Clear Quran by Talal Itani — Modern, easy-to-read English translation.</summary>
    EnglishClearQuran = 4,

    /// <summary>Abul Ala Maududi — English translation with scholarly commentary.</summary>
    EnglishMaududi = 5,

    /// <summary>English Transliteration — Latin-script pronunciation guide for the Arabic text.</summary>
    EnglishTransliteration = 10,

    /// <summary>Fateh Muhammad Jalandhry — Popular Urdu translation.</summary>
    UrduJalandhry = 101,

    /// <summary>Muhammad Junagarhi — Widely-read Urdu translation.</summary>
    UrduJunagarhi = 102,

    /// <summary>Abul A'ala Maududi — Tafheem-ul-Quran, comprehensive Urdu commentary/translation.</summary>
    UrduMaududi = 103,

    /// <summary>Indonesian Ministry of Religious Affairs — The official Indonesian translation. Package: AlQuran.SDK.Translations.Indonesian.</summary>
    IndonesianMinistryOfReligiousAffairs = 201,

    /// <summary>Diyanet İşleri — Turkish translation by the Presidency of Religious Affairs. Package: AlQuran.SDK.Translations.Turkish.</summary>
    TurkishDiyanet = 301,

    /// <summary>Muhiuddin Khan — Widely-read Bengali translation. Package: AlQuran.SDK.Translations.Bengali.</summary>
    BengaliMuhiuddinKhan = 401,

    /// <summary>Muhammad Hamidullah — Classic French translation. Package: AlQuran.SDK.Translations.French.</summary>
    FrenchHamidullah = 501,

    /// <summary>Abdullah Muhammad Basmeih — Standard Malay translation. Package: AlQuran.SDK.Translations.Malay.</summary>
    MalayBasmeih = 601,

    /// <summary>Naser Makarem Shirazi — Persian translation. Package: AlQuran.SDK.Translations.Persian.</summary>
    PersianMakarem = 701,

    /// <summary>Suhel Farooq Khan and Saifur Rahman Nadwi — Hindi translation. Package: AlQuran.SDK.Translations.Hindi.</summary>
    HindiFarooqKhan = 801,

    /// <summary>Julio Cortés — Spanish translation. Package: AlQuran.SDK.Translations.Spanish.</summary>
    SpanishCortes = 901,

    /// <summary>A. S. F. Bubenheim and N. Elyas — German translation. Package: AlQuran.SDK.Translations.German.</summary>
    GermanBubenheim = 1001,

    /// <summary>Elmir Kuliev — Russian translation. Package: AlQuran.SDK.Translations.Russian.</summary>
    RussianKuliev = 1101,
}
