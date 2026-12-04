using AlQuran.SDK.Enums;

namespace AlQuran.SDK.Models;

/// <summary>
/// An Ayah's Arabic text together with one or more translations: the shape most Quran screens display.
/// </summary>
public sealed class AyahWithTranslations
{
    /// <summary>
    /// The Surah (chapter) number (1-114).
    /// </summary>
    public int SurahNumber => Arabic.SurahNumber;

    /// <summary>
    /// The Ayah (verse) number within the Surah.
    /// </summary>
    public int AyahNumber => Arabic.AyahNumber;

    /// <summary>
    /// The Arabic Ayah, including its Juz, page, Ruku, and other metadata.
    /// </summary>
    public Ayah Arabic { get; }

    /// <summary>
    /// The translations, in the order the editions were requested.
    /// </summary>
    public IReadOnlyList<TranslatedAyah> Translations { get; }

    internal AyahWithTranslations(Ayah arabic, IReadOnlyList<TranslatedAyah> translations)
    {
        Arabic = arabic;
        Translations = translations;
    }

    /// <summary>
    /// Gets the translation for an edition, or null if that edition was not requested.
    /// </summary>
    /// <param name="edition">The translation edition.</param>
    /// <returns>The translated Ayah, or null.</returns>
    public TranslatedAyah? GetTranslation(TranslationEdition edition)
    {
        foreach (var translation in Translations)
        {
            if (translation.Edition == edition)
                return translation;
        }

        return null;
    }

    /// <inheritdoc />
    public override string ToString() => $"[{SurahNumber}:{AyahNumber}] {Arabic.Text} ({Translations.Count} translations)";
}
