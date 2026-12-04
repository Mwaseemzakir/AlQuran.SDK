# AlQuran.SDK.Core

Lightweight offline Quran library for .NET and C#. All 6,236 Ayahs in Uthmani and Simple Arabic, with navigation, search, audio recitation URLs, and reading plans, in about 600 KB of compressed data. Trimming and Native AOT compatible.

```shell
dotnet add package AlQuran.SDK.Core
```

This is the core of [AlQuran.SDK](https://www.nuget.org/packages/AlQuran.SDK). It contains the Arabic text and metadata. Translations ship as separate packages, so you only carry the languages you use:

```shell
dotnet add package AlQuran.SDK.Translations.English
dotnet add package AlQuran.SDK.Translations.Indonesian
```

Install `AlQuran.SDK` to get the core plus English and Urdu, or `AlQuran.SDK.Translations.All` for every language.

## Quick start

```csharp
using AlQuran.SDK;
using AlQuran.SDK.Enums;

var ayatAlKursi = Quran.GetAyah(2, 255);
Console.WriteLine(ayatAlKursi.Text);
Console.WriteLine($"Juz {ayatAlKursi.Juz}, page {ayatAlKursi.Page}, Ruku {ayatAlKursi.Ruku}");

// Recitation audio (the URL needs a network connection to play)
string mp3 = Quran.GetAudioUrl(2, 255, Reciter.Alafasy);

// Arabic search that ignores diacritics, one page at a time
var page = Quran.SearchPaged("الرحمن", pageNumber: 1, pageSize: 20);

// Read the whole Quran in 30 days
foreach (var day in Quran.GetReadingPlan(30))
    Console.WriteLine(day);
```

## Features

- 114 Surahs and 6,236 Ayahs in Uthmani (with tashkeel) and Simple Arabic
- Juz/Para, Mushaf page, Hizb quarter, Ruku, Manzil, and Sajda navigation
- Global Ayah numbering (1-6236)
- Diacritics-aware Arabic search with paging and highlighting helpers
- Verse-by-verse recitation URLs for 17 reciters
- Reading plans (khatm in any number of days) and the Quran's Rabbana duas
- `IQuranService` for dependency injection and mocking (see `AlQuran.SDK.Extensions.DependencyInjection`)
- Targets .NET 8+, .NET Standard 2.0, and .NET Framework 4.6.2+

Full documentation: [github.com/Mwaseemzakir/AlQuran.SDK](https://github.com/Mwaseemzakir/AlQuran.SDK).

Quran text was retrieved from the [Al Quran Cloud API](https://alquran.cloud/api). See [THIRD-PARTY-NOTICES.md](https://github.com/Mwaseemzakir/AlQuran.SDK/blob/master/THIRD-PARTY-NOTICES.md).
