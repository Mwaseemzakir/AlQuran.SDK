using AlQuran.SDK;
using AlQuran.SDK.Enums;
using AlQuran.SDK.Exceptions;

var builder = WebApplication.CreateBuilder(args);

// Registers IQuranService. The Quran text and translations are embedded, so no database or API key is needed.
builder.Services.AddAlQuran();

var app = builder.Build();

app.MapGet("/", () => Results.Redirect("/surahs"));

// All 114 Surahs.
app.MapGet("/surahs", (IQuranService quran) =>
    quran.GetAllSurahs().Select(s => new { s.Number, s.EnglishName, s.ArabicName, s.EnglishMeaning, s.AyahCount, RevelationType = s.RevelationType.ToString() }));

// One Surah with its verses: /surahs/36?translation=en.sahih
app.MapGet("/surahs/{number:int}", (int number, string[]? translation, IQuranService quran) => Handle(() =>
{
    var surah = quran.GetSurah(number);
    var verses = quran.GetAyahsWithTranslations(number, ResolveEditions(quran, translation));
    return Results.Ok(new { surah.Number, surah.EnglishName, surah.ArabicName, surah.EnglishMeaning, Verses = verses.Select(ToDto) });
}));

// A verse or range: /verses/2:255 or /verses/1:1-7?translation=en.sahih&translation=ur
app.MapGet("/verses/{reference}", (string reference, string[]? translation, IQuranService quran) => Handle(() =>
    Results.Ok(quran.GetAyahRangeWithTranslations(reference, ResolveEditions(quran, translation)).Select(ToDto))));

// Search Arabic (diacritics ignored) or a translation, one page at a time: /search?q=mercy&page=1
app.MapGet("/search", (string q, string? translation, int? page, int? pageSize, IQuranService quran) => Handle(() =>
{
    int pageNumber = page ?? 1, size = pageSize ?? 20;
    bool arabic = q.Any(c => c >= (char)0x0600 && c <= (char)0x06FF);

    return arabic
        ? Results.Ok(quran.SearchPaged(q, pageNumber, size))
        : Results.Ok(quran.SearchTranslationPaged(q, ResolveEditions(quran, translation is null ? null : new[] { translation })[0], pageNumber, size));
}));

app.MapGet("/verse-of-the-day", (string[]? translation, IQuranService quran) => Handle(() =>
{
    var ayah = quran.GetAyahOfTheDay();
    return Results.Ok(ToDto(quran.GetAyahWithTranslations(ayah.SurahNumber, ayah.AyahNumber, ResolveEditions(quran, translation))));
}));

app.MapGet("/reading-plan/{days:int}", (int days, IQuranService quran) => Handle(() => Results.Ok(quran.GetReadingPlan(days))));

app.MapGet("/translations", (IQuranService quran) => quran.GetInstalledTranslations()
    .Select(t => new { Id = t.ApiIdentifier, t.Language, t.Name, t.AuthorName, t.Direction }));

app.Run();

static TranslationEdition[] ResolveEditions(IQuranService quran, string[]? values)
{
    if (values is null || values.Length == 0)
        return new[] { TranslationEdition.EnglishSaheehInternational };

    return values
        .Select(v => quran.FindTranslation(v)?.Edition ?? throw new ArgumentException($"Unknown translation '{v}'. See /translations."))
        .ToArray();
}

static object ToDto(AlQuran.SDK.Models.AyahWithTranslations verse) => new
{
    Reference = $"{verse.SurahNumber}:{verse.AyahNumber}",
    Arabic = verse.Arabic.Text,
    verse.Arabic.Juz,
    verse.Arabic.Page,
    Translations = verse.Translations.Select(t => new { Edition = t.Edition.ToString(), t.Text }),
    AudioUrl = Quran.GetAudioUrl(verse.SurahNumber, verse.AyahNumber)
};

// Turns invalid input into 400 and unknown Surahs or verses into 404.
static IResult Handle(Func<IResult> action)
{
    try
    {
        return action();
    }
    catch (Exception ex) when (ex is SurahNotFoundException or AyahNotFoundException)
    {
        return Results.NotFound(new { error = ex.Message });
    }
    catch (Exception ex) when (ex is ArgumentException or FormatException or TranslationNotFoundException)
    {
        return Results.BadRequest(new { error = ex.Message });
    }
}
