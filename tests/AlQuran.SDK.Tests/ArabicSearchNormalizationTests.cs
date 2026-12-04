using AlQuran.SDK.Enums;
using AlQuran.SDK.Extensions;
using FluentAssertions;

namespace AlQuran.SDK.Tests;

/// <summary>
/// Uthmani script writes the definite article with Alef Wasla (U+0671), so searches typed with a plain
/// Alef must normalize it to find words such as "الرحمن".
/// </summary>
public class ArabicSearchNormalizationTests
{
    private const char AlefWasla = (char)0x0671;
    private const char PlainAlef = (char)0x0627;

    [Fact]
    public void NormalizeAlef_Replaces_Alef_Wasla()
    {
        $"{AlefWasla}ل".NormalizeAlef().Should().Be($"{PlainAlef}ل");
    }

    [Fact]
    public void Uthmani_Search_With_Plain_Alef_Finds_Definite_Article_Words()
    {
        var results = Quran.Search("الرحمن", ScriptType.Uthmani);

        results.Should().Contain(r => r.SurahNumber == 1 && r.AyahNumber == 1);
        results.Should().Contain(r => r.SurahNumber == 55 && r.AyahNumber == 1);
    }

    [Fact]
    public void Uthmani_And_Simple_Search_Find_Similar_Counts_For_A_Common_Word()
    {
        int uthmani = Quran.Search("الرحمن", ScriptType.Uthmani).Count;
        int simple = Quran.Search("الرحمن", ScriptType.Simple).Count;

        uthmani.Should().BeGreaterThan(0);
        uthmani.Should().BeCloseTo(simple, 5);
    }
}
