using AlQuran.SDK.Enums;
using AlQuran.SDK.Exceptions;
using FluentAssertions;

namespace AlQuran.SDK.Tests;

public class AudioTests
{
    [Fact]
    public void GetAudioUrl_Uses_Global_Ayah_Number_And_Reciter_Bitrate()
    {
        Quran.GetAudioUrl(2, 255).Should().Be("https://cdn.islamic.network/quran/audio/128/ar.alafasy/262.mp3");
        Quran.GetAudioUrl(1, 1, Reciter.AbdurrahmaanAsSudais).Should().Be("https://cdn.islamic.network/quran/audio/192/ar.abdurrahmaansudais/1.mp3");
    }

    [Fact]
    public void GetAudioUrl_From_Reference_Matches_Numeric_Overload()
    {
        Quran.GetAudioUrl("114:6", Reciter.Husary).Should().Be(Quran.GetAudioUrl(114, 6, Reciter.Husary));
    }

    [Fact]
    public void GetAudioUrl_Invalid_Ayah_Throws()
    {
        FluentActions.Invoking(() => Quran.GetAudioUrl(1, 8)).Should().Throw<AyahNotFoundException>();
        FluentActions.Invoking(() => Quran.GetAudioUrl(115, 1)).Should().Throw<SurahNotFoundException>();
    }

    [Fact]
    public void GetAudioUrls_Returns_One_Url_Per_Ayah()
    {
        var urls = Quran.GetAudioUrls(1);
        urls.Should().HaveCount(7);
        urls[6].Should().EndWith("/7.mp3");
    }

    [Fact]
    public void Every_Reciter_Enum_Value_Has_Metadata()
    {
        foreach (Reciter reciter in Enum.GetValues(typeof(Reciter)))
        {
            var info = Quran.GetReciter(reciter);
            info.Identifier.Should().StartWith("ar.");
            info.Bitrate.Should().BePositive();
            info.EnglishName.Should().NotBeNullOrWhiteSpace();
            info.ArabicName.Should().NotBeNullOrWhiteSpace();
        }

        Quran.GetReciters().Should().HaveCount(Enum.GetValues(typeof(Reciter)).Length);
        Quran.GetReciters().Select(r => r.Identifier).Should().OnlyHaveUniqueItems();
    }

    [Fact]
    public void GetSurahAudioUrl_Supported_Reciter_Returns_Url()
    {
        Quran.GetSurahAudioUrl(36).Should().Be("https://cdn.islamic.network/quran/audio-surah/128/ar.alafasy/36.mp3");
    }

    [Fact]
    public void GetSurahAudioUrl_Unsupported_Reciter_Throws()
    {
        Quran.GetReciter(Reciter.Husary).HasSurahAudio.Should().BeFalse();
        FluentActions.Invoking(() => Quran.GetSurahAudioUrl(1, Reciter.Husary)).Should().Throw<NotSupportedException>();
    }

    [Fact]
    public void GetReciter_Unknown_Value_Throws()
    {
        FluentActions.Invoking(() => Quran.GetReciter((Reciter)999)).Should().Throw<ArgumentOutOfRangeException>();
    }
}
