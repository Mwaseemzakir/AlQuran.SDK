# AlQuran.Cli

Read, search, and listen to the Quran from your terminal. Works offline, with Arabic text and translations in 12 languages. Built on [AlQuran.SDK](https://www.nuget.org/packages/AlQuran.SDK).

```shell
dotnet tool install --global AlQuran.Cli
quran 2:255
```

## Examples

```shell
quran 2:255                     # Ayat al-Kursi in Arabic with English
quran 1:1-7 -t urdu -t id       # Al-Fatiha with Urdu and Indonesian
quran surah 36                  # Surah Ya-Sin details and its Rukus
quran surah 112 --full          # every verse of Al-Ikhlas
quran search mercy -n 5         # search the English translation
quran search "mercy" -t fr      # search the French translation instead
quran search الرحمن             # search the Arabic text, ignoring diacritics
quran today                     # the verse of the day
quran audio 36 -r Husary        # MP3 links for a whole Surah
quran plan 30                   # read the whole Quran in 30 days
quran duas -t none              # the Rabbana supplications, Arabic only
quran translations              # list all 19 editions
```

`-t` accepts an edition name (`EnglishYusufAli`), a source id (`en.yusufali`), a language (`urdu`), or a language code (`tr`). Repeat it to show several translations.

Requires the .NET 8 runtime or later. Audio links need a network connection to play; everything else works offline.

Translation text was retrieved from the [Al Quran Cloud API](https://alquran.cloud/api). See [THIRD-PARTY-NOTICES.md](https://github.com/Mwaseemzakir/AlQuran.SDK/blob/master/THIRD-PARTY-NOTICES.md).
