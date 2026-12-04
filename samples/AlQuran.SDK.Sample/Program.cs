using System.Text;
using AlQuran.SDK;
using AlQuran.SDK.Enums;

Console.OutputEncoding = Encoding.UTF8;

var fatiha = Quran.GetSurah(1);
Console.WriteLine($"{fatiha.EnglishName} ({fatiha.ArabicName}) - {fatiha.AyahCount} Ayahs");

var firstAyah = Quran.GetAyah(1, 1);
var english = Quran.GetTranslation(1, 1, TranslationEdition.EnglishSaheehInternational);

Console.WriteLine(firstAyah.Text);
Console.WriteLine(english.Text);

Console.WriteLine();
Console.WriteLine("First five Arabic search results:");

foreach (var result in Quran.Search("الله", ScriptType.Simple).Take(5))
{
    Console.WriteLine($"{result.SurahNumber}:{result.AyahNumber} {result.Text}");
}

Console.WriteLine();
Console.WriteLine("Ayat al-Kursi with English and Urdu:");

var verse = Quran.GetAyahWithTranslations(2, 255, TranslationEdition.EnglishSaheehInternational, TranslationEdition.UrduJalandhry);
Console.WriteLine(verse.Arabic.Text);
foreach (var translation in verse.Translations)
{
    Console.WriteLine($"  {translation.Edition}: {translation.Text}");
}

Console.WriteLine($"Ruku {verse.Arabic.Ruku}, Manzil {verse.Arabic.Manzil}, verse {verse.Arabic.GlobalNumber} of {Quran.TotalAyahs}");
Console.WriteLine($"Recitation: {Quran.GetAudioUrl(2, 255, Reciter.Alafasy)}");

Console.WriteLine();
Console.WriteLine("First page of an English search for \"mercy\":");

var page = Quran.SearchTranslationPaged("mercy", TranslationEdition.EnglishSaheehInternational, pageNumber: 1, pageSize: 3);
foreach (var result in page.Items)
{
    Console.WriteLine($"  {result.SurahNumber}:{result.AyahNumber} {result.Text}");
}

Console.WriteLine($"  ...page {page.PageNumber} of {page.TotalPages} ({page.TotalCount} results)");

Console.WriteLine();
Console.WriteLine("The first three days of a 30-day reading plan:");

foreach (var day in Quran.GetReadingPlan(30).Take(3))
{
    Console.WriteLine($"  {day}");
}

Console.WriteLine();
Console.WriteLine("Installed translations:");

foreach (var info in Quran.GetInstalledTranslations())
{
    Console.WriteLine($"  {info.Language}: {info.Name} ({info.PackageId})");
}
