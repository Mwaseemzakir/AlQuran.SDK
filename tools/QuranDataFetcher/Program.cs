using System.IO.Compression;
using System.Net.Http.Json;
using System.Text.Encodings.Web;
using System.Text.Json;

/// <summary>
/// Fetches Quran text and translations from the alquran.cloud API and writes the gzip-compressed
/// JSON resources embedded by AlQuran.SDK.Core and the AlQuran.SDK.Translations.* packages.
///
/// Usage:
///   dotnet run --project tools/QuranDataFetcher               fetch only missing files
///   dotnet run --project tools/QuranDataFetcher -- --force    re-download everything
///   dotnet run --project tools/QuranDataFetcher -- en.sahih   fetch selected editions only
/// </summary>

var force = args.Contains("--force");
var selected = args.Where(a => !a.StartsWith("--", StringComparison.Ordinal)).ToHashSet(StringComparer.OrdinalIgnoreCase);

var httpClient = new HttpClient
{
    BaseAddress = new Uri("https://api.alquran.cloud/v1/"),
    Timeout = TimeSpan.FromMinutes(5)
};

var repoRoot = FindRepoRoot(AppContext.BaseDirectory);
var coreResources = Path.Combine(repoRoot, "src", "AlQuran.SDK.Core", "Data", "Resources");
var translationsRoot = Path.Combine(repoRoot, "src", "Translations");

Console.WriteLine("=== AlQuran Data Fetcher ===");
Console.WriteLine($"Repository: {repoRoot}");
Console.WriteLine();

Console.WriteLine("--- Arabic Script Editions ---");
await FetchArabicEdition("quran-simple", Path.Combine(coreResources, "quran_simple.json.gz"));
await FetchArabicEdition("quran-uthmani", Path.Combine(coreResources, "quran_uthmani.json.gz"));

Console.WriteLine();
Console.WriteLine("--- Translation Editions ---");

// Keep in sync with src/AlQuran.SDK.Core/Data/TranslationCatalog.cs
var translationEditions = new (string ApiId, string Package, string Resource)[]
{
    ("en.sahih",           "English",    "en_sahih"),
    ("en.yusufali",        "English",    "en_yusufali"),
    ("en.pickthall",       "English",    "en_pickthall"),
    ("en.itani",           "English",    "en_itani"),
    ("en.maududi",         "English",    "en_maududi"),
    ("en.transliteration", "English",    "en_transliteration"),
    ("ur.jalandhry",       "Urdu",       "ur_jalandhry"),
    ("ur.junagarhi",       "Urdu",       "ur_junagarhi"),
    ("ur.maududi",         "Urdu",       "ur_maududi"),
    ("id.indonesian",      "Indonesian", "id_indonesian"),
    ("tr.diyanet",         "Turkish",    "tr_diyanet"),
    ("bn.bengali",         "Bengali",    "bn_bengali"),
    ("fr.hamidullah",      "French",     "fr_hamidullah"),
    ("ms.basmeih",         "Malay",      "ms_basmeih"),
    ("fa.makarem",         "Persian",    "fa_makarem"),
    ("hi.hindi",           "Hindi",      "hi_hindi"),
    ("es.cortes",          "Spanish",    "es_cortes"),
    ("de.bubenheim",       "German",     "de_bubenheim"),
    ("ru.kuliev",          "Russian",    "ru_kuliev"),
};

foreach (var (apiId, package, resource) in translationEditions)
{
    var output = Path.Combine(translationsRoot, $"AlQuran.SDK.Translations.{package}", "Resources", $"{resource}.json.gz");
    await FetchTranslation(apiId, output);
}

Console.WriteLine();
Console.WriteLine("Done. Rebuild the solution to embed the new resource files.");

bool ShouldFetch(string edition, string outputPath)
{
    if (selected.Count > 0 && !selected.Contains(edition))
        return false;

    if (File.Exists(outputPath) && !force && selected.Count == 0)
    {
        Console.WriteLine($"  {edition}: SKIPPED (exists). Use --force to re-download.");
        return false;
    }

    return true;
}

async Task<ApiResponse?> Download(string edition)
{
    Console.Write($"  {edition}: downloading...");
    var response = await httpClient.GetFromJsonAsync<ApiResponse>($"quran/{edition}");
    if (response?.Data?.Surahs == null || response.Data.Surahs.Count != 114)
    {
        Console.WriteLine(" ERROR: unexpected response.");
        return null;
    }

    return response;
}

async Task FetchArabicEdition(string edition, string outputPath)
{
    if (!ShouldFetch(edition, outputPath))
        return;

    var response = await Download(edition);
    if (response == null)
        return;

    var entries = response.Data.Surahs
        .SelectMany(s => s.Ayahs.Select(a => new AyahEntry
        {
            Surah = s.Number,
            Ayah = a.NumberInSurah,
            Text = Clean(a.Text),
            Juz = a.Juz,
            Page = a.Page,
            HizbQuarter = a.HizbQuarter,
            Ruku = a.Ruku,
            Manzil = a.Manzil
        }))
        .ToList();

    await WriteCompressedJson(outputPath, entries, entries.Count);
}

async Task FetchTranslation(string edition, string outputPath)
{
    if (!ShouldFetch(edition, outputPath))
        return;

    var response = await Download(edition);
    if (response == null)
        return;

    var entries = response.Data.Surahs
        .SelectMany(s => s.Ayahs.Select(a => new TranslationEntry
        {
            Surah = s.Number,
            Ayah = a.NumberInSurah,
            Text = Clean(a.Text)
        }))
        .ToList();

    await WriteCompressedJson(outputPath, entries, entries.Count);
}

async Task WriteCompressedJson<T>(string outputPath, T data, int count)
{
    if (count != 6236)
    {
        Console.WriteLine($" ERROR: expected 6236 Ayahs but received {count}. Nothing written.");
        return;
    }

    var jsonOptions = new JsonSerializerOptions
    {
        WriteIndented = false,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

    // GZipStream writes no timestamp, so identical input always produces identical bytes.
    await using (var file = File.Create(outputPath))
    await using (var gzip = new GZipStream(file, CompressionLevel.SmallestSize))
    {
        await JsonSerializer.SerializeAsync(gzip, data, jsonOptions);
    }

    Console.WriteLine($" written {Path.GetFileName(outputPath)} ({new FileInfo(outputPath).Length / 1024} KB, {count} Ayahs)");
}

// The API prefixes some texts with a byte-order mark, which must not become part of the Quran text.
static string Clean(string text) => text.Replace("\uFEFF", string.Empty).Trim();

static string FindRepoRoot(string start)
{
    var dir = new DirectoryInfo(start);
    while (dir != null && !File.Exists(Path.Combine(dir.FullName, "AlQuran.SDK.slnx")))
        dir = dir.Parent;

    return dir?.FullName ?? throw new InvalidOperationException("Could not find AlQuran.SDK.slnx above " + start);
}

record ApiResponse(ApiData Data);
record ApiData(List<ApiSurah> Surahs);
record ApiSurah(int Number, List<ApiAyah> Ayahs);
record ApiAyah(int NumberInSurah, string Text, int Juz, int Page, int HizbQuarter, int Ruku, int Manzil);

class AyahEntry
{
    public int Surah { get; set; }
    public int Ayah { get; set; }
    public string Text { get; set; } = "";
    public int Juz { get; set; }
    public int Page { get; set; }
    public int HizbQuarter { get; set; }
    public int Ruku { get; set; }
    public int Manzil { get; set; }
}

class TranslationEntry
{
    public int Surah { get; set; }
    public int Ayah { get; set; }
    public string Text { get; set; } = "";
}
