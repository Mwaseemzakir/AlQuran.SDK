using AlQuran.SDK.Data;
using AlQuran.SDK.Enums;
using AlQuran.SDK.Exceptions;
using FluentAssertions;

namespace AlQuran.SDK.Tests;

/// <summary>
/// Tests for the per-language translation packages and the APIs that combine or search several editions.
/// The test project references AlQuran.SDK.Translations.All, so every edition should be installed.
/// </summary>
public class TranslationPackageTests
{
    public static IEnumerable<object[]> AllEditions() =>
        Enum.GetValues(typeof(TranslationEdition)).Cast<TranslationEdition>().Select(e => new object[] { e });

    [Theory]
    [MemberData(nameof(AllEditions))]
    public void Every_Edition_Is_Installed_With_All_Ayahs(TranslationEdition edition)
    {
        Quran.IsTranslationAvailable(edition).Should().BeTrue();

        var total = Enumerable.Range(1, Quran.TotalSurahs).Sum(s => Quran.GetTranslations(s, edition).Count);
        total.Should().Be(Quran.TotalAyahs);
    }

    [Theory]
    [MemberData(nameof(AllEditions))]
    public void Every_Edition_Has_Catalog_Metadata_Naming_Its_Package(TranslationEdition edition)
    {
        var info = Quran.GetTranslationInfo(edition);

        info.PackageId.Should().Be($"AlQuran.SDK.Translations.{info.Language}");
        info.LanguageCode.Should().HaveLength(2);
        info.Direction.Should().BeOneOf("ltr", "rtl");
    }

    [Theory]
    [MemberData(nameof(AllEditions))]
    public void Translation_Text_Has_No_Byte_Order_Mark_Or_Empty_Verses(TranslationEdition edition)
    {
        var all = TranslationProvider.GetAllAyahs(edition);
        all.Should().OnlyContain(a => a.Text.Length > 0 && a.Text.IndexOf((char)0xFEFF) < 0);
    }

    [Fact]
    public void Arabic_Text_Has_No_Byte_Order_Mark()
    {
        Quran.GetAyah(1, 1).Text.Should().NotContain(((char)0xFEFF).ToString());
        Quran.GetAyah(1, 1, ScriptType.Simple).Text.Should().NotContain(((char)0xFEFF).ToString());
    }

    [Theory]
    [InlineData(TranslationEdition.IndonesianMinistryOfReligiousAffairs, "Allah")]
    [InlineData(TranslationEdition.TurkishDiyanet, "Allah")]
    [InlineData(TranslationEdition.FrenchHamidullah, "Allah")]
    [InlineData(TranslationEdition.GermanBubenheim, "Allah")]
    [InlineData(TranslationEdition.MalayBasmeih, "Allah")]
    [InlineData(TranslationEdition.SpanishCortes, "Alá")]
    public void New_Language_Editions_Are_Searchable(TranslationEdition edition, string term)
    {
        Quran.SearchTranslation(term, edition).Should().NotBeEmpty();
    }

    [Fact]
    public void Persian_Is_Right_To_Left()
    {
        Quran.GetTranslationInfo(TranslationEdition.PersianMakarem).Direction.Should().Be("rtl");
    }

    [Fact]
    public void GetInstalledTranslations_Returns_Every_Edition_When_All_Packages_Are_Referenced()
    {
        Quran.GetInstalledTranslations().Should().HaveCount(Quran.GetAvailableTranslations().Count);
    }

    [Fact]
    public void GetTranslationLanguages_Returns_Twelve_Distinct_Languages()
    {
        Quran.GetTranslationLanguages().Should().HaveCount(12).And.OnlyHaveUniqueItems()
            .And.Contain(new[] { "English", "Urdu", "Indonesian", "Turkish", "Bengali", "Russian" });
    }

    [Fact]
    public void Not_Available_Message_Names_The_Package_To_Install()
    {
        TranslationCatalog.NotAvailableMessage(TranslationEdition.TurkishDiyanet)
            .Should().Contain("dotnet add package AlQuran.SDK.Translations.Turkish");
    }

    [Fact]
    public void Missing_Translation_Assembly_Is_Reported_As_Not_Found()
    {
        ResourceLoader.FindAssembly("AlQuran.SDK.Translations.Klingon").Should().BeNull();
    }

    [Fact]
    public void GetTranslationInfo_Unknown_Edition_Throws()
    {
        FluentActions.Invoking(() => Quran.GetTranslationInfo((TranslationEdition)999)).Should().Throw<TranslationNotFoundException>();
    }

    [Fact]
    public void GetAyahWithTranslations_Returns_Arabic_And_Translations_In_Requested_Order()
    {
        var verse = Quran.GetAyahWithTranslations(2, 255, TranslationEdition.UrduJalandhry, TranslationEdition.EnglishSaheehInternational);

        verse.SurahNumber.Should().Be(2);
        verse.AyahNumber.Should().Be(255);
        verse.Arabic.Text.Should().Be(Quran.GetAyah(2, 255).Text);
        verse.Translations.Select(t => t.Edition).Should().Equal(TranslationEdition.UrduJalandhry, TranslationEdition.EnglishSaheehInternational);
        verse.GetTranslation(TranslationEdition.EnglishSaheehInternational)!.Text
            .Should().Be(Quran.GetTranslation(2, 255, TranslationEdition.EnglishSaheehInternational).Text);
        verse.GetTranslation(TranslationEdition.GermanBubenheim).Should().BeNull();
    }

    [Fact]
    public void GetAyahWithTranslations_No_Editions_Returns_Arabic_Only()
    {
        var verse = Quran.GetAyahWithTranslations(1, 1, ScriptType.Simple);
        verse.Translations.Should().BeEmpty();
        verse.Arabic.Text.Should().Be(Quran.GetAyah(1, 1, ScriptType.Simple).Text);
    }

    [Fact]
    public void GetAyahsWithTranslations_Returns_Whole_Surah()
    {
        var verses = Quran.GetAyahsWithTranslations(36, TranslationEdition.EnglishClearQuran, TranslationEdition.IndonesianMinistryOfReligiousAffairs);

        verses.Should().HaveCount(83);
        verses.Should().OnlyContain(v => v.Translations.Count == 2);
        verses.Select(v => v.AyahNumber).Should().Equal(Enumerable.Range(1, 83));
    }

    [Fact]
    public void GetAyahRangeWithTranslations_Returns_Range()
    {
        var verses = Quran.GetAyahRangeWithTranslations("2:1-5", TranslationEdition.EnglishSaheehInternational);
        verses.Select(v => v.AyahNumber).Should().Equal(1, 2, 3, 4, 5);
    }

    [Fact]
    public void Combined_Methods_Throw_For_Unknown_Edition()
    {
        FluentActions.Invoking(() => Quran.GetAyahWithTranslations(1, 1, (TranslationEdition)999)).Should().Throw<TranslationNotFoundException>();
        FluentActions.Invoking(() => Quran.GetAyahsWithTranslations(1, (TranslationEdition)999)).Should().Throw<TranslationNotFoundException>();
    }

    [Fact]
    public void SearchTranslations_Searches_Each_Edition_In_Order()
    {
        var results = Quran.SearchTranslations("Moses", TranslationEdition.EnglishSaheehInternational, TranslationEdition.EnglishPickthall);

        results.Should().NotBeEmpty();
        results.Select(r => r.Edition).Distinct().Should().Equal(TranslationEdition.EnglishSaheehInternational, TranslationEdition.EnglishPickthall);
        results.Count.Should().Be(
            Quran.SearchTranslation("Moses", TranslationEdition.EnglishSaheehInternational).Count +
            Quran.SearchTranslation("Moses", TranslationEdition.EnglishPickthall).Count);
    }

    [Fact]
    public void SearchAllTranslations_Finds_Matches_In_Several_Languages()
    {
        var results = Quran.SearchAllTranslations("Allah");
        results.Select(r => r.Edition).Distinct().Count().Should().BeGreaterThan(5);
    }

    [Fact]
    public void SearchTranslations_Empty_Term_Returns_Empty()
    {
        Quran.SearchTranslations(" ", TranslationEdition.EnglishSaheehInternational).Should().BeEmpty();
        Quran.SearchAllTranslations("").Should().BeEmpty();
    }

    [Theory]
    [InlineData("EnglishYusufAli", TranslationEdition.EnglishYusufAli)]
    [InlineData("englishyusufali", TranslationEdition.EnglishYusufAli)]
    [InlineData("en.pickthall", TranslationEdition.EnglishPickthall)]
    [InlineData("Urdu", TranslationEdition.UrduJalandhry)]
    [InlineData("tr", TranslationEdition.TurkishDiyanet)]
    [InlineData(" Indonesian ", TranslationEdition.IndonesianMinistryOfReligiousAffairs)]
    public void FindTranslation_Matches_Name_Identifier_Language_Or_Code(string query, TranslationEdition expected)
    {
        Quran.FindTranslation(query)!.Edition.Should().Be(expected);
    }

    [Theory]
    [InlineData("")]
    [InlineData("klingon")]
    public void FindTranslation_No_Match_Returns_Null(string query)
    {
        Quran.FindTranslation(query).Should().BeNull();
    }

    [Fact]
    public void IsInstalled_Agrees_With_IsAvailable_For_Every_Edition()
    {
        foreach (TranslationEdition edition in Enum.GetValues(typeof(TranslationEdition)))
            TranslationProvider.IsInstalled(edition).Should().Be(TranslationProvider.IsAvailable(edition), edition.ToString());

        TranslationProvider.IsInstalled((TranslationEdition)999).Should().BeFalse();
    }
}
