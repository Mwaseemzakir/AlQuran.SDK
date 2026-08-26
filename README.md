# AlQuran.SDK

Offline Quran library for .NET and C#. Read and search all 6,236 Ayahs, navigate by Surah, Juz, page, Hizb, or Manzil, and use nine bundled English and Urdu translations without an API key or network connection.

[![NuGet](https://img.shields.io/nuget/v/AlQuran.SDK?style=flat-square)](https://www.nuget.org/packages/AlQuran.SDK)
[![NuGet Downloads](https://img.shields.io/nuget/dt/AlQuran.SDK?style=flat-square)](https://www.nuget.org/packages/AlQuran.SDK)
[![CI](https://github.com/Mwaseemzakir/AlQuran.SDK/actions/workflows/ci.yml/badge.svg)](https://github.com/Mwaseemzakir/AlQuran.SDK/actions/workflows/ci.yml)
[![License](https://img.shields.io/badge/code_license-MIT-blue.svg?style=flat-square)](LICENSE.txt)

## Why AlQuran.SDK?

- Fully offline: Quran text, metadata, and translations are embedded in the package.
- Native .NET API: no HTTP client, API key, database, dependency injection, or initialization.
- Broad application support: use it from ASP.NET Core, Blazor, .NET MAUI, desktop apps, services, tests, and command-line tools.
- Arabic-aware search: search Uthmani or Simple Arabic with normalization and diacritic handling.
- English and Urdu translations: six English editions and three Urdu editions are bundled.
- Detailed navigation: Surah, Ayah, Juz/Para, page, Hizb quarter, Manzil, and Sajda metadata.

## Installation

```shell
dotnet add package AlQuran.SDK
```

Package Manager Console:

```powershell
Install-Package AlQuran.SDK
```

## Quick start

```csharp
using AlQuran.SDK;
using AlQuran.SDK.Enums;

var fatiha = Quran.GetSurah(1);
Console.WriteLine($"{fatiha.EnglishName} - {fatiha.AyahCount} Ayahs");

var ayatAlKursi = Quran.GetAyah(2, 255);
Console.WriteLine(ayatAlKursi.Text);

var translation = Quran.GetTranslation(
    2,
    255,
    TranslationEdition.EnglishSaheehInternational);
Console.WriteLine(translation.Text);

var results = Quran.Search("الله", ScriptType.Simple);
foreach (var result in results.Take(5))
{
    Console.WriteLine($"{result.SurahNumber}:{result.AyahNumber} {result.Text}");
}
```

See the [runnable console sample](https://github.com/Mwaseemzakir/AlQuran.SDK/tree/master/samples/AlQuran.SDK.Sample) and the [complete API reference](https://github.com/Mwaseemzakir/AlQuran.SDK/blob/master/docs/api-reference.md).

## Features

### Quran text and metadata

- All 114 Surahs and 6,236 Ayahs
- Uthmani script with tashkeel and Simple Arabic script
- Arabic and English Surah names, meanings, revelation type, and revelation order
- Juz/Para, Mushaf page, Hizb quarter, Manzil, Ruku, Sajda, and Muqatta'at metadata
- Verse reference parsing such as `2:255` and `2:1-5`

### Search and utilities

- Arabic text search across the entire Quran or within one Surah
- Translation search by edition
- Tashkeel removal and Arabic text normalization
- Match highlighting helpers for Blazor, MAUI, web, desktop, and console interfaces
- Random Ayah, deterministic Ayah of the day, and text statistics

### Runtime characteristics

- Read-only static API
- Lazy, thread-safe data loading
- Immutable public models
- No runtime network calls
- XML documentation for public APIs

## Translations

All translation data is available offline.

| Edition | Language | Translator or edition |
| --- | --- | --- |
| `EnglishSaheehInternational` | English | Saheeh International |
| `EnglishYusufAli` | English | Abdullah Yusuf Ali |
| `EnglishPickthall` | English | Mohammed Marmaduke Pickthall |
| `EnglishClearQuran` | English | Talal Itani (`en.itani`) |
| `EnglishMaududi` | English | Abul Ala Maududi |
| `EnglishTransliteration` | English | Transliteration |
| `UrduJalandhry` | Urdu | Fateh Muhammad Jalandhry |
| `UrduJunagarhi` | Urdu | Muhammad Junagarhi |
| `UrduMaududi` | Urdu | Abul A'ala Maududi |

```csharp
var available = Quran.GetAvailableTranslations();
var urduEditions = Quran.GetAvailableTranslations("Urdu");

var urduAyah = Quran.GetTranslation(
    1,
    1,
    TranslationEdition.UrduJalandhry);

var matches = Quran.SearchTranslation(
    "mercy",
    TranslationEdition.EnglishSaheehInternational);
```

## Navigation examples

```csharp
var juz = Quran.GetJuz(30);
var page = Quran.GetAyahsByPage(1);
var hizbQuarter = Quran.GetAyahsByHizbQuarter(1);
var manzil = Quran.GetAyahsByManzil(1);
var sajdas = Quran.GetAllSajdas();

var reference = Quran.ParseVerseReference("2:255");
var range = Quran.GetAyahRange("1:1-7");
```

## Supported frameworks

| Framework | Included target |
| --- | --- |
| .NET 8 or later | `net8.0` |
| .NET Standard 2.0 compatible platforms | `netstandard2.0` |
| .NET Framework 4.6.2 or later | `net462` |

The package contains approximately 16 MB of uncompressed embedded Quran and translation data. This is the tradeoff that allows the complete API to work offline. NuGet compresses the package during download.

## Documentation

- [API reference](https://github.com/Mwaseemzakir/AlQuran.SDK/blob/master/docs/api-reference.md)
- [Console sample](https://github.com/Mwaseemzakir/AlQuran.SDK/tree/master/samples/AlQuran.SDK.Sample)
- [Changelog](https://github.com/Mwaseemzakir/AlQuran.SDK/blob/master/CHANGELOG.md)
- [Release process](https://github.com/Mwaseemzakir/AlQuran.SDK/blob/master/docs/releasing.md)
- [Third-party data notices](https://github.com/Mwaseemzakir/AlQuran.SDK/blob/master/THIRD-PARTY-NOTICES.md)

## Data sources and licensing

Quran text and translation resources were retrieved by edition identifier from the [Al Quran Cloud API](https://alquran.cloud/api). Translator names and edition identifiers are preserved for attribution. See the [third-party data notices](https://github.com/Mwaseemzakir/AlQuran.SDK/blob/master/THIRD-PARTY-NOTICES.md) for the complete source list and upstream terms.

The original AlQuran.SDK source code and documentation are licensed under the [MIT License](LICENSE.txt). The MIT license does not replace rights or conditions that apply to bundled third-party Quran text and translations.

## Contributing

Issues and pull requests are welcome. Run the full verification suite before submitting a change:

```shell
dotnet test --configuration Release
```

When changing embedded Quran data, preserve the original edition text and update the source attribution when necessary.
