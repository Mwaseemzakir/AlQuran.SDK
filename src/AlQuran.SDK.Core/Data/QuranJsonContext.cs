using System.Text.Json.Serialization;

namespace AlQuran.SDK.Data;

/// <summary>
/// Source-generated <see cref="JsonSerializerContext"/> for the embedded Quran text and translation
/// resource files. Using source generation instead of reflection-based (de)serialization avoids
/// building type metadata at runtime, which speeds up the first load of each script/edition.
/// </summary>
[JsonSourceGenerationOptions(PropertyNameCaseInsensitive = true)]
[JsonSerializable(typeof(List<QuranTextProvider.AyahEntry>))]
[JsonSerializable(typeof(List<TranslationProvider.TranslationEntry>))]
internal partial class QuranJsonContext : JsonSerializerContext
{
}
