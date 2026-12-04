# AlQuran.SDK.Translations.Urdu

Offline Urdu (اردو) Quran translations for [AlQuran.SDK](https://www.nuget.org/packages/AlQuran.SDK.Core). All 6,236 Ayahs are embedded in the package, so no API key, HTTP client, or network connection is needed.

```shell
dotnet add package AlQuran.SDK.Translations.Urdu
```

This package brings in `AlQuran.SDK.Core` automatically.

## Editions

| Edition | Translator | Source edition |
| --- | --- | --- |
| `TranslationEdition.UrduJalandhry` | Fateh Muhammad Jalandhry | `ur.jalandhry` |
| `TranslationEdition.UrduJunagarhi` | Muhammad Junagarhi | `ur.junagarhi` |
| `TranslationEdition.UrduMaududi` | Abul A'ala Maududi | `ur.maududi` |

## Usage

```csharp
using AlQuran.SDK;
using AlQuran.SDK.Enums;

// One verse
var verse = Quran.GetTranslation(2, 255, TranslationEdition.UrduJalandhry);
Console.WriteLine(verse.Text);

// Arabic with the translation side by side
var ayah = Quran.GetAyahWithTranslations(1, 1, TranslationEdition.UrduJalandhry);
Console.WriteLine(ayah.Arabic.Text);
Console.WriteLine(ayah.Translations[0].Text);

// Search the translation
var results = Quran.SearchTranslation("Allah", TranslationEdition.UrduJalandhry);
```

## Other languages

Each language ships as its own package so applications only carry the data they use. Install `AlQuran.SDK.Translations.All` for every language. See the [full list](https://github.com/Mwaseemzakir/AlQuran.SDK#translations).

## Data source and licensing

Translation text was retrieved from the [Al Quran Cloud API](https://alquran.cloud/api) by edition identifier. Rights in individual translations remain with their rights-holders. Keep translator attribution when displaying this data. See [THIRD-PARTY-NOTICES.md](https://github.com/Mwaseemzakir/AlQuran.SDK/blob/master/THIRD-PARTY-NOTICES.md).
