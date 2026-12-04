using System.Text;
using AlQuran.SDK;
using AlQuran.SDK.Enums;
using AlQuran.SDK.Models;

Console.OutputEncoding = Encoding.UTF8;

try
{
    return Run(args);
}
catch (Exception ex) when (ex is FormatException or ArgumentException or InvalidOperationException
                               or NotSupportedException or AlQuran.SDK.Exceptions.SurahNotFoundException
                               or AlQuran.SDK.Exceptions.AyahNotFoundException
                               or AlQuran.SDK.Exceptions.TranslationNotFoundException)
{
    Console.Error.WriteLine($"error: {ex.Message}");
    return 1;
}

static int Run(string[] args)
{
    var options = Options.Parse(args);
    if (options.Positional.Count == 0 || options.Positional[0] is "help" or "-h" or "--help")
    {
        PrintHelp();
        return 0;
    }

    var command = options.Positional[0].ToLowerInvariant();
    var rest = options.Positional.Skip(1).ToList();

    switch (command)
    {
        case "surah":
            ShowSurah(Require(rest, "surah <number|name>"), options);
            return 0;
        case "search":
            Search(string.Join(" ", rest), options);
            return 0;
        case "random":
            ShowVerses(new List<Ayah> { Quran.GetRandomAyah() }, options);
            return 0;
        case "today":
            ShowVerses(new List<Ayah> { Quran.GetAyahOfTheDay() }, options);
            return 0;
        case "audio":
            Audio(Require(rest, "audio <surah:ayah|surah>"), options);
            return 0;
        case "plan":
            Plan(int.Parse(Require(rest, "plan <days>")));
            return 0;
        case "duas":
            foreach (var dua in Quran.GetRabbanaDuas())
                ShowVerses(Quran.GetAyahRange(dua.ToString()), options);
            return 0;
        case "translations":
            foreach (var t in Quran.GetAvailableTranslations())
                Console.WriteLine($"{t.ApiIdentifier,-20} {t.Language,-11} {t.Name}");
            return 0;
        case "reciters":
            foreach (var r in Quran.GetReciters())
                Console.WriteLine($"{r.Reciter,-22} {r.EnglishName}");
            return 0;
        default:
            if (VerseReference.TryParse(command, out _))
            {
                ShowVerses(Quran.GetAyahRange(command), options);
                return 0;
            }

            Console.Error.WriteLine($"Unknown command '{command}'. Run 'quran help' for usage.");
            return 1;
    }
}

static string Require(List<string> values, string usage)
{
    return values.Count > 0 ? values[0] : throw new ArgumentException($"usage: quran {usage}");
}

static void ShowVerses(List<Ayah> ayahs, Options options)
{
    foreach (var ayah in ayahs)
    {
        var surah = Quran.GetSurah(ayah.SurahNumber);
        Console.WriteLine($"{surah.EnglishName} {ayah.SurahNumber}:{ayah.AyahNumber}  (Juz {ayah.Juz}, page {ayah.Page})");
        Console.WriteLine(Quran.GetAyah(ayah.SurahNumber, ayah.AyahNumber, options.Script).Text);

        foreach (var edition in options.Editions)
            Console.WriteLine($"  [{Quran.GetTranslationInfo(edition).Language}] {Quran.GetTranslation(ayah.SurahNumber, ayah.AyahNumber, edition).Text}");

        Console.WriteLine();
    }
}

static void ShowSurah(string value, Options options)
{
    var surah = int.TryParse(value, out var number) ? Quran.GetSurah(number) : Quran.GetSurah(value);
    Console.WriteLine($"{surah.Number}. {surah.EnglishName} ({surah.ArabicName}) - {surah.EnglishMeaning}");
    Console.WriteLine($"{surah.AyahCount} Ayahs, {surah.RevelationType}, revelation order {surah.RevelationOrder}, Juz {surah.JuzStart}-{surah.JuzEnd}, page {surah.PageStart}");
    Console.WriteLine();

    if (options.Full)
    {
        ShowVerses(Quran.GetAyahs(surah.Number), options);
        return;
    }

    foreach (var ruku in Quran.GetRukusBySurah(surah.Number))
        Console.WriteLine($"  Ruku {ruku.NumberInSurah}: Ayahs {ruku.StartAyah}-{ruku.EndAyah}");

    Console.WriteLine();
    Console.WriteLine($"Read it with: quran surah {surah.Number} --full");
}

static void Search(string term, Options options)
{
    if (string.IsNullOrWhiteSpace(term))
        throw new ArgumentException("usage: quran search <text>");

    bool arabic = term.Any(c => c >= (char)0x0600 && c <= (char)0x06FF);
    var references = arabic
        ? Quran.Search(term, ScriptType.Simple).Select(r => (r.SurahNumber, r.AyahNumber)).ToList()
        : Quran.SearchTranslation(term, options.Editions[0]).Select(r => (r.SurahNumber, r.AyahNumber)).ToList();

    Console.WriteLine($"{references.Count} result(s) for \"{term}\"{(references.Count > options.Limit ? $", showing {options.Limit} (use --limit)" : "")}");
    Console.WriteLine();

    ShowVerses(references.Take(options.Limit).Select(r => Quran.GetAyah(r.SurahNumber, r.AyahNumber)).ToList(), options);
}

static void Audio(string value, Options options)
{
    if (int.TryParse(value, out var surahNumber))
    {
        var info = Quran.GetReciter(options.Reciter);
        if (info.HasSurahAudio)
        {
            Console.WriteLine(Quran.GetSurahAudioUrl(surahNumber, options.Reciter));
            return;
        }

        foreach (var url in Quran.GetAudioUrls(surahNumber, options.Reciter))
            Console.WriteLine(url);
        return;
    }

    foreach (var ayah in Quran.GetAyahRange(value))
        Console.WriteLine(Quran.GetAudioUrl(ayah.SurahNumber, ayah.AyahNumber, options.Reciter));
}

static void Plan(int days)
{
    foreach (var day in Quran.GetReadingPlan(days))
    {
        var start = Quran.GetSurah(day.StartSurah).EnglishName;
        var end = Quran.GetSurah(day.EndSurah).EnglishName;
        Console.WriteLine($"Day {day.Day,3}: pages {day.StartPage,3}-{day.EndPage,-3}  {start} {day.StartSurah}:{day.StartAyah} to {end} {day.EndSurah}:{day.EndAyah}");
    }
}

static void PrintHelp()
{
    Console.WriteLine("""
        quran - read, search, and listen to the Quran offline

        Usage:
          quran 2:255                    show a verse (Arabic + English)
          quran 1:1-7 -t ur -t id        show a range with Urdu and Indonesian
          quran surah 36 [--full]        Surah details, or every verse with --full
          quran search mercy             search the English translation
          quran search الرحمن            search the Arabic text
          quran random | today           a random verse, or the verse of the day
          quran audio 2:255              MP3 link(s) for a verse, range, or Surah
          quran plan 30                  read the whole Quran in N days
          quran duas                     the Rabbana supplications
          quran translations | reciters  list available editions or reciters

        Options:
          -t, --translation <edition>    edition name, id (en.sahih), language (urdu), or code (tr).
                                         Repeat for several. Use -t none for Arabic only.
          -s, --simple                   Simple Arabic script instead of Uthmani
          -r, --reciter <name>           reciter for audio (see 'quran reciters')
          -n, --limit <count>            maximum search results to show (default 10)
        """);
}

sealed class Options
{
    public List<string> Positional { get; } = new();
    public List<TranslationEdition> Editions { get; } = new();
    public ScriptType Script { get; private set; } = ScriptType.Uthmani;
    public Reciter Reciter { get; private set; } = Reciter.Alafasy;
    public int Limit { get; private set; } = 10;
    public bool Full { get; private set; }

    public static Options Parse(string[] args)
    {
        var options = new Options();
        bool arabicOnly = false;

        for (int i = 0; i < args.Length; i++)
        {
            string Next() => i + 1 < args.Length ? args[++i] : throw new ArgumentException($"{args[i]} needs a value");

            switch (args[i])
            {
                case "-t" or "--translation":
                    var value = Next();
                    if (value.Equals("none", StringComparison.OrdinalIgnoreCase))
                    {
                        arabicOnly = true;
                        break;
                    }

                    var info = Quran.FindTranslation(value)
                        ?? throw new ArgumentException($"Unknown translation '{value}'. Run 'quran translations' to list them.");
                    options.Editions.Add(info.Edition);
                    break;
                case "-s" or "--simple":
                    options.Script = ScriptType.Simple;
                    break;
                case "-r" or "--reciter":
                    var name = Next();
                    options.Reciter = Enum.TryParse<Reciter>(name, ignoreCase: true, out var reciter)
                        ? reciter
                        : throw new ArgumentException($"Unknown reciter '{name}'. Run 'quran reciters' to list them.");
                    break;
                case "-n" or "--limit":
                    options.Limit = int.Parse(Next());
                    break;
                case "--full":
                    options.Full = true;
                    break;
                default:
                    options.Positional.Add(args[i]);
                    break;
            }
        }

        if (options.Editions.Count == 0 && !arabicOnly)
            options.Editions.Add(TranslationEdition.EnglishSaheehInternational);

        return options;
    }
}
