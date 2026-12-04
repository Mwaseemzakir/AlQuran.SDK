using System.ComponentModel;
using System.Text.Encodings.Web;
using System.Text.Json;
using AlQuran.SDK;
using AlQuran.SDK.Enums;
using AlQuran.SDK.Models;
using ModelContextProtocol;
using ModelContextProtocol.Server;

namespace AlQuran.Mcp;

/// <summary>
/// MCP tools that expose AlQuran.SDK to AI assistants. Text comes from the embedded data, so answers
/// quote the Quran exactly instead of relying on the model's memory.
/// Every tool returns JSON text that it serializes itself, so Arabic is not escaped as \u sequences
/// (which would cost the model about six times the tokens).
/// </summary>
[McpServerToolType]
public static class QuranTools
{
    private const int MaxVerses = 50;
    private const char ArabicBlockStart = (char)0x0600;
    private const char ArabicBlockEnd = (char)0x06FF;

    private static readonly JsonSerializerOptions Json = new()
    {
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    [McpServerTool(Name = "get_verses", ReadOnly = true, Idempotent = true)]
    [Description("Gets the exact Arabic text of one verse or a range of verses, with translations, Juz, page, and a recitation audio link. Use this whenever you quote the Quran.")]
    public static string GetVerses(
        [Description("A verse reference such as \"2:255\" or a range in one Surah such as \"1:1-7\". At most 50 verses.")] string reference,
        [Description("Translations to include: edition names, ids such as \"en.sahih\", languages such as \"Urdu\", or codes such as \"id\". Defaults to English (Saheeh International).")] string[]? translations = null)
    {
        return Respond(() =>
        {
            var range = Quran.ParseVerseReference(reference);
            int count = (range.EndAyahNumber ?? range.AyahNumber) - range.AyahNumber + 1;
            if (count > MaxVerses)
                throw new ArgumentException($"The range has {count} verses; request at most {MaxVerses} at a time.");

            return Quran.GetAyahRangeWithTranslations(reference, ResolveEditions(translations)).Select(ToResult).ToList();
        });
    }

    [McpServerTool(Name = "get_surah", ReadOnly = true, Idempotent = true)]
    [Description("Gets details of a Surah (chapter): Arabic and English names, meaning, number of verses, Meccan or Medinan, revelation order, Juz, and its sections (Rukus).")]
    public static string GetSurah(
        [Description("The Surah number (1-114) or its transliterated name, for example \"Al-Kahf\".")] string surah)
    {
        return Respond(() =>
        {
            var info = int.TryParse(surah, out var number) ? Quran.GetSurah(number) : Quran.GetSurah(surah);
            return new SurahResult(
                info.Number,
                info.ArabicName,
                info.EnglishName,
                info.EnglishMeaning,
                info.AyahCount,
                info.RevelationType.ToString(),
                info.RevelationOrder,
                info.JuzStart,
                info.JuzEnd,
                info.PageStart,
                Quran.GetRukusBySurah(info.Number).Select(r => $"{info.Number}:{r.StartAyah}-{r.EndAyah}").ToList());
        });
    }

    [McpServerTool(Name = "search_quran", ReadOnly = true, Idempotent = true)]
    [Description("Searches the Quran. Arabic search terms search the Arabic text, ignoring diacritics; other terms search a translation. Returns matching verse references with their text.")]
    public static string SearchQuran(
        [Description("The word or phrase to find, in Arabic or in the translation's language.")] string query,
        [Description("The translation to search when the query is not Arabic: an edition name, id, language, or code. Defaults to English.")] string? translation = null,
        [Description("Maximum results to return (1-100, default 20).")] int limit = 20)
    {
        return Respond(() =>
        {
            limit = Math.Max(1, Math.Min(100, limit));
            bool arabic = query.Any(c => c >= ArabicBlockStart && c <= ArabicBlockEnd);

            if (arabic)
            {
                var results = Quran.Search(query, ScriptType.Simple);
                return new SearchResponse(results.Count, results.Take(limit)
                    .Select(r => new SearchHit($"{r.SurahNumber}:{r.AyahNumber}", r.SurahName, Quran.GetAyah(r.SurahNumber, r.AyahNumber).Text))
                    .ToList());
            }

            var edition = ResolveEditions(translation == null ? null : new[] { translation })[0];
            var matches = Quran.SearchTranslation(query, edition);
            return new SearchResponse(matches.Count, matches.Take(limit)
                .Select(r => new SearchHit($"{r.SurahNumber}:{r.AyahNumber}", r.SurahName, r.Text))
                .ToList());
        });
    }

    [McpServerTool(Name = "list_translations", ReadOnly = true, Idempotent = true)]
    [Description("Lists the available translation editions with their language, translator, and id.")]
    public static string ListTranslations()
    {
        return Respond(() => Quran.GetInstalledTranslations()
            .Select(t => new TranslationResult(t.ApiIdentifier, t.Language, t.Name, t.AuthorName, t.Direction))
            .ToList());
    }

    [McpServerTool(Name = "get_verse_of_the_day", ReadOnly = true, Idempotent = true)]
    [Description("Gets the verse of the day: the same verse for everyone on a given date.")]
    public static string GetVerseOfTheDay(
        [Description("Translations to include, as in get_verses. Defaults to English.")] string[]? translations = null)
    {
        return Respond(() =>
        {
            var ayah = Quran.GetAyahOfTheDay();
            return ToResult(Quran.GetAyahWithTranslations(ayah.SurahNumber, ayah.AyahNumber, ResolveEditions(translations)));
        });
    }

    [McpServerTool(Name = "get_reading_plan", ReadOnly = true, Idempotent = true)]
    [Description("Builds a plan to read the whole Quran in a number of days, by Mushaf page. For example 30 days for Ramadan.")]
    public static string GetReadingPlan(
        [Description("Number of days (1-604).")] int days)
    {
        return Respond(() => Quran.GetReadingPlan(days)
            .Select(d => $"Day {d.Day}: pages {d.StartPage}-{d.EndPage}, {d.StartSurah}:{d.StartAyah} to {d.EndSurah}:{d.EndAyah}")
            .ToList());
    }

    [McpServerTool(Name = "get_rabbana_duas", ReadOnly = true, Idempotent = true)]
    [Description("Gets the supplications in the Quran that begin with \"Rabbana\" (our Lord), with Arabic text and translations.")]
    public static string GetRabbanaDuas(
        [Description("Translations to include, as in get_verses. Defaults to English.")] string[]? translations = null)
    {
        return Respond(() =>
        {
            var editions = ResolveEditions(translations);
            return Quran.GetRabbanaDuas()
                .Select(d => Quran.GetAyahRangeWithTranslations(d.ToString(), editions).Select(ToResult).ToList())
                .ToList();
        });
    }

    [McpServerTool(Name = "get_audio_urls", ReadOnly = true, Idempotent = true)]
    [Description("Gets MP3 recitation links for a verse or range. Use list_reciters for reciter names.")]
    public static string GetAudioUrls(
        [Description("A verse reference such as \"2:255\" or a range such as \"1:1-7\".")] string reference,
        [Description("The reciter, for example \"Alafasy\" (default), \"Husary\", or \"AbdulBasitAbdulSamad\".")] string? reciter = null)
    {
        return Respond(() =>
        {
            var chosen = Reciter.Alafasy;
            if (reciter != null && !Enum.TryParse(reciter, ignoreCase: true, out chosen))
                throw new ArgumentException($"Unknown reciter '{reciter}'. Use list_reciters.");

            return Quran.GetAyahRange(reference).Select(a => Quran.GetAudioUrl(a.SurahNumber, a.AyahNumber, chosen)).ToList();
        });
    }

    [McpServerTool(Name = "list_reciters", ReadOnly = true, Idempotent = true)]
    [Description("Lists the reciters available for recitation audio.")]
    public static string ListReciters()
    {
        return Respond(() => Quran.GetReciters().Select(r => $"{r.Reciter}: {r.EnglishName} ({r.ArabicName})").ToList());
    }

    private static string Respond(Func<object> produce)
    {
        try
        {
            return JsonSerializer.Serialize(produce(), Json);
        }
        catch (Exception ex) when (ex is ArgumentException or FormatException or NotSupportedException
                                       or AlQuran.SDK.Exceptions.SurahNotFoundException
                                       or AlQuran.SDK.Exceptions.AyahNotFoundException
                                       or AlQuran.SDK.Exceptions.TranslationNotFoundException)
        {
            // McpException messages reach the client, so the model can correct its request.
            throw new McpException(ex.Message);
        }
    }

    private static TranslationEdition[] ResolveEditions(string[]? translations)
    {
        if (translations == null || translations.Length == 0)
            return new[] { TranslationEdition.EnglishSaheehInternational };

        return translations
            .Select(t => Quran.FindTranslation(t)?.Edition
                ?? throw new ArgumentException($"Unknown translation '{t}'. Use list_translations."))
            .ToArray();
    }

    private static VerseResult ToResult(AyahWithTranslations verse)
    {
        return new VerseResult(
            $"{verse.SurahNumber}:{verse.AyahNumber}",
            Quran.GetSurah(verse.SurahNumber).EnglishName,
            verse.Arabic.Text,
            verse.Translations.ToDictionary(t => Quran.GetTranslationInfo(t.Edition).Name, t => t.Text),
            verse.Arabic.Juz,
            verse.Arabic.Page,
            Quran.GetAudioUrl(verse.SurahNumber, verse.AyahNumber));
    }
}

public sealed record VerseResult(string Reference, string Surah, string Arabic, Dictionary<string, string> Translations, int Juz, int Page, string AudioUrl);

public sealed record SurahResult(int Number, string ArabicName, string EnglishName, string Meaning, int AyahCount, string RevelationType, int RevelationOrder, int JuzStart, int JuzEnd, int PageStart, List<string> Rukus);

public sealed record SearchResponse(int TotalMatches, List<SearchHit> Results);

public sealed record SearchHit(string Reference, string Surah, string Text);

public sealed record TranslationResult(string Id, string Language, string Name, string Translator, string Direction);
