# AlQuran.Templates

`dotnet new` templates for building Quran apps with [AlQuran.SDK](https://www.nuget.org/packages/AlQuran.SDK).

```shell
dotnet new install AlQuran.Templates
dotnet new quran-api -n MyQuranApi
cd MyQuranApi
dotnet run
```

## quran-api

An ASP.NET Core minimal API that works offline, with no database or API key:

| Endpoint | Returns |
| --- | --- |
| `GET /surahs` | All 114 Surahs |
| `GET /surahs/36?translation=en.sahih` | A Surah with every verse |
| `GET /verses/2:255?translation=en.sahih&translation=ur` | A verse or range (`1:1-7`) with translations and audio link |
| `GET /search?q=mercy&page=1` | Paged search in Arabic or a translation |
| `GET /verse-of-the-day` | The verse of the day |
| `GET /reading-plan/30` | Read the whole Quran in N days |
| `GET /translations` | Installed translation editions |

Options: `--Framework net10.0` (default), `net9.0`, or `net8.0`.

The project references `AlQuran.SDK`, which includes English and Urdu. Add `AlQuran.SDK.Translations.Indonesian`, `.Turkish`, `.Bengali`, and others for more languages.
