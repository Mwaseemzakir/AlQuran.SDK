# Changelog

All notable changes to AlQuran.SDK are documented in this file. The project follows [Semantic Versioning](https://semver.org/).

## Unreleased

## 1.2.0 - 2026-12-04

### Added

- **Per-language packages.** `AlQuran.SDK.Core` holds the `AlQuran.SDK.dll` assembly with Arabic text and metadata. Translations ship as `AlQuran.SDK.Translations.<Language>` packages, plus `AlQuran.SDK.Translations.All`. `AlQuran.SDK` is now a metapackage that installs Core + English + Urdu, so existing apps keep the same content and the same assembly.
- **Ten new languages:** Indonesian, Turkish, Bengali, French, Malay, Persian, Hindi, Spanish, German, and Russian (19 editions in 12 languages).
- **Audio recitation URLs** for 17 reciters: `GetAudioUrl`, `GetAudioUrls`, `GetSurahAudioUrl`, `GetReciters`, and the `Reciter` enum.
- **Arabic with translations in one call:** `GetAyahWithTranslations`, `GetAyahsWithTranslations`, `GetAyahRangeWithTranslations`, and `AyahWithTranslations`.
- **Ruku navigation:** `GetRuku`, `GetAllRukus`, `GetRukusBySurah`, `GetRukuNumber`, `GetAyahsByRuku`, `IsValidRuku`, `TotalRukus`, and the `Ruku` model.
- **Global Ayah numbering:** `Ayah.GlobalNumber`, `GetGlobalAyahNumber`, and `GetAyahByGlobalNumber`. `Ayah` also gains `Ruku` and `Manzil`.
- **Search:** `SearchPaged`, `SearchTranslationPaged`, `SearchTranslations`, `SearchAllTranslations`, and `PagedResult<T>`.
- **Translation discovery:** `GetInstalledTranslations`, `GetTranslationLanguages`, `GetTranslationInfo`, `FindTranslation`, and `TranslationInfo.LanguageCode`, `PackageId`, and `ApiIdentifier`.
- **Reading plans and duas:** `GetReadingPlan`, `GetReadingPlanAyahs`, `ReadingPlanDay`, and `GetRabbanaDuas`.
- **Dependency injection:** `IQuranService` and `QuranService` in Core, and `services.AddAlQuran()` in the new `AlQuran.SDK.Extensions.DependencyInjection` package.
- **Trimming and Native AOT:** Core is marked trimmable and AOT-compatible, and translation packages keep themselves in trimmed apps.
- **New tools:** the `AlQuran.Cli` .NET tool (`quran 2:255`), the `AlQuran.Mcp` MCP server for AI assistants, the `AlQuran.Templates` template pack (`dotnet new quran-api`), and a Blazor WebAssembly demo published to GitHub Pages.

### Changed

- Embedded data is gzip-compressed: about 3.4 MB instead of 16.8 MB, and about 600 KB for Core.
- Translation errors now name the package to install.

### Fixed

- Manzil boundaries now follow the traditional division (Surahs 1, 5, 10, 17, 26, 37, and 50) used by the source data. `GetManzil`, `GetAllManzils`, `GetManzilNumber`, and `GetAyahsByManzil` return different ranges than 1.1.
- Arabic search treats Alef Wasla (ٱ) as plain Alef, so plain-Alef queries such as `الرحمن` match the Uthmani text. `NormalizeAlef` and `NormalizeForSearch` include this change.
- Upstream corrections to ten English transliteration verses (for example, 50:19 previously held the transliteration of 50:21).

## 1.1.0 - 2026-08-27

### Added

- Search-focused NuGet title, description, and tags for offline Quran, .NET, C#, English, and Urdu queries.
- Package project and repository metadata.
- Portable symbol package and GitHub Source Link support.
- CI verification for pushes and pull requests.
- Tag-driven and manually dispatchable semantic-version release workflow.
- Runnable console sample.
- Third-party data source and attribution notices.

### Changed

- Reorganized the README around installation, differentiators, examples, documentation, package size, and data provenance.
- Corrected the repository license placeholder with the project copyright holder.

## [1.0.7](https://www.nuget.org/packages/AlQuran.SDK/1.0.7) - 2026-02-14

- Latest 1.0 package published to NuGet.
