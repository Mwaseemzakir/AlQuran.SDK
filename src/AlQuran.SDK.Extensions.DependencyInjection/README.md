# AlQuran.SDK.Extensions.DependencyInjection

Registers the offline [AlQuran.SDK](https://www.nuget.org/packages/AlQuran.SDK) API as an injectable `IQuranService` for ASP.NET Core, Blazor, .NET MAUI, worker services, and any app built on `Microsoft.Extensions.DependencyInjection`.

```shell
dotnet add package AlQuran.SDK
dotnet add package AlQuran.SDK.Extensions.DependencyInjection
```

## Register

```csharp
builder.Services.AddAlQuran();
```

`AddAlQuran()` registers `IQuranService` as a singleton. The service holds no state, so it is safe to share across requests and threads.

## Inject

```csharp
using AlQuran.SDK;
using AlQuran.SDK.Enums;

app.MapGet("/verses/{surah:int}/{ayah:int}", (int surah, int ayah, IQuranService quran) =>
{
    var verse = quran.GetAyahWithTranslations(surah, ayah, TranslationEdition.EnglishSaheehInternational);
    return new
    {
        verse.SurahNumber,
        verse.AyahNumber,
        Arabic = verse.Arabic.Text,
        English = verse.Translations[0].Text,
        Audio = quran.GetAudioUrl(surah, ayah)
    };
});
```

## Mock in tests

Every member of `IQuranService` mirrors a static `Quran` method, so you can substitute it with any mocking library:

```csharp
var quran = Substitute.For<IQuranService>();
quran.GetAyahOfTheDay().Returns(Quran.GetAyah(2, 255));
```

Register your test double before calling `AddAlQuran()` and it is kept, because `AddAlQuran()` only adds a registration when none exists.

Without dependency injection, use `QuranService.Instance` or the static `Quran` class directly.
