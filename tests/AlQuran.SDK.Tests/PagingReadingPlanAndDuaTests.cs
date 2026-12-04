using AlQuran.SDK.Enums;
using AlQuran.SDK.Extensions;
using FluentAssertions;

namespace AlQuran.SDK.Tests;

public class PagingReadingPlanAndDuaTests
{
    #region Paged search

    [Fact]
    public void SearchPaged_Pages_Through_The_Full_Result_Set()
    {
        var all = Quran.Search("الله", ScriptType.Simple);
        var first = Quran.SearchPaged("الله", 1, 50, ScriptType.Simple);
        var second = Quran.SearchPaged("الله", 2, 50, ScriptType.Simple);

        first.TotalCount.Should().Be(all.Count);
        first.TotalPages.Should().Be((all.Count + 49) / 50);
        first.Items.Should().HaveCount(50);
        first.HasPreviousPage.Should().BeFalse();
        first.HasNextPage.Should().BeTrue();
        second.Items[0].SurahNumber.Should().Be(all[50].SurahNumber);
        second.Items[0].AyahNumber.Should().Be(all[50].AyahNumber);
    }

    [Fact]
    public void SearchPaged_Last_Page_Is_Partial_And_Beyond_Last_Is_Empty()
    {
        var total = Quran.Search("الله", ScriptType.Simple).Count;
        var pages = Quran.SearchPaged("الله", 1, 100, ScriptType.Simple).TotalPages;

        var last = Quran.SearchPaged("الله", pages, 100, ScriptType.Simple);
        last.Items.Should().HaveCount(total - (pages - 1) * 100);
        last.HasNextPage.Should().BeFalse();

        Quran.SearchPaged("الله", pages + 1, 100, ScriptType.Simple).Items.Should().BeEmpty();
    }

    [Fact]
    public void SearchPaged_No_Matches_Has_Zero_Pages()
    {
        var page = Quran.SearchPaged("zzzz", 1);
        page.TotalCount.Should().Be(0);
        page.TotalPages.Should().Be(0);
        page.HasNextPage.Should().BeFalse();
        page.HasPreviousPage.Should().BeFalse();
    }

    [Theory]
    [InlineData(0, 10)]
    [InlineData(1, 0)]
    [InlineData(1, 1001)]
    public void SearchPaged_Invalid_Paging_Throws(int pageNumber, int pageSize)
    {
        FluentActions.Invoking(() => Quran.SearchPaged("الله", pageNumber, pageSize)).Should().Throw<ArgumentOutOfRangeException>();
    }

    [Fact]
    public void SearchTranslationPaged_Returns_A_Page()
    {
        var page = Quran.SearchTranslationPaged("mercy", TranslationEdition.EnglishSaheehInternational, 1, 10);
        page.Items.Should().HaveCount(10);
        page.TotalCount.Should().Be(Quran.SearchTranslation("mercy", TranslationEdition.EnglishSaheehInternational).Count);
    }

    #endregion

    #region Reading plans

    [Theory]
    [InlineData(1)]
    [InlineData(7)]
    [InlineData(30)]
    [InlineData(365)]
    [InlineData(604)]
    public void GetReadingPlan_Covers_Every_Ayah_Once_In_Order(int days)
    {
        var plan = Quran.GetReadingPlan(days);

        plan.Should().HaveCount(days);
        plan.Sum(d => d.AyahCount).Should().Be(Quran.TotalAyahs);
        plan.Sum(d => d.PageCount).Should().Be(Quran.TotalPages);
        plan[0].StartSurah.Should().Be(1);
        plan[0].StartAyah.Should().Be(1);
        plan[days - 1].EndSurah.Should().Be(114);
        plan[days - 1].EndAyah.Should().Be(6);

        for (int i = 1; i < plan.Count; i++)
        {
            plan[i].StartPage.Should().Be(plan[i - 1].EndPage + 1);
            Quran.GetGlobalAyahNumber(plan[i].StartSurah, plan[i].StartAyah)
                .Should().Be(Quran.GetGlobalAyahNumber(plan[i - 1].EndSurah, plan[i - 1].EndAyah) + 1);
        }
    }

    [Fact]
    public void Thirty_Day_Plan_Reads_About_Twenty_Pages_A_Day()
    {
        Quran.GetReadingPlan(30).Should().OnlyContain(d => d.PageCount == 20 || d.PageCount == 21);
    }

    [Fact]
    public void GetReadingPlanAyahs_Returns_The_Days_Ayahs()
    {
        var day = Quran.GetReadingPlan(30)[0];
        var ayahs = Quran.GetReadingPlanAyahs(day);

        ayahs.Should().HaveCount(day.AyahCount);
        ayahs[0].SurahNumber.Should().Be(day.StartSurah);
        ayahs[ayahs.Count - 1].AyahNumber.Should().Be(day.EndAyah);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(605)]
    public void GetReadingPlan_Invalid_Days_Throws(int days)
    {
        FluentActions.Invoking(() => Quran.GetReadingPlan(days)).Should().Throw<ArgumentOutOfRangeException>();
    }

    #endregion

    #region Rabbana duas

    [Fact]
    public void GetRabbanaDuas_Every_Dua_Begins_A_Supplication_With_Rabbana()
    {
        var duas = Quran.GetRabbanaDuas();

        duas.Should().HaveCount(36);
        foreach (var dua in duas)
        {
            var firstAyah = Quran.GetAyah(dua.SurahNumber, dua.AyahNumber, ScriptType.Simple);
            firstAyah.Text.NormalizeForSearch().Should().Contain("ربنا", dua.ToString());
        }
    }

    [Fact]
    public void GetRabbanaDuas_Are_Valid_References_In_Mushaf_Order()
    {
        var duas = Quran.GetRabbanaDuas();

        duas.Select(d => Quran.GetGlobalAyahNumber(d.SurahNumber, d.AyahNumber)).Should().BeInAscendingOrder();
        foreach (var dua in duas)
            Quran.GetAyahRange(dua.ToString()).Should().NotBeEmpty();

        duas.Should().Contain(d => d.ToString() == "10:85-86");
    }

    #endregion
}
