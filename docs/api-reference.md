# AlQuran.SDK - API Reference

## Table of Contents

- [Packages](#packages)
- [Main Entry Point: `Quran` Static Class](#main-entry-point)
- [Dependency injection: `IQuranService`](#dependency-injection)
- [Models](#models)
- [Enums](#enums)
- [Extensions](#extensions)
- [Exceptions](#exceptions)

---

## Packages

| Package | Contents |
|---------|----------|
| `AlQuran.SDK` | Metapackage: `AlQuran.SDK.Core` + English + Urdu translations (the 1.x contents) |
| `AlQuran.SDK.Core` | The `AlQuran.SDK.dll` assembly: Arabic text, metadata, every API on this page |
| `AlQuran.SDK.Translations.<Language>` | One package per language; see [`TranslationEdition`](#translationedition) |
| `AlQuran.SDK.Translations.All` | Every translation package |
| `AlQuran.SDK.Extensions.DependencyInjection` | `services.AddAlQuran()` |
| `AlQuran.Cli` | The `quran` .NET tool |
| `AlQuran.Mcp` | MCP server for AI assistants |
| `AlQuran.Templates` | `dotnet new quran-api` |

Translation methods throw `TranslationNotFoundException` naming the package to install when an edition's package is missing.

---

## Main Entry Point

### `AlQuran.SDK.Quran` (Static Class)

The primary API for accessing all Quran data. All methods are static — no instantiation needed.

### Constants

| Constant | Value | Description |
|----------|-------|-------------|
| `Quran.TotalSurahs` | 114 | Total number of Surahs |
| `Quran.TotalAyahs` | 6236 | Total number of Ayahs |
| `Quran.TotalJuz` | 30 | Total number of Juz |
| `Quran.TotalSajdas` | 15 | Total Sajda positions |
| `Quran.TotalPages` | 604 | Total pages in the Madani Mushaf |
| `Quran.TotalHizbQuarters` | 240 | Total Hizb quarters |
| `Quran.TotalManzils` | 7 | Total Manzil (weekly) divisions |
| `Quran.TotalRukus` | 556 | Total Ruku sections (Tanzil count) |

### Bismillah

| Method | Returns | Description |
|--------|---------|-------------|
| `GetBismillah(ScriptType)` | `string` | Gets Bismillah text in specified script |

### Surah Methods

| Method | Returns | Description |
|--------|---------|-------------|
| `GetSurah(int)` | `Surah` | Get Surah by number (1-114). Throws `SurahNotFoundException` |
| `GetSurah(SurahName)` | `Surah` | Get Surah by enum value |
| `GetSurah(string)` | `Surah` | Get Surah by English name (case-insensitive) |
| `GetSurahOrDefault(int)` | `Surah?` | Get Surah or null |
| `GetSurahOrDefault(string)` | `Surah?` | Get Surah by name or null |
| `GetSurahByArabicName(string)` | `Surah` | Get Surah by Arabic name |
| `GetAllSurahs()` | `List<Surah>` | Get all 114 Surahs |
| `GetMeccanSurahs()` | `List<Surah>` | Get all Meccan Surahs |
| `GetMedinanSurahs()` | `List<Surah>` | Get all Medinan Surahs |
| `GetSurahsByRevelationOrder()` | `List<Surah>` | Surahs in revelation order |
| `GetSurahsByJuz(int)` | `List<Surah>` | Surahs in a specific Juz |
| `IsValidSurah(int)` | `bool` | Check if Surah number is valid |
| `IsValidSurah(string)` | `bool` | Check if Surah name is valid |

### Ayah Methods

| Method | Returns | Description |
|--------|---------|-------------|
| `GetAyah(int, int, ScriptType)` | `Ayah` | Get specific Ayah |
| `GetAyah(SurahName, int, ScriptType)` | `Ayah` | Get Ayah by Surah name |
| `GetAyah(string, ScriptType)` | `Ayah` | Get Ayah by reference string (e.g., "2:255") |
| `GetAyahs(int, ScriptType)` | `List<Ayah>` | Get all Ayahs in a Surah |
| `GetAyahs(SurahName, ScriptType)` | `List<Ayah>` | Get all Ayahs by Surah name |
| `GetAyahs(int, int, int, ScriptType)` | `List<Ayah>` | Get Ayah range |
| `GetAyahRange(string, ScriptType)` | `List<Ayah>` | Get Ayahs by reference ("2:1-5") |
| `IsTextDataAvailable(ScriptType)` | `bool` | Check if text data is loaded |
| `GetAyahCount(int)` | `int` | Get Ayah count for Surah |
| `GetAyahCount(SurahName)` | `int` | Get Ayah count by name |

### Juz Methods

| Method | Returns | Description |
|--------|---------|-------------|
| `GetJuz(int)` | `Juz` | Get Juz by number (1-30) |
| `GetJuzOrDefault(int)` | `Juz?` | Get Juz or null |
| `GetAllJuz()` | `List<Juz>` | Get all 30 Juz |
| `GetJuzNumber(int, int)` | `int` | Get Juz number for a Surah:Ayah |
| `IsValidJuz(int)` | `bool` | Check if Juz number is valid |

### Sajda Methods

| Method | Returns | Description |
|--------|---------|-------------|
| `GetAllSajdas()` | `List<SajdaVerse>` | Get all 15 Sajda positions |
| `GetObligatorySajdas()` | `List<SajdaVerse>` | Get obligatory Sajdas |
| `GetRecommendedSajdas()` | `List<SajdaVerse>` | Get recommended Sajdas |
| `IsSajdaAyah(int, int)` | `bool` | Check if Ayah has Sajda |
| `GetSajda(int, int)` | `SajdaVerse?` | Get Sajda info for Ayah |

### Search Methods (Arabic)

| Method | Returns | Description |
|--------|---------|-------------|
| `Search(string, ScriptType)` | `List<SearchResult>` | Search entire Quran |
| `Search(string, int, ScriptType)` | `List<SearchResult>` | Search within a Surah |
| `Search(string, SurahName, ScriptType)` | `List<SearchResult>` | Search by Surah name |
| `SearchPaged(string, int pageNumber, int pageSize, ScriptType)` | `PagedResult<SearchResult>` | One page of search results (page size 1-1000, default 20) |

Arabic search ignores tashkeel and treats Alef forms (آ أ إ ٱ) as plain Alef, so typing `الرحمن` matches the Uthmani `ٱلرَّحْمَٰنِ`.

### Translation Methods

| Method | Returns | Description |
|--------|---------|-------------|
| `GetTranslation(int, int, TranslationEdition)` | `TranslatedAyah` | Get translated Ayah |
| `GetTranslation(SurahName, int, TranslationEdition)` | `TranslatedAyah` | Get translated Ayah by name |
| `GetTranslations(int, TranslationEdition)` | `List<TranslatedAyah>` | Get all translations for a Surah |
| `GetTranslations(SurahName, TranslationEdition)` | `List<TranslatedAyah>` | Get translations by Surah name |
| `GetTranslations(int, int, int, TranslationEdition)` | `List<TranslatedAyah>` | Get translation range |
| `GetAvailableTranslations()` | `List<TranslationInfo>` | List all translation editions |
| `GetAvailableTranslations(string)` | `List<TranslationInfo>` | Filter editions by language |
| `IsTranslationAvailable(TranslationEdition)` | `bool` | Check if edition's text loads (loads it) |
| `GetInstalledTranslations()` | `List<TranslationInfo>` | Editions whose packages are installed (does not load text) |
| `GetTranslationLanguages()` | `List<string>` | Distinct languages with translations |
| `GetTranslationInfo(TranslationEdition)` | `TranslationInfo` | Metadata for an edition, including its package |
| `FindTranslation(string)` | `TranslationInfo?` | Match an enum name, id (`en.sahih`), language (`Urdu`), or code (`ur`) |

### Arabic With Translations

| Method | Returns | Description |
|--------|---------|-------------|
| `GetAyahWithTranslations(int, int, params TranslationEdition[])` | `AyahWithTranslations` | Uthmani Arabic plus translations, in the order given |
| `GetAyahWithTranslations(int, int, ScriptType, params TranslationEdition[])` | `AyahWithTranslations` | Same, choosing the script |
| `GetAyahsWithTranslations(int, params TranslationEdition[])` | `List<AyahWithTranslations>` | A whole Surah |
| `GetAyahsWithTranslations(int, ScriptType, params TranslationEdition[])` | `List<AyahWithTranslations>` | A whole Surah, choosing the script |
| `GetAyahRangeWithTranslations(string, params TranslationEdition[])` | `List<AyahWithTranslations>` | A reference such as `2:255` or `2:1-5` |

### Translation Search Methods

| Method | Returns | Description |
|--------|---------|-------------|
| `SearchTranslation(string, TranslationEdition)` | `List<TranslationSearchResult>` | Search entire Quran in translation |
| `SearchTranslation(string, int, TranslationEdition)` | `List<TranslationSearchResult>` | Search within a Surah |
| `SearchTranslation(string, SurahName, TranslationEdition)` | `List<TranslationSearchResult>` | Search by Surah name |
| `SearchTranslations(string, params TranslationEdition[])` | `List<TranslationSearchResult>` | Search several editions, grouped by edition |
| `SearchAllTranslations(string)` | `List<TranslationSearchResult>` | Search every installed edition |
| `SearchTranslationPaged(string, TranslationEdition, int pageNumber, int pageSize)` | `PagedResult<TranslationSearchResult>` | One page of translation search results |

### Page & Hizb Navigation Methods

| Method | Returns | Description |
|--------|---------|-------------|
| `GetAyahsByPage(int, ScriptType)` | `List<Ayah>` | Get Ayahs on a Mushaf page (1-604) |
| `GetPageNumber(int, int, ScriptType)` | `int` | Get page number for Surah:Ayah |
| `GetAyahsByHizbQuarter(int, ScriptType)` | `List<Ayah>` | Get Ayahs in a Hizb quarter (1-240) |
| `GetHizbQuarter(int, int, ScriptType)` | `int` | Get Hizb quarter for Surah:Ayah |

### Ruku Methods

Ruku boundaries follow the Tanzil data (556 Rukus, each within one Surah). `Surah.RukuCount` follows the Indo-Pak Mushaf count (558), which marks one more Ruku in Al-Qasas (28) and in Luqman (31).

| Method | Returns | Description |
|--------|---------|-------------|
| `GetRuku(int)` | `Ruku` | Get Ruku by number (1-556) |
| `GetAllRukus()` | `List<Ruku>` | All 556 Rukus |
| `GetRukusBySurah(int)` | `List<Ruku>` | A Surah's Rukus |
| `GetRukuNumber(int, int)` | `int` | Ruku number for Surah:Ayah (0 if invalid) |
| `GetAyahsByRuku(int, ScriptType)` | `List<Ayah>` | Ayahs in a Ruku |
| `IsValidRuku(int)` | `bool` | Check 1-556 |

### Global Ayah Numbering

| Method | Returns | Description |
|--------|---------|-------------|
| `GetGlobalAyahNumber(int, int)` | `int` | Position in the Quran (1:1 = 1 ... 114:6 = 6236) |
| `GetAyahByGlobalNumber(int, ScriptType)` | `Ayah` | Ayah at a global position |

### Audio Recitation Methods

URLs point to the Islamic Network CDN. Building a URL needs no network; playing it does.

| Method | Returns | Description |
|--------|---------|-------------|
| `GetReciters()` | `List<ReciterInfo>` | All 17 reciters |
| `GetReciter(Reciter)` | `ReciterInfo` | Reciter metadata |
| `GetAudioUrl(int, int, Reciter)` | `string` | MP3 for one Ayah (default reciter: Alafasy) |
| `GetAudioUrl(string, Reciter)` | `string` | MP3 for a reference such as `2:255` |
| `GetAudioUrls(int, Reciter)` | `List<string>` | One MP3 per Ayah of a Surah |
| `GetSurahAudioUrl(int, Reciter)` | `string` | One MP3 for the whole Surah, where `ReciterInfo.HasSurahAudio` is true |

### Reading Plans and Duas

| Method | Returns | Description |
|--------|---------|-------------|
| `GetReadingPlan(int days)` | `List<ReadingPlanDay>` | Read the whole Quran in 1-604 days, by whole Mushaf pages |
| `GetReadingPlanAyahs(ReadingPlanDay, ScriptType)` | `List<Ayah>` | The Ayahs for one day |
| `GetRabbanaDuas()` | `List<VerseReference>` | The 36 supplications that begin with رَبَّنَا, as verse references or ranges |

### Manzil Methods

Manzils follow the traditional division (Fami bi shawq): they start at Surahs 1, 5, 10, 17, 26, 37, and 50.

| Method | Returns | Description |
|--------|---------|-------------|
| `GetManzil(int)` | `Manzil` | Get Manzil by number (1-7) |
| `GetManzilOrDefault(int)` | `Manzil?` | Get Manzil or null |
| `GetAllManzils()` | `List<Manzil>` | Get all 7 Manzils |
| `GetManzilNumber(int, int)` | `int` | Get Manzil number for Surah:Ayah |
| `GetAyahsByManzil(int, ScriptType)` | `List<Ayah>` | Get all Ayahs in a Manzil |
| `IsValidManzil(int)` | `bool` | Check if Manzil number is valid |

### Verse Reference Methods

| Method | Returns | Description |
|--------|---------|-------------|
| `ParseVerseReference(string)` | `VerseReference` | Parse "2:255" or "2:1-5" |

### Random & Daily Ayah Methods

| Method | Returns | Description |
|--------|---------|-------------|
| `GetRandomAyah(ScriptType)` | `Ayah` | Get a random Ayah |
| `GetRandomAyah(int, ScriptType)` | `Ayah` | Get a random Ayah from a Surah |
| `GetAyahOfTheDay(ScriptType)` | `Ayah` | Get deterministic daily Ayah (UTC) |
| `GetAyahOfTheDay(DateTime, ScriptType)` | `Ayah` | Get Ayah of the Day for a date |

### Muqatta'at Methods

| Method | Returns | Description |
|--------|---------|-------------|
| `GetMuqattaat()` | `List<MuqattaatSurah>` | Get all 29 Muqatta'at Surahs |
| `HasMuqattaat(int)` | `bool` | Check if Surah has Muqatta'at |
| `GetMuqattaatForSurah(int)` | `MuqattaatSurah?` | Get Muqatta'at info for Surah |

### Statistics Methods

| Method | Returns | Description |
|--------|---------|-------------|
| `GetWordCount(int, ScriptType)` | `int` | Word count for a Surah |
| `GetWordCount(SurahName, ScriptType)` | `int` | Word count by Surah name |
| `GetLetterCount(int, ScriptType)` | `int` | Letter count for a Surah |
| `GetTotalWordCount(ScriptType)` | `int` | Total words in the Quran |
| `GetTotalLetterCount(ScriptType)` | `int` | Total letters in the Quran |
| `GetUniqueWordCount(ScriptType)` | `int` | Unique words in the Quran |
| `GetUniqueWordCount(int, ScriptType)` | `int` | Unique words in a Surah |

---

## Dependency injection

`IQuranService` has one member for every static `Quran` method, so it can be injected and mocked. `QuranService` implements it by forwarding to `Quran`; `QuranService.Instance` is a shared instance.

```csharp
// AlQuran.SDK.Extensions.DependencyInjection
builder.Services.AddAlQuran(); // singleton IQuranService; keeps an existing registration
```

---

## Models

### `Surah`

| Property | Type | Description |
|----------|------|-------------|
| `Number` | `int` | Surah number (1-114) |
| `ArabicName` | `string` | Arabic name |
| `EnglishName` | `string` | Transliterated name |
| `EnglishMeaning` | `string` | English meaning |
| `AyahCount` | `int` | Number of verses |
| `RevelationType` | `RevelationType` | Meccan or Medinan |
| `RevelationOrder` | `int` | Chronological order |
| `RukuCount` | `int` | Number of Rukus |
| `JuzStart` | `int` | Starting Juz |
| `JuzEnd` | `int` | Ending Juz |
| `PageStart` | `int` | Page in Madani Mushaf |
| `HasBismillah` | `bool` | Has Bismillah prefix |
| `Name` | `SurahName` | Enum value |

### `Ayah`

| Property | Type | Description |
|----------|------|-------------|
| `SurahNumber` | `int` | Surah number |
| `AyahNumber` | `int` | Verse number |
| `Text` | `string` | Arabic text |
| `Juz` | `int` | Juz number |
| `Page` | `int` | Page number |
| `HizbQuarter` | `int` | Hizb quarter |
| `Ruku` | `int` | Ruku number (1-556) |
| `Manzil` | `int` | Manzil number (1-7) |
| `GlobalNumber` | `int` | Position in the Quran (1-6236) |
| `HasSajda` | `bool` | Has Sajda mark |

### `TranslatedAyah`

| Property | Type | Description |
|----------|------|-------------|
| `SurahNumber` | `int` | Surah number |
| `AyahNumber` | `int` | Verse number |
| `Text` | `string` | Translated text |
| `Edition` | `TranslationEdition` | Translation edition |

### `TranslationInfo`

| Property | Type | Description |
|----------|------|-------------|
| `Edition` | `TranslationEdition` | Edition enum value |
| `Name` | `string` | Display name |
| `AuthorName` | `string` | Author/translator name |
| `Language` | `string` | Language (English, Urdu, Indonesian, ...) |
| `LanguageCode` | `string` | ISO 639-1 code (en, ur, id, ...) |
| `ApiIdentifier` | `string` | Source edition id (en.sahih) |
| `PackageId` | `string` | NuGet package containing the edition |
| `Direction` | `string` | Text direction (ltr, rtl) |
| `Type` | `string` | Type (translation, transliteration) |

### `AyahWithTranslations`

| Member | Type | Description |
|--------|------|-------------|
| `SurahNumber`, `AyahNumber` | `int` | Verse location |
| `Arabic` | `Ayah` | The Arabic Ayah with all metadata |
| `Translations` | `IReadOnlyList<TranslatedAyah>` | Translations in requested order |
| `GetTranslation(TranslationEdition)` | `TranslatedAyah?` | One edition, or null if not requested |

### `PagedResult<T>`

| Property | Type | Description |
|----------|------|-------------|
| `Items` | `IReadOnlyList<T>` | Items on this page |
| `PageNumber`, `PageSize` | `int` | The page requested |
| `TotalCount`, `TotalPages` | `int` | Totals across all pages |
| `HasPreviousPage`, `HasNextPage` | `bool` | Navigation helpers |

### `Ruku`

| Property | Type | Description |
|----------|------|-------------|
| `Number` | `int` | Ruku number (1-556) |
| `SurahNumber` | `int` | Surah |
| `NumberInSurah` | `int` | Position within the Surah |
| `StartAyah`, `EndAyah`, `AyahCount` | `int` | Verse span |

### `ReciterInfo`

| Property | Type | Description |
|----------|------|-------------|
| `Reciter` | `Reciter` | Enum value |
| `EnglishName`, `ArabicName` | `string` | Names |
| `Identifier` | `string` | CDN edition id (ar.alafasy) |
| `Bitrate` | `int` | MP3 bitrate (kbps) |
| `HasSurahAudio` | `bool` | Whole-Surah files available |

### `ReadingPlanDay`

| Property | Type | Description |
|----------|------|-------------|
| `Day` | `int` | Day number |
| `StartPage`, `EndPage`, `PageCount` | `int` | Mushaf pages |
| `StartSurah`, `StartAyah`, `EndSurah`, `EndAyah` | `int` | First and last verse |
| `AyahCount` | `int` | Verses that day |

### `TranslationSearchResult`

| Property | Type | Description |
|----------|------|-------------|
| `SurahNumber` | `int` | Surah number |
| `AyahNumber` | `int` | Ayah number |
| `Text` | `string` | Full translated text |
| `SurahName` | `string` | Surah English name |
| `MatchedText` | `string` | The matched text |
| `Edition` | `TranslationEdition` | Translation edition |

### `Juz`

| Property | Type | Description |
|----------|------|-------------|
| `Number` | `int` | Juz number (1-30) |
| `StartSurah` | `int` | Starting Surah |
| `StartAyah` | `int` | Starting Ayah |
| `EndSurah` | `int` | Ending Surah |
| `EndAyah` | `int` | Ending Ayah |
| `ArabicName` | `string` | First words of Juz |

### `Manzil`

| Property | Type | Description |
|----------|------|-------------|
| `Number` | `int` | Manzil number (1-7) |
| `StartSurah` | `int` | Starting Surah |
| `StartAyah` | `int` | Starting Ayah |
| `EndSurah` | `int` | Ending Surah |
| `EndAyah` | `int` | Ending Ayah |

### `SajdaVerse`

| Property | Type | Description |
|----------|------|-------------|
| `Number` | `int` | Sajda number (1-15) |
| `SurahNumber` | `int` | Surah number |
| `AyahNumber` | `int` | Ayah number |
| `Type` | `SajdaType` | Obligatory or Recommended |

### `SearchResult`

| Property | Type | Description |
|----------|------|-------------|
| `SurahNumber` | `int` | Surah number |
| `AyahNumber` | `int` | Ayah number |
| `Text` | `string` | Full Ayah text |
| `SurahName` | `string` | Surah English name |
| `MatchedText` | `string` | The matched text |

### `VerseReference`

| Property | Type | Description |
|----------|------|-------------|
| `SurahNumber` | `int` | Surah number (1-114) |
| `AyahNumber` | `int` | Starting Ayah number |
| `EndAyahNumber` | `int?` | Ending Ayah (null for single verse) |
| `IsRange` | `bool` | Whether it's a range reference |

| Static Method | Returns | Description |
|---------------|---------|-------------|
| `Parse(string)` | `VerseReference` | Parse "2:255" or "2:1-5" |
| `TryParse(string, out VerseReference?)` | `bool` | Try parse without exception |

### `MuqattaatSurah`

| Property | Type | Description |
|----------|------|-------------|
| `SurahNumber` | `int` | Surah number |
| `Letters` | `string` | English transliteration (e.g., "Alif Lam Mim") |
| `ArabicLetters` | `string` | Arabic letters (e.g., "الم") |

---

## Enums

### `ScriptType`

| Value | Description |
|-------|-------------|
| `Simple` | Plain Arabic without diacritics |
| `Uthmani` | Full Uthmani script with tashkeel |

### `RevelationType`

| Value | Description |
|-------|-------------|
| `Meccan` | Revealed in Mecca |
| `Medinan` | Revealed in Medina |

### `SajdaType`

| Value | Description |
|-------|-------------|
| `Obligatory` | Mandatory prostration |
| `Recommended` | Recommended prostration |

### `TranslationEdition`

| Value | Description |
|-------|-------------|
| `EnglishSaheehInternational` | Saheeh International (English) |
| `EnglishYusufAli` | Abdullah Yusuf Ali (English) |
| `EnglishPickthall` | Pickthall (English) |
| `EnglishClearQuran` | Talal Itani / Clear Quran (English) |
| `EnglishMaududi` | Abul Ala Maududi (English) |
| `EnglishTransliteration` | Transliteration (English) |
| `UrduJalandhry` | Fateh Muhammad Jalandhry (Urdu) |
| `UrduJunagarhi` | Muhammad Junagarhi (Urdu) |
| `UrduMaududi` | Abul Ala Maududi (Urdu) |
| `IndonesianMinistryOfReligiousAffairs` | Indonesian Ministry of Religious Affairs (`AlQuran.SDK.Translations.Indonesian`) |
| `TurkishDiyanet` | Diyanet İşleri (`AlQuran.SDK.Translations.Turkish`) |
| `BengaliMuhiuddinKhan` | Muhiuddin Khan (`AlQuran.SDK.Translations.Bengali`) |
| `FrenchHamidullah` | Muhammad Hamidullah (`AlQuran.SDK.Translations.French`) |
| `MalayBasmeih` | Abdullah Muhammad Basmeih (`AlQuran.SDK.Translations.Malay`) |
| `PersianMakarem` | Naser Makarem Shirazi (`AlQuran.SDK.Translations.Persian`) |
| `HindiFarooqKhan` | Suhel Farooq Khan and Saifur Rahman Nadwi (`AlQuran.SDK.Translations.Hindi`) |
| `SpanishCortes` | Julio Cortés (`AlQuran.SDK.Translations.Spanish`) |
| `GermanBubenheim` | A. S. F. Bubenheim and N. Elyas (`AlQuran.SDK.Translations.German`) |
| `RussianKuliev` | Elmir Kuliev (`AlQuran.SDK.Translations.Russian`) |

English editions are in `AlQuran.SDK.Translations.English`, Urdu in `AlQuran.SDK.Translations.Urdu`; the `AlQuran.SDK` package includes both.

### `Reciter`

`Alafasy`, `AbdulBasitAbdulSamad`, `AbdurrahmaanAsSudais`, `Husary`, `HusaryMujawwad`, `MaherAlMuaiqly`, `SaoodAshShuraym`, `AbuBakrAshShaatree`, `AhmedAlAjamy`, `HaniArRifai`, `Hudhaify`, `IbrahimAlAkhdar`, `MuhammadAyyoub`, `MuhammadJibreel`, `AbdullahBasfar`, `AymanSowaid`, `Parhizgar`.

### `SurahName`

Enum with all 114 Surah names (e.g., `SurahName.AlFatiha`, `SurahName.AlBaqarah`, ..., `SurahName.AnNas`).

---

## Extensions

### `ArabicTextExtensions`

| Method | Description |
|--------|-------------|
| `RemoveTashkeel(this string)` | Remove diacritical marks |
| `RemoveTashkeelWithMapping(this string, out Dictionary)` | Remove tashkeel with index mapping |
| `NormalizeAlef(this string)` | Normalize Alef forms |
| `NormalizeForSearch(this string)` | Full normalization for search |
| `HighlightMatch(this string, string, Func)` | Highlight matches |
| `IsTashkeelChar(char)` | Check if char is tashkeel |

---

## Exceptions

| Exception | Thrown When |
|-----------|------------|
| `SurahNotFoundException` | Invalid Surah number or name |
| `AyahNotFoundException` | Invalid Ayah number |
| `JuzNotFoundException` | Invalid Juz number |
| `TranslationNotFoundException` | Translation data not available |
