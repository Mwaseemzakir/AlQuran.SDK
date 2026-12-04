using System.Reflection;
using AlQuran.SDK.Enums;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;

namespace AlQuran.SDK.Tests;

public class QuranServiceTests
{
    [Fact]
    public void IQuranService_Mirrors_Every_Public_Static_Quran_Method()
    {
        static string Signature(MethodInfo m) =>
            $"{m.ReturnType} {m.Name}({string.Join(",", m.GetParameters().Select(p => p.ParameterType))})";

        var staticMethods = typeof(Quran).GetMethods(BindingFlags.Public | BindingFlags.Static).Select(Signature);
        var serviceMethods = typeof(IQuranService).GetMethods().Select(Signature);

        serviceMethods.Should().BeEquivalentTo(staticMethods,
            "IQuranService must stay in sync with the static Quran API; regenerate it after adding a method");
    }

    [Fact]
    public void QuranService_Forwards_To_Static_Api()
    {
        IQuranService quran = QuranService.Instance;

        quran.GetAyah(2, 255).Should().BeSameAs(Quran.GetAyah(2, 255));
        quran.GetAudioUrl(1, 1).Should().Be(Quran.GetAudioUrl(1, 1));
        quran.GetTranslation(1, 1, TranslationEdition.EnglishSaheehInternational).Text
            .Should().Be(Quran.GetTranslation(1, 1, TranslationEdition.EnglishSaheehInternational).Text);
    }

    [Fact]
    public void AddAlQuran_Registers_A_Singleton()
    {
        using var provider = new ServiceCollection().AddAlQuran().BuildServiceProvider();

        var first = provider.GetRequiredService<IQuranService>();
        first.Should().BeSameAs(provider.GetRequiredService<IQuranService>());
        first.GetSurah(1).EnglishName.Should().Be("Al-Fatiha");
    }

    [Fact]
    public void AddAlQuran_Keeps_An_Existing_Registration()
    {
        var custom = new QuranService();
        var services = new ServiceCollection();
        services.AddSingleton<IQuranService>(custom);
        services.AddAlQuran().AddAlQuran();

        services.Count(d => d.ServiceType == typeof(IQuranService)).Should().Be(1);
        using var provider = services.BuildServiceProvider();
        provider.GetRequiredService<IQuranService>().Should().BeSameAs(custom);
    }

    [Fact]
    public void AddAlQuran_Null_Services_Throws()
    {
        FluentActions.Invoking(() => AlQuranServiceCollectionExtensions.AddAlQuran(null!)).Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void Core_Embeds_Only_Compressed_Arabic_Resources()
    {
        typeof(Quran).Assembly.GetManifestResourceNames().Should().BeEquivalentTo(
            "AlQuran.SDK.Data.Resources.quran_simple.json.gz",
            "AlQuran.SDK.Data.Resources.quran_uthmani.json.gz");
    }
}
