namespace AlQuran.SDK.Enums;

/// <summary>
/// Quran reciters with verse-by-verse recitation audio available from the Islamic Network CDN.
/// Use <see cref="Quran.GetAudioUrl(int, int, Reciter)"/> to build a playable MP3 URL.
/// </summary>
public enum Reciter
{
    /// <summary>Mishary Rashid Alafasy (مشاري العفاسي).</summary>
    Alafasy = 1,

    /// <summary>Abdul Basit Abdul Samad (عبدالباسط عبدالصمد), murattal.</summary>
    AbdulBasitAbdulSamad = 2,

    /// <summary>Abdurrahmaan As-Sudais (عبدالرحمن السديس).</summary>
    AbdurrahmaanAsSudais = 3,

    /// <summary>Mahmoud Khalil Al-Husary (محمود خليل الحصري), murattal.</summary>
    Husary = 4,

    /// <summary>Mahmoud Khalil Al-Husary (محمود خليل الحصري), mujawwad.</summary>
    HusaryMujawwad = 5,

    /// <summary>Maher Al Muaiqly (ماهر المعيقلي).</summary>
    MaherAlMuaiqly = 6,

    /// <summary>Saood Ash-Shuraym (سعود الشريم).</summary>
    SaoodAshShuraym = 7,

    /// <summary>Abu Bakr Ash-Shaatree (أبو بكر الشاطري).</summary>
    AbuBakrAshShaatree = 8,

    /// <summary>Ahmed ibn Ali al-Ajamy (أحمد بن علي العجمي).</summary>
    AhmedAlAjamy = 9,

    /// <summary>Hani Ar-Rifai (هاني الرفاعي).</summary>
    HaniArRifai = 10,

    /// <summary>Ali Al-Hudhaify (علي بن عبدالرحمن الحذيفي).</summary>
    Hudhaify = 11,

    /// <summary>Ibrahim Al-Akhdar (إبراهيم الأخضر).</summary>
    IbrahimAlAkhdar = 12,

    /// <summary>Muhammad Ayyoub (محمد أيوب).</summary>
    MuhammadAyyoub = 13,

    /// <summary>Muhammad Jibreel (محمد جبريل).</summary>
    MuhammadJibreel = 14,

    /// <summary>Abdullah Basfar (عبد الله بصفر).</summary>
    AbdullahBasfar = 15,

    /// <summary>Ayman Sowaid (أيمن سويد).</summary>
    AymanSowaid = 16,

    /// <summary>Shahriar Parhizgar (شهریار پرهیزگار).</summary>
    Parhizgar = 17,
}
