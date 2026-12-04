using AlQuran.SDK.Enums;
using FluentAssertions;

namespace AlQuran.SDK.Tests;

public class RukuAndGlobalNumberTests
{
    [Fact]
    public void GetAllRukus_Returns_556_In_Order()
    {
        var rukus = Quran.GetAllRukus();

        rukus.Should().HaveCount(Quran.TotalRukus);
        rukus.Select(r => r.Number).Should().Equal(Enumerable.Range(1, Quran.TotalRukus));
    }

    [Fact]
    public void Rukus_Cover_Every_Ayah_Exactly_Once()
    {
        Quran.GetAllRukus().Sum(r => r.AyahCount).Should().Be(Quran.TotalAyahs);
    }

    [Fact]
    public void Ruku_Count_Per_Surah_Matches_Surah_Metadata_Except_Where_Traditions_Differ()
    {
        // Surah.RukuCount follows the Indo-Pak Mushaf (558 Rukus). Ruku navigation follows the Tanzil
        // data (556 Rukus), which marks one fewer section in Al-Qasas (28) and Luqman (31).
        var differences = new Dictionary<int, int> { [28] = 8, [31] = 3 };

        foreach (var surah in Quran.GetAllSurahs())
        {
            var expected = differences.TryGetValue(surah.Number, out var count) ? count : surah.RukuCount;
            Quran.GetRukusBySurah(surah.Number).Should().HaveCount(expected, $"Surah {surah.Number}");
        }

        Quran.GetAllSurahs().Sum(s => s.RukuCount).Should().Be(558);
    }

    [Fact]
    public void Rukus_Within_A_Surah_Are_Contiguous_And_Numbered_From_One()
    {
        foreach (var surah in Quran.GetAllSurahs())
        {
            var rukus = Quran.GetRukusBySurah(surah.Number);
            rukus[0].StartAyah.Should().Be(1);
            rukus[rukus.Count - 1].EndAyah.Should().Be(surah.AyahCount);
            rukus.Select(r => r.NumberInSurah).Should().Equal(Enumerable.Range(1, rukus.Count));

            for (int i = 1; i < rukus.Count; i++)
                rukus[i].StartAyah.Should().Be(rukus[i - 1].EndAyah + 1);
        }
    }

    [Theory]
    [InlineData(1, 1, 1)]
    [InlineData(2, 255, 35)]
    [InlineData(114, 6, 556)]
    public void GetRukuNumber_Returns_Known_Values(int surah, int ayah, int expected)
    {
        Quran.GetRukuNumber(surah, ayah).Should().Be(expected);
        Quran.GetAyah(surah, ayah).Ruku.Should().Be(expected);
    }

    [Fact]
    public void GetRukuNumber_Invalid_Ayah_Returns_Zero()
    {
        Quran.GetRukuNumber(1, 99).Should().Be(0);
    }

    [Fact]
    public void GetAyahsByRuku_Returns_Ayahs_Of_That_Ruku_In_Both_Scripts()
    {
        var uthmani = Quran.GetAyahsByRuku(35);
        var simple = Quran.GetAyahsByRuku(35, ScriptType.Simple);

        uthmani.Should().NotBeEmpty().And.OnlyContain(a => a.Ruku == 35);
        simple.Select(a => (a.SurahNumber, a.AyahNumber)).Should().Equal(uthmani.Select(a => (a.SurahNumber, a.AyahNumber)));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(557)]
    public void Invalid_Ruku_Number_Throws(int number)
    {
        Quran.IsValidRuku(number).Should().BeFalse();
        FluentActions.Invoking(() => Quran.GetRuku(number)).Should().Throw<ArgumentOutOfRangeException>();
        FluentActions.Invoking(() => Quran.GetAyahsByRuku(number)).Should().Throw<ArgumentOutOfRangeException>();
    }

    [Fact]
    public void Ayah_Manzil_Matches_Manzil_Metadata()
    {
        for (int surah = 1; surah <= Quran.TotalSurahs; surah++)
        {
            foreach (var ayah in Quran.GetAyahs(surah))
                ayah.Manzil.Should().Be(Quran.GetManzilNumber(ayah.SurahNumber, ayah.AyahNumber), $"{ayah.SurahNumber}:{ayah.AyahNumber}");
        }
    }

    [Theory]
    [InlineData(1, 1, 1)]
    [InlineData(2, 1, 8)]
    [InlineData(2, 255, 262)]
    [InlineData(114, 6, 6236)]
    public void GetGlobalAyahNumber_Returns_Position_In_Quran(int surah, int ayah, int expected)
    {
        Quran.GetGlobalAyahNumber(surah, ayah).Should().Be(expected);
        Quran.GetAyah(surah, ayah).GlobalNumber.Should().Be(expected);
        Quran.GetAyah(surah, ayah, ScriptType.Simple).GlobalNumber.Should().Be(expected);
    }

    [Fact]
    public void GetAyahByGlobalNumber_Round_Trips_Every_Ayah()
    {
        for (int n = 1; n <= Quran.TotalAyahs; n++)
        {
            var ayah = Quran.GetAyahByGlobalNumber(n);
            Quran.GetGlobalAyahNumber(ayah.SurahNumber, ayah.AyahNumber).Should().Be(n);
        }
    }

    [Theory]
    [InlineData(0)]
    [InlineData(6237)]
    public void GetAyahByGlobalNumber_Out_Of_Range_Throws(int n)
    {
        FluentActions.Invoking(() => Quran.GetAyahByGlobalNumber(n)).Should().Throw<ArgumentOutOfRangeException>();
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(1, 8)]
    [InlineData(1, 0)]
    public void GetGlobalAyahNumber_Invalid_Input_Throws(int surah, int ayah)
    {
        FluentActions.Invoking(() => Quran.GetGlobalAyahNumber(surah, ayah)).Should().Throw<Exception>();
    }
}
