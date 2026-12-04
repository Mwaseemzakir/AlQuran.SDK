using AlQuran.SDK;
using AlQuran.SDK.Enums;
using FluentAssertions;

namespace AlQuran.SDK.Tests;

/// <summary>
/// The SDK caches its data internally. Every public method that returns a list must hand back
/// a copy, so a caller mutating the result cannot corrupt what later callers see.
/// </summary>
public class CollectionIsolationTests
{
    [Fact]
    public void GetAllSurahs_Mutation_Does_Not_Affect_Cache()
    {
        Quran.GetAllSurahs().Clear();
        Quran.GetAllSurahs().Should().HaveCount(Quran.TotalSurahs);
    }

    [Fact]
    public void GetAllJuz_Mutation_Does_Not_Affect_Cache()
    {
        Quran.GetAllJuz().Clear();
        Quran.GetAllJuz().Should().HaveCount(Quran.TotalJuz);
    }

    [Fact]
    public void GetAllSajdas_Mutation_Does_Not_Affect_Cache()
    {
        Quran.GetAllSajdas().Clear();
        Quran.GetAllSajdas().Should().HaveCount(Quran.TotalSajdas);
    }

    [Fact]
    public void GetAllManzils_Mutation_Does_Not_Affect_Cache()
    {
        Quran.GetAllManzils().Clear();
        Quran.GetAllManzils().Should().HaveCount(Quran.TotalManzils);
    }

    [Fact]
    public void GetMuqattaat_Mutation_Does_Not_Affect_Cache()
    {
        var expected = Quran.GetMuqattaat().Count;
        Quran.GetMuqattaat().Clear();
        Quran.GetMuqattaat().Should().HaveCount(expected);
    }

    [Fact]
    public void GetAvailableTranslations_Mutation_Does_Not_Affect_Cache()
    {
        var expected = Quran.GetAvailableTranslations().Count;
        Quran.GetAvailableTranslations().Clear();
        Quran.GetAvailableTranslations().Should().HaveCount(expected);
    }

    [Theory]
    [InlineData(ScriptType.Uthmani)]
    [InlineData(ScriptType.Simple)]
    public void GetAyahs_Mutation_Does_Not_Affect_Cache(ScriptType script)
    {
        Quran.GetAyahs(1, script).Clear();
        Quran.GetAyahs(1, script).Should().HaveCount(7);
        Quran.GetAyah(1, 1, script).Should().NotBeNull();
    }

    [Fact]
    public void GetAyahs_Range_Mutation_Does_Not_Affect_Cache()
    {
        Quran.GetAyahs(2, 1, 5).Clear();
        Quran.GetAyahs(2, 1, 5).Should().HaveCount(5);
        Quran.GetAyahs(2).Should().HaveCount(286);
    }

    [Fact]
    public void GetAyahsByPage_Mutation_Does_Not_Affect_Cache()
    {
        var expected = Quran.GetAyahsByPage(1).Count;
        Quran.GetAyahsByPage(1).Clear();
        Quran.GetAyahsByPage(1).Should().HaveCount(expected);
    }

    [Fact]
    public void GetAyahsByHizbQuarter_Mutation_Does_Not_Affect_Cache()
    {
        var expected = Quran.GetAyahsByHizbQuarter(1).Count;
        Quran.GetAyahsByHizbQuarter(1).Clear();
        Quran.GetAyahsByHizbQuarter(1).Should().HaveCount(expected);
    }

    [Fact]
    public void GetAyahsByManzil_Mutation_Does_Not_Affect_Cache()
    {
        var expected = Quran.GetAyahsByManzil(7).Count;
        Quran.GetAyahsByManzil(7).Clear();
        Quran.GetAyahsByManzil(7).Should().HaveCount(expected);
    }

    [Fact]
    public void GetTranslations_Mutation_Does_Not_Affect_Cache()
    {
        var edition = TranslationEdition.EnglishSaheehInternational;
        Quran.GetTranslations(1, edition).Clear();
        Quran.GetTranslations(1, edition).Should().HaveCount(7);
        Quran.GetTranslation(1, 7, edition).AyahNumber.Should().Be(7);
    }

    [Fact]
    public void GetTranslations_Range_Mutation_Does_Not_Affect_Cache()
    {
        var edition = TranslationEdition.UrduJunagarhi;
        Quran.GetTranslations(2, 1, 10, edition).Clear();
        Quran.GetTranslations(2, edition).Should().HaveCount(286);
    }

    [Fact]
    public void GetMeccanAndMedinanSurahs_Mutation_Does_Not_Affect_Cache()
    {
        var meccan = Quran.GetMeccanSurahs().Count;
        var medinan = Quran.GetMedinanSurahs().Count;

        Quran.GetMeccanSurahs().Clear();
        Quran.GetMedinanSurahs().Clear();

        Quran.GetMeccanSurahs().Should().HaveCount(meccan);
        Quran.GetMedinanSurahs().Should().HaveCount(medinan);
    }

    [Fact]
    public void GetSurahsByRevelationOrder_Mutation_Does_Not_Affect_GetAllSurahs_Order()
    {
        var byRevelation = Quran.GetSurahsByRevelationOrder();
        byRevelation.Reverse();

        Quran.GetAllSurahs().Select(s => s.Number).Should().BeInAscendingOrder();
        Quran.GetSurahsByRevelationOrder().Select(s => s.RevelationOrder).Should().BeInAscendingOrder();
    }

    [Fact]
    public void GetObligatoryAndRecommendedSajdas_Mutation_Does_Not_Affect_Cache()
    {
        var obligatory = Quran.GetObligatorySajdas().Count;
        var recommended = Quran.GetRecommendedSajdas().Count;

        Quran.GetObligatorySajdas().Clear();
        Quran.GetRecommendedSajdas().Clear();

        Quran.GetObligatorySajdas().Should().HaveCount(obligatory);
        Quran.GetRecommendedSajdas().Should().HaveCount(recommended);
        Quran.GetAllSajdas().Should().HaveCount(Quran.TotalSajdas);
    }
}
