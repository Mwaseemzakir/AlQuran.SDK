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
