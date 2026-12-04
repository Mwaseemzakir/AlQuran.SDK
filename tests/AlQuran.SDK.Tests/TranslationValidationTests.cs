using AlQuran.SDK;
using AlQuran.SDK.Data;
using AlQuran.SDK.Enums;
using AlQuran.SDK.Exceptions;
using AlQuran.SDK.Models;
using FluentAssertions;

namespace AlQuran.SDK.Tests;

/// <summary>
/// Tests for translation input validation (unknown editions, invalid Surahs, empty search terms),
/// <see cref="TranslationInfo"/> metadata, and the internal <see cref="TranslationProvider"/>.
/// </summary>
public class TranslationValidationTests
{
    private const TranslationEdition UnknownEdition = (TranslationEdition)999;
    private const TranslationEdition Sahih = TranslationEdition.EnglishSaheehInternational;

    #region Unknown Edition

    [Fact]
    public void IsTranslationAvailable_UnknownEdition_Returns_False()
    {
        Quran.IsTranslationAvailable(UnknownEdition).Should().BeFalse();
    }

    [Fact]
    public void GetTranslation_UnknownEdition_Throws_TranslationNotFound()
    {
        var act = () => Quran.GetTranslation(1, 1, UnknownEdition);
        act.Should().Throw<TranslationNotFoundException>().WithMessage("*999*");
    }

    [Fact]
    public void GetTranslation_BySurahName_UnknownEdition_Throws_TranslationNotFound()
    {
        var act = () => Quran.GetTranslation(SurahName.AlFatiha, 1, UnknownEdition);
        act.Should().Throw<TranslationNotFoundException>();
    }

    [Fact]
    public void GetTranslations_UnknownEdition_Throws_TranslationNotFound()
    {
        var act = () => Quran.GetTranslations(1, UnknownEdition);
        act.Should().Throw<TranslationNotFoundException>();
    }

    [Fact]
    public void GetTranslations_BySurahName_UnknownEdition_Throws_TranslationNotFound()
    {
        var act = () => Quran.GetTranslations(SurahName.AlFatiha, UnknownEdition);
        act.Should().Throw<TranslationNotFoundException>();
    }

    [Fact]
    public void GetTranslations_Range_UnknownEdition_Throws_TranslationNotFound()
    {
        var act = () => Quran.GetTranslations(1, 1, 7, UnknownEdition);
        act.Should().Throw<TranslationNotFoundException>();
    }

    [Fact]
    public void SearchTranslation_UnknownEdition_Throws_TranslationNotFound()
    {
        var act = () => Quran.SearchTranslation("God", UnknownEdition);
        act.Should().Throw<TranslationNotFoundException>();
    }

    [Fact]
    public void SearchTranslation_InSurah_UnknownEdition_Throws_TranslationNotFound()
    {
        var act = () => Quran.SearchTranslation("God", 1, UnknownEdition);
        act.Should().Throw<TranslationNotFoundException>();
    }

    [Fact]
    public void SearchTranslation_BySurahName_UnknownEdition_Throws_TranslationNotFound()
    {
        var act = () => Quran.SearchTranslation("God", SurahName.AlFatiha, UnknownEdition);
        act.Should().Throw<TranslationNotFoundException>();
    }

    [Fact]
    public void SearchTranslation_EmptyTerm_UnknownEdition_Returns_Empty_Without_Throwing()
    {
        // The empty-term guard runs before the edition check.
        Quran.SearchTranslation("", UnknownEdition).Should().BeEmpty();
        Quran.SearchTranslation("  ", 1, UnknownEdition).Should().BeEmpty();
    }

    #endregion

    #region Invalid Surah

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(115)]
    public void GetTranslations_Range_InvalidSurah_Throws_SurahNotFound(int surah)
    {
        var act = () => Quran.GetTranslations(surah, 1, 5, Sahih);
        act.Should().Throw<SurahNotFoundException>();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(115)]
    public void GetTranslation_InvalidSurah_Throws_Before_Edition_Check(int surah)
    {
        // Surah validation takes priority over edition availability.
        var act = () => Quran.GetTranslation(surah, 1, UnknownEdition);
        act.Should().Throw<SurahNotFoundException>();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(115)]
    public void SearchTranslation_InSurah_InvalidSurah_Throws_SurahNotFound(int surah)
    {
        var act = () => Quran.SearchTranslation("God", surah, Sahih);
        act.Should().Throw<SurahNotFoundException>();
    }

    [Fact]
    public void GetTranslation_AyahZero_Throws_AyahNotFound()
    {
        var act = () => Quran.GetTranslation(1, 0, Sahih);
        act.Should().Throw<AyahNotFoundException>();
    }

    [Fact]
    public void GetTranslation_AyahJustPastEnd_Throws_AyahNotFound()
    {
        var act = () => Quran.GetTranslation(1, 8, Sahih);
        act.Should().Throw<AyahNotFoundException>();
    }

    #endregion

    #region GetTranslations (range) boundaries

    [Fact]
    public void GetTranslations_Range_StartGreaterThanEnd_Returns_Empty()
    {
        Quran.GetTranslations(2, 10, 5, Sahih).Should().BeEmpty();
    }

    [Fact]
    public void GetTranslations_Range_BeyondSurahEnd_Is_Clamped()
    {
        var result = Quran.GetTranslations(1, 5, 100, Sahih);
        result.Select(a => a.AyahNumber).Should().Equal(5, 6, 7);
    }

    [Fact]
    public void GetTranslations_Range_Returns_Requested_Edition_And_Surah()
    {
        var result = Quran.GetTranslations(2, 1, 5, TranslationEdition.UrduJalandhry);
        result.Should().HaveCount(5);
        result.Should().AllSatisfy(a =>
        {
            a.SurahNumber.Should().Be(2);
            a.Edition.Should().Be(TranslationEdition.UrduJalandhry);
        });
    }

    #endregion

    #region SearchTranslation (in Surah) edge cases

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void SearchTranslation_InSurah_EmptyTerm_Returns_Empty(string? term)
    {
        Quran.SearchTranslation(term!, 1, Sahih).Should().BeEmpty();
    }

    [Fact]
    public void SearchTranslation_InSurah_Results_Are_Limited_To_That_Surah()
    {
        var results = Quran.SearchTranslation("Allah", 2, Sahih);
        results.Should().NotBeEmpty();
        results.Should().AllSatisfy(r =>
        {
            r.SurahNumber.Should().Be(2);
            r.SurahName.Should().Be(Quran.GetSurah(2).EnglishName);
            r.Edition.Should().Be(Sahih);
            r.MatchedText.Should().Be("Allah");
        });
    }

    [Fact]
    public void SearchTranslation_InSurah_Is_Subset_Of_Global_Search()
    {
        var global = Quran.SearchTranslation("mercy", Sahih)
            .Where(r => r.SurahNumber == 7)
            .Select(r => r.AyahNumber);
        var inSurah = Quran.SearchTranslation("mercy", 7, Sahih)
            .Select(r => r.AyahNumber);

        inSurah.Should().Equal(global);
    }

    #endregion

    #region TranslationInfo

    [Fact]
    public void TranslationInfo_AuthorName_Is_Populated_For_All_Editions()
    {
        Quran.GetAvailableTranslations().Should().AllSatisfy(t =>
            t.AuthorName.Should().NotBeNullOrWhiteSpace());
    }

    [Fact]
    public void TranslationInfo_Pickthall_AuthorName_Differs_From_Name()
    {
        var info = Quran.GetAvailableTranslations()
            .Single(t => t.Edition == TranslationEdition.EnglishPickthall);

        info.Name.Should().Be("Mohammed Marmaduke Pickthall");
        info.AuthorName.Should().Be("Mohammed Marmaduke William Pickthall");
    }

    [Fact]
    public void TranslationInfo_ToString_Contains_Name_Language_And_Author()
    {
        var info = Quran.GetAvailableTranslations()
            .Single(t => t.Edition == TranslationEdition.EnglishClearQuran);

        info.ToString().Should().Be("Clear Quran - Talal Itani (English) - Talal Itani");
    }

    [Theory]
    [InlineData(TranslationEdition.EnglishSaheehInternational, "en.sahih", "en_sahih")]
    [InlineData(TranslationEdition.EnglishYusufAli, "en.yusufali", "en_yusufali")]
    [InlineData(TranslationEdition.EnglishPickthall, "en.pickthall", "en_pickthall")]
    [InlineData(TranslationEdition.EnglishClearQuran, "en.itani", "en_itani")]
    [InlineData(TranslationEdition.EnglishMaududi, "en.maududi", "en_maududi")]
    [InlineData(TranslationEdition.EnglishTransliteration, "en.transliteration", "en_transliteration")]
    [InlineData(TranslationEdition.UrduJalandhry, "ur.jalandhry", "ur_jalandhry")]
    [InlineData(TranslationEdition.UrduJunagarhi, "ur.junagarhi", "ur_junagarhi")]
    [InlineData(TranslationEdition.UrduMaududi, "ur.maududi", "ur_maududi")]
    public void TranslationInfo_Internal_Identifiers_Are_Correct(TranslationEdition edition, string apiId, string resource)
    {
        var info = TranslationCatalog.GetInfo(edition);
        info.Should().NotBeNull();
        info!.ApiIdentifier.Should().Be(apiId);
        info.ResourceName.Should().Be(resource);
    }

    [Fact]
    public void TranslationCatalog_GetInfo_UnknownEdition_Returns_Null()
    {
        TranslationCatalog.GetInfo(UnknownEdition).Should().BeNull();
    }

    [Fact]
    public void TranslationCatalog_Editions_Are_Unique()
    {
        TranslationCatalog.AllTranslations.Select(t => t.Edition).Should().OnlyHaveUniqueItems();
        TranslationCatalog.AllTranslations.Select(t => t.ApiIdentifier).Should().OnlyHaveUniqueItems();
        TranslationCatalog.AllTranslations.Select(t => t.ResourceName).Should().OnlyHaveUniqueItems();
    }

    [Fact]
    public void TranslationCatalog_Covers_Every_Defined_Edition()
    {
        var catalogEditions = TranslationCatalog.AllTranslations.Select(t => t.Edition);
        catalogEditions.Should().BeEquivalentTo(Enum.GetValues<TranslationEdition>());
    }

    #endregion

    #region TranslationProvider (internal)

    [Fact]
    public void TranslationProvider_GetAllAyahs_Returns_Every_Ayah_In_Mushaf_Order()
    {
        var all = TranslationProvider.GetAllAyahs(Sahih);

        all.Should().HaveCount(Quran.TotalAyahs);
        all[0].SurahNumber.Should().Be(1);
        all[0].AyahNumber.Should().Be(1);
        all[^1].SurahNumber.Should().Be(114);
        all[^1].AyahNumber.Should().Be(6);
        all.Select(a => a.SurahNumber).Should().BeInAscendingOrder();
    }

    [Fact]
    public void TranslationProvider_GetAllAyahs_UnknownEdition_Returns_Empty()
    {
        TranslationProvider.GetAllAyahs(UnknownEdition).Should().BeEmpty();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(115)]
    public void TranslationProvider_GetAyah_MissingSurah_Returns_Null(int surah)
    {
        TranslationProvider.GetAyah(surah, 1, Sahih).Should().BeNull();
    }

    [Fact]
    public void TranslationProvider_GetAyah_UnknownEdition_Returns_Null()
    {
        TranslationProvider.GetAyah(1, 1, UnknownEdition).Should().BeNull();
    }

    [Fact]
    public void TranslationProvider_GetAyahsForSurah_MissingSurah_Returns_Empty()
    {
        TranslationProvider.GetAyahsForSurah(999, Sahih).Should().BeEmpty();
    }

    [Fact]
    public void TranslationProvider_IsAvailable_Matches_Public_Api()
    {
        foreach (var edition in Enum.GetValues<TranslationEdition>())
            TranslationProvider.IsAvailable(edition).Should().Be(Quran.IsTranslationAvailable(edition));
    }

    #endregion
}
