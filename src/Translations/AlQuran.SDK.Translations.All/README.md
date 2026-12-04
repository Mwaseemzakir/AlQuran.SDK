# AlQuran.SDK.Translations.All

Installs every offline Quran translation package for [AlQuran.SDK](https://www.nuget.org/packages/AlQuran.SDK.Core).

```shell
dotnet add package AlQuran.SDK.Translations.All
```

| Language | Package | Editions |
| --- | --- | --- |
| English | `AlQuran.SDK.Translations.English` | Saheeh International, Abdullah Yusuf Ali, Mohammed Marmaduke William Pickthall, Talal Itani (Clear Quran), Abul Ala Maududi, English transliteration |
| Urdu (اردو) | `AlQuran.SDK.Translations.Urdu` | Fateh Muhammad Jalandhry, Muhammad Junagarhi, Abul A'ala Maududi |
| Indonesian (Bahasa Indonesia) | `AlQuran.SDK.Translations.Indonesian` | Indonesian Ministry of Religious Affairs |
| Turkish (Türkçe) | `AlQuran.SDK.Translations.Turkish` | Diyanet İşleri |
| Bengali (বাংলা) | `AlQuran.SDK.Translations.Bengali` | Muhiuddin Khan |
| French (Français) | `AlQuran.SDK.Translations.French` | Muhammad Hamidullah |
| Malay (Bahasa Melayu) | `AlQuran.SDK.Translations.Malay` | Abdullah Muhammad Basmeih |
| Persian (فارسی) | `AlQuran.SDK.Translations.Persian` | Naser Makarem Shirazi |
| Hindi (हिन्दी) | `AlQuran.SDK.Translations.Hindi` | Suhel Farooq Khan and Saifur Rahman Nadwi |
| Spanish (Español) | `AlQuran.SDK.Translations.Spanish` | Julio Cortés |
| German (Deutsch) | `AlQuran.SDK.Translations.German` | A. S. F. Bubenheim and N. Elyas |
| Russian (Русский) | `AlQuran.SDK.Translations.Russian` | Elmir Kuliev |

Prefer the individual language packages when application size matters. Each one is about 300 to 450 KB per edition.

```csharp
using AlQuran.SDK;

foreach (var info in Quran.GetInstalledTranslations())
{
    Console.WriteLine($"{info.Language}: {info.Name}");
}
```

Translation text was retrieved from the [Al Quran Cloud API](https://alquran.cloud/api). Rights in individual translations remain with their rights-holders. See [THIRD-PARTY-NOTICES.md](https://github.com/Mwaseemzakir/AlQuran.SDK/blob/master/THIRD-PARTY-NOTICES.md).
