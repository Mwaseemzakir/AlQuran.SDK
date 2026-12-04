using AlQuran.SDK.Enums;
using AlQuran.SDK.Exceptions;
using AlQuran.SDK.Models;

namespace AlQuran.SDK;

public static partial class Quran
{
    #region Audio Recitation

    private const string AudioCdnBaseUrl = "https://cdn.islamic.network/quran/";

    // Bitrates verified against the CDN for every reciter (first and last Ayah).
    private static readonly ReciterInfo[] Reciters =
    {
        new(Reciter.Alafasy,              "Mishary Rashid Alafasy",      "مشاري العفاسي",             "ar.alafasy",            128, surahBitrate: 128),
        new(Reciter.AbdulBasitAbdulSamad, "Abdul Basit Abdul Samad",     "عبدالباسط عبدالصمد",        "ar.abdulsamad",         64),
        new(Reciter.AbdurrahmaanAsSudais, "Abdurrahmaan As-Sudais",      "عبدالرحمن السديس",          "ar.abdurrahmaansudais", 192),
        new(Reciter.Husary,               "Mahmoud Khalil Al-Husary",    "محمود خليل الحصري",         "ar.husary",             128),
        new(Reciter.HusaryMujawwad,       "Mahmoud Khalil Al-Husary (Mujawwad)", "محمود خليل الحصري (المجود)", "ar.husarymujawwad", 128),
        new(Reciter.MaherAlMuaiqly,       "Maher Al Muaiqly",            "ماهر المعيقلي",             "ar.mahermuaiqly",       128),
        new(Reciter.SaoodAshShuraym,      "Saood Ash-Shuraym",           "سعود الشريم",               "ar.saoodshuraym",       64),
        new(Reciter.AbuBakrAshShaatree,   "Abu Bakr Ash-Shaatree",       "أبو بكر الشاطري",           "ar.shaatree",           128),
        new(Reciter.AhmedAlAjamy,         "Ahmed ibn Ali al-Ajamy",      "أحمد بن علي العجمي",        "ar.ahmedajamy",         128),
        new(Reciter.HaniArRifai,          "Hani Ar-Rifai",               "هاني الرفاعي",              "ar.hanirifai",          192),
        new(Reciter.Hudhaify,             "Ali Al-Hudhaify",             "علي بن عبدالرحمن الحذيفي",  "ar.hudhaify",           128),
        new(Reciter.IbrahimAlAkhdar,      "Ibrahim Al-Akhdar",           "إبراهيم الأخضر",            "ar.ibrahimakhbar",      32),
        new(Reciter.MuhammadAyyoub,       "Muhammad Ayyoub",             "محمد أيوب",                 "ar.muhammadayyoub",     128),
        new(Reciter.MuhammadJibreel,      "Muhammad Jibreel",            "محمد جبريل",                "ar.muhammadjibreel",    128),
        new(Reciter.AbdullahBasfar,       "Abdullah Basfar",             "عبد الله بصفر",             "ar.abdullahbasfar",     192, surahBitrate: 128),
        new(Reciter.AymanSowaid,          "Ayman Sowaid",                "أيمن سويد",                 "ar.aymanswoaid",        64),
        new(Reciter.Parhizgar,            "Shahriar Parhizgar",          "شهریار پرهیزگار",           "ar.parhizgar",          48),
    };

    /// <summary>
    /// Gets every reciter with recitation audio available.
    /// </summary>
    /// <returns>A list of reciter metadata.</returns>
    public static List<ReciterInfo> GetReciters()
    {
        return new List<ReciterInfo>(Reciters);
    }

    /// <summary>
    /// Gets the metadata for a reciter.
    /// </summary>
    /// <param name="reciter">The reciter.</param>
    /// <returns>The reciter metadata.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the reciter value is not defined.</exception>
    public static ReciterInfo GetReciter(Reciter reciter)
    {
        foreach (var info in Reciters)
        {
            if (info.Reciter == reciter)
                return info;
        }

        throw new ArgumentOutOfRangeException(nameof(reciter), $"Unknown reciter '{reciter}'.");
    }

    /// <summary>
    /// Gets the MP3 URL of a single Ayah's recitation. The URL points to the Islamic Network CDN,
    /// so playing it needs a network connection; building it does not.
    /// </summary>
    /// <param name="surahNumber">The Surah number (1-114).</param>
    /// <param name="ayahNumber">The Ayah number within the Surah.</param>
    /// <param name="reciter">The reciter (default: Mishary Rashid Alafasy).</param>
    /// <returns>An absolute HTTPS URL to an MP3 file.</returns>
    /// <exception cref="SurahNotFoundException">Thrown when the Surah number is invalid.</exception>
    /// <exception cref="AyahNotFoundException">Thrown when the Ayah number is invalid.</exception>
    public static string GetAudioUrl(int surahNumber, int ayahNumber, Reciter reciter = Reciter.Alafasy)
    {
        var info = GetReciter(reciter);
        var globalNumber = GetGlobalAyahNumber(surahNumber, ayahNumber);
        return $"{AudioCdnBaseUrl}audio/{info.Bitrate}/{info.Identifier}/{globalNumber}.mp3";
    }

    /// <summary>
    /// Gets the MP3 URL of a single Ayah's recitation from a verse reference such as "2:255".
    /// </summary>
    /// <param name="verseReference">A single-verse reference in "surah:ayah" format.</param>
    /// <param name="reciter">The reciter (default: Mishary Rashid Alafasy).</param>
    /// <returns>An absolute HTTPS URL to an MP3 file.</returns>
    public static string GetAudioUrl(string verseReference, Reciter reciter = Reciter.Alafasy)
    {
        var reference = ParseVerseReference(verseReference);
        return GetAudioUrl(reference.SurahNumber, reference.AyahNumber, reciter);
    }

    /// <summary>
    /// Gets the MP3 URLs for every Ayah of a Surah, in order. Useful for building a playlist.
    /// </summary>
    /// <param name="surahNumber">The Surah number (1-114).</param>
    /// <param name="reciter">The reciter (default: Mishary Rashid Alafasy).</param>
    /// <returns>One URL per Ayah.</returns>
    /// <exception cref="SurahNotFoundException">Thrown when the Surah number is invalid.</exception>
    public static List<string> GetAudioUrls(int surahNumber, Reciter reciter = Reciter.Alafasy)
    {
        var surah = GetSurah(surahNumber);
        var urls = new List<string>(surah.AyahCount);
        for (int ayah = 1; ayah <= surah.AyahCount; ayah++)
            urls.Add(GetAudioUrl(surahNumber, ayah, reciter));

        return urls;
    }

    /// <summary>
    /// Gets the MP3 URL of a whole Surah's recitation as one file. Only reciters whose
    /// <see cref="ReciterInfo.HasSurahAudio"/> is true have these files; for the others use
    /// <see cref="GetAudioUrls(int, Reciter)"/>.
    /// </summary>
    /// <param name="surahNumber">The Surah number (1-114).</param>
    /// <param name="reciter">The reciter (default: Mishary Rashid Alafasy).</param>
    /// <returns>An absolute HTTPS URL to an MP3 file.</returns>
    /// <exception cref="SurahNotFoundException">Thrown when the Surah number is invalid.</exception>
    /// <exception cref="NotSupportedException">Thrown when the reciter has no whole-Surah audio.</exception>
    public static string GetSurahAudioUrl(int surahNumber, Reciter reciter = Reciter.Alafasy)
    {
        if (!IsValidSurah(surahNumber))
            throw new SurahNotFoundException($"Surah with number {surahNumber} was not found. Valid range is 1-114.");

        var info = GetReciter(reciter);
        if (!info.HasSurahAudio)
            throw new NotSupportedException($"Whole-Surah audio is not available for {info.EnglishName}. Use GetAudioUrls for verse-by-verse audio.");

        return $"{AudioCdnBaseUrl}audio-surah/{info.SurahBitrate}/{info.Identifier}/{surahNumber}.mp3";
    }

    #endregion
}
