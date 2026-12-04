# Third-party data notices

AlQuran.SDK and its translation packages contain Quran text, transliteration, translation, and verse metadata that was retrieved from the [Al Quran Cloud API](https://alquran.cloud/api). The original AlQuran.SDK source code is MIT-licensed; that license does not grant ownership of third-party religious text or translations.

## Upstream service

- Provider: Islamic Network, Al Quran Cloud
- API: `https://api.alquran.cloud/v1/`
- Terms: [Al Quran Cloud Terms and Conditions](https://alquran.cloud/terms-and-conditions)

The upstream terms state that Quran text must not be altered or mixed with other material in a way that could be mistaken for Quran text. They also state that translations are contributed by their rights-holders or sourced from public-domain editions and ask republishers to attribute the translator. AlQuran.SDK preserves the source edition identifiers and translator attribution below.

## Bundled editions

| Resource | Al Quran Cloud edition | Attribution |
| --- | --- | --- |
| Uthmani Arabic | `quran-uthmani` | Al Quran Cloud upstream Quran text providers |
| Simple Arabic | `quran-simple` | Al Quran Cloud upstream Quran text providers |
| English | `en.sahih` | Saheeh International |
| English | `en.yusufali` | Abdullah Yusuf Ali |
| English | `en.pickthall` | Mohammed Marmaduke William Pickthall |
| English | `en.itani` | Talal Itani |
| English | `en.maududi` | Abul Ala Maududi |
| Transliteration | `en.transliteration` | English transliteration edition |
| Urdu | `ur.jalandhry` | Fateh Muhammad Jalandhry |
| Urdu | `ur.junagarhi` | Muhammad Junagarhi |
| Urdu | `ur.maududi` | Abul A'ala Maududi |
| Indonesian | `id.indonesian` | Indonesian Ministry of Religious Affairs |
| Turkish | `tr.diyanet` | Diyanet İşleri |
| Bengali | `bn.bengali` | Muhiuddin Khan |
| French | `fr.hamidullah` | Muhammad Hamidullah |
| Malay | `ms.basmeih` | Abdullah Muhammad Basmeih |
| Persian | `fa.makarem` | Naser Makarem Shirazi |
| Hindi | `hi.hindi` | Suhel Farooq Khan and Saifur Rahman Nadwi |
| Spanish | `es.cortes` | Julio Cortés |
| German | `de.bubenheim` | A. S. F. Bubenheim and N. Elyas |
| Russian | `ru.kuliev` | Elmir Kuliev |

Ruku and Manzil numbers come from the same Al Quran Cloud editions.

## Recitation audio

AlQuran.SDK does not bundle audio. `Quran.GetAudioUrl` and related methods build links to recitations hosted on the Islamic Network CDN (`https://cdn.islamic.network/quran/`), the audio source used by Al Quran Cloud. Rights in recitations remain with the reciters and their publishers; applications that play them should credit the reciter.

Copyright and other rights in individual translations remain with their respective rights-holders where applicable. Applications redistributing or displaying this data should retain translator attribution and review the upstream terms for their use case.
