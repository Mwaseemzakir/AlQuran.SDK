# AlQuran.SDK

Offline Quran library for .NET and C#. Read and search all 6,236 Ayahs, navigate by Surah, Juz, page, Hizb, Ruku, or Manzil, get recitation audio links, and use 19 translations in 12 languages, without an API key or network connection.

[![NuGet](https://img.shields.io/nuget/v/AlQuran.SDK?style=flat-square)](https://www.nuget.org/packages/AlQuran.SDK)
[![NuGet Downloads](https://img.shields.io/nuget/dt/AlQuran.SDK?style=flat-square)](https://www.nuget.org/packages/AlQuran.SDK)
[![CI](https://github.com/Mwaseemzakir/AlQuran.SDK/actions/workflows/ci.yml/badge.svg)](https://github.com/Mwaseemzakir/AlQuran.SDK/actions/workflows/ci.yml)
[![License](https://img.shields.io/badge/code_license-MIT-blue.svg?style=flat-square)](LICENSE.txt)

**[Try the live demo](https://mwaseemzakir.github.io/AlQuran.SDK/)**: the whole library running in your browser with Blazor WebAssembly.

## Why AlQuran.SDK?

- **Fully offline:** Quran text, metadata, and translations are embedded as compressed data.
- **Small:** the core is about 600 KB of data; each translation is a separate 300-450 KB package, so you ship only the languages you use.
- **Native .NET API:** no HTTP client, API key, database, or initialization. Static `Quran` class, or inject `IQuranService`.
- **Runs everywhere:** ASP.NET Core, Blazor (including WebAssembly), .NET MAUI, desktop, services, and .NET Framework 4.6.2+. Trimming and Native AOT compatible.
- **Arabic-aware search:** diacritics and Alef forms are normalized, so `الرحمن` finds `ٱلرَّحْمَٰنِ`.
- **More than text:** recitation audio for 17 reciters, reading plans, Rabbana duas, Ruku and global verse numbering.

## Installation

```shell
dotnet add package AlQuran.SDK
```

`AlQuran.SDK` includes the core plus English and Urdu translations. Pick packages to fit your app:

| Package | Use it for |
| --- | --- |
| [`AlQuran.SDK`](https://www.nuget.org/packages/AlQuran.SDK) | Core + English + Urdu (same content as 1.x) |
| [`AlQuran.SDK.Core`](https://www.nuget.org/packages/AlQuran.SDK.Core) | Arabic text and every API, no translations. Smallest option for Blazor WebAssembly and MAUI |
| `AlQuran.SDK.Translations.<Language>` | One language, for example [`AlQuran.SDK.Translations.Indonesian`](https://www.nuget.org/packages/AlQuran.SDK.Translations.Indonesian) |
| [`AlQuran.SDK.Translations.All`](https://www.nuget.org/packages/AlQuran.SDK.Translations.All) | Every language |
| [`AlQuran.SDK.Extensions.DependencyInjection`](https://www.nuget.org/packages/AlQuran.SDK.Extensions.DependencyInjection) | `services.AddAlQuran()` for ASP.NET Core and other DI hosts |

## Quick start

```csharp
using AlQuran.SDK;
using AlQuran.SDK.Enums;

var fatiha = Quran.GetSurah(1);
Console.WriteLine($"{fatiha.EnglishName} - {fatiha.AyahCount} Ayahs");

// Arabic with translations in one call
var ayatAlKursi = Quran.GetAyahWithTranslations(
    2, 255,
    TranslationEdition.EnglishSaheehInternational,
    TranslationEdition.UrduJalandhry);

Console.WriteLine(ayatAlKursi.Arabic.Text);
foreach (var translation in ayatAlKursi.Translations)
    Console.WriteLine(translation.Text);

// Recitation audio
string mp3 = Quran.GetAudioUrl(2, 255, Reciter.Alafasy);

// Arabic search, one page at a time
var page = Quran.SearchPaged("الرحمن", pageNumber: 1, pageSize: 20);
Console.WriteLine($"{page.TotalCount} results");

// Finish the Quran in 30 days
foreach (var day in Quran.GetReadingPlan(30))
    Console.WriteLine(day);
```

See the [console sample](https://github.com/Mwaseemzakir/AlQuran.SDK/tree/master/samples/AlQuran.SDK.Sample), the [Blazor demo source](https://github.com/Mwaseemzakir/AlQuran.SDK/tree/master/samples/AlQuran.SDK.BlazorDemo), and the [complete API reference](https://github.com/Mwaseemzakir/AlQuran.SDK/blob/master/docs/api-reference.md).

## Features

### Quran text and metadata

- All 114 Surahs and 6,236 Ayahs in Uthmani script (with tashkeel) and Simple Arabic
- Arabic and English Surah names, meanings, revelation type, and revelation order
- Juz/Para, Mushaf page, Hizb quarter, Ruku, Manzil, Sajda, and Muqatta'at metadata
- Global Ayah numbering (1:1 = 1 through 114:6 = 6236)
- Verse reference parsing such as `2:255` and `2:1-5`

### Search

- Arabic search across the Quran or within one Surah, ignoring diacritics
- Translation search in one edition, several editions, or every installed edition
- Paged results with `PagedResult<T>`
- Match highlighting helpers for Blazor, MAUI, web, desktop, and console interfaces

### Audio, reading, and devotion

- Verse-by-verse MP3 URLs for 17 reciters, and whole-Surah files where available
- Reading plans: the whole Quran in any number of days, by Mushaf page
- The Rabbana duas: the Quran's supplications that begin with رَبَّنَا
- Random Ayah, a deterministic Ayah of the day, and text statistics

### Runtime characteristics

- Read-only static API, plus `IQuranService` for dependency injection and mocking
- Lazy, thread-safe loading of gzip-compressed data
- Immutable public models
- No runtime network calls (audio URLs are built offline and played by your app)
- Trimming and Native AOT compatible; XML documentation for public APIs

## Translations

Every translation works offline. Install the package for each language you need.

| Language | Package | Editions |
| --- | --- | --- |
| English | `AlQuran.SDK.Translations.English` | `EnglishSaheehInternational`, `EnglishYusufAli`, `EnglishPickthall`, `EnglishClearQuran` (Talal Itani), `EnglishMaududi`, `EnglishTransliteration` |
| Urdu | `AlQuran.SDK.Translations.Urdu` | `UrduJalandhry`, `UrduJunagarhi`, `UrduMaududi` |
| Indonesian | `AlQuran.SDK.Translations.Indonesian` | `IndonesianMinistryOfReligiousAffairs` |
| Turkish | `AlQuran.SDK.Translations.Turkish` | `TurkishDiyanet` |
| Bengali | `AlQuran.SDK.Translations.Bengali` | `BengaliMuhiuddinKhan` |
| French | `AlQuran.SDK.Translations.French` | `FrenchHamidullah` |
| Malay | `AlQuran.SDK.Translations.Malay` | `MalayBasmeih` |
| Persian | `AlQuran.SDK.Translations.Persian` | `PersianMakarem` |
| Hindi | `AlQuran.SDK.Translations.Hindi` | `HindiFarooqKhan` |
| Spanish | `AlQuran.SDK.Translations.Spanish` | `SpanishCortes` |
| German | `AlQuran.SDK.Translations.German` | `GermanBubenheim` |
| Russian | `AlQuran.SDK.Translations.Russian` | `RussianKuliev` |

```csharp
var installed = Quran.GetInstalledTranslations();
var edition = Quran.FindTranslation("ur");   // also "Urdu", "ur.jalandhry", or "UrduJalandhry"

var matches = Quran.SearchTranslation("mercy", TranslationEdition.EnglishSaheehInternational);
var everywhere = Quran.SearchAllTranslations("Allah");
```

If an edition's package is not installed, translation methods throw `TranslationNotFoundException` with the `dotnet add package` command to fix it.

## Dependency injection

```csharp
builder.Services.AddAlQuran();

app.MapGet("/verses/{reference}", (string reference, IQuranService quran) =>
    quran.GetAyahRangeWithTranslations(reference, TranslationEdition.EnglishSaheehInternational));
```

`IQuranService` mirrors the static API, so it can be mocked in tests. See the [DI package README](https://github.com/Mwaseemzakir/AlQuran.SDK/tree/master/src/AlQuran.SDK.Extensions.DependencyInjection).

## Navigation examples

```csharp
var juz = Quran.GetJuz(30);
var page = Quran.GetAyahsByPage(1);
var hizbQuarter = Quran.GetAyahsByHizbQuarter(1);
var manzil = Quran.GetAyahsByManzil(1);
var rukus = Quran.GetRukusBySurah(2);
var ruku = Quran.GetAyahsByRuku(35);
var sajdas = Quran.GetAllSajdas();

var reference = Quran.ParseVerseReference("2:255");
var range = Quran.GetAyahRange("1:1-7");
var lastAyah = Quran.GetAyahByGlobalNumber(6236);
```

## Tools built on AlQuran.SDK

| Tool | Install | What it does |
| --- | --- | --- |
| [`AlQuran.Cli`](https://github.com/Mwaseemzakir/AlQuran.SDK/tree/master/src/AlQuran.Cli) | `dotnet tool install -g AlQuran.Cli` | `quran 2:255`, `quran search mercy`, `quran plan 30` in your terminal |
| [`AlQuran.Mcp`](https://github.com/Mwaseemzakir/AlQuran.SDK/tree/master/src/AlQuran.Mcp) | `dnx AlQuran.Mcp` | MCP server so AI assistants quote the Quran exactly |
| [`AlQuran.Templates`](https://github.com/Mwaseemzakir/AlQuran.SDK/tree/master/src/AlQuran.Templates) | `dotnet new install AlQuran.Templates` | `dotnet new quran-api` creates a ready-to-run Quran Web API |

## Supported frameworks

| Framework | Included target |
| --- | --- |
| .NET 8 or later | `net8.0` |
| .NET Standard 2.0 compatible platforms | `netstandard2.0` |
| .NET Framework 4.6.2 or later | `net462` |

## Data notes

- Ruku navigation follows the Tanzil data (556 Rukus). `Surah.RukuCount` follows the Indo-Pak Mushaf count (558 in total), which marks one more Ruku in Al-Qasas and in Luqman.
- In both scripts, the text of the first Ayah of each Surah except Al-Fatiha and At-Tawbah begins with the Bismillah, as in the upstream data. `Surah.HasBismillah` and `Quran.GetBismillah()` let you display it separately.

## Documentation

- [API reference](https://github.com/Mwaseemzakir/AlQuran.SDK/blob/master/docs/api-reference.md)
- [Console sample](https://github.com/Mwaseemzakir/AlQuran.SDK/tree/master/samples/AlQuran.SDK.Sample) and [Blazor demo](https://github.com/Mwaseemzakir/AlQuran.SDK/tree/master/samples/AlQuran.SDK.BlazorDemo)
- [Changelog](https://github.com/Mwaseemzakir/AlQuran.SDK/blob/master/CHANGELOG.md)
- [Release process](https://github.com/Mwaseemzakir/AlQuran.SDK/blob/master/docs/releasing.md)
- [Third-party data notices](https://github.com/Mwaseemzakir/AlQuran.SDK/blob/master/THIRD-PARTY-NOTICES.md)

## Data sources and licensing

Quran text and translation resources were retrieved by edition identifier from the [Al Quran Cloud API](https://alquran.cloud/api). Recitation audio links point to the Islamic Network CDN. Translator names and edition identifiers are preserved for attribution. See the [third-party data notices](https://github.com/Mwaseemzakir/AlQuran.SDK/blob/master/THIRD-PARTY-NOTICES.md) for the complete source list and upstream terms.

The original AlQuran.SDK source code and documentation are licensed under the [MIT License](LICENSE.txt). The MIT license does not replace rights or conditions that apply to bundled third-party Quran text and translations.
