# AlQuran.Mcp

A [Model Context Protocol](https://modelcontextprotocol.io/) server that gives AI assistants exact, offline access to the Quran. When an assistant quotes a verse it gets the text from embedded data instead of its memory. Built on [AlQuran.SDK](https://www.nuget.org/packages/AlQuran.SDK).

## Use it

With the .NET 10 SDK or later, MCP clients can run the server straight from NuGet with `dnx`.

**VS Code / GitHub Copilot** (`.vscode/mcp.json`):

```json
{
  "servers": {
    "alquran": {
      "type": "stdio",
      "command": "dnx",
      "args": ["AlQuran.Mcp", "--yes"]
    }
  }
}
```

**Claude Desktop, Claude Code, and other clients** use the same command: `dnx AlQuran.Mcp --yes`.

You can also install it as a global tool and run `alquran-mcp`:

```shell
dotnet tool install --global AlQuran.Mcp
```

## Tools

| Tool | What it does |
| --- | --- |
| `get_verses` | Arabic text of a verse or range (up to 50 verses) with translations, Juz, page, and audio link |
| `get_surah` | Names, meaning, verse count, revelation type and order, Juz, and Ruku sections |
| `search_quran` | Arabic search (ignores diacritics) or translation search |
| `list_translations` | The 19 editions in 12 languages |
| `get_verse_of_the_day` | The same verse for everyone on a given date |
| `get_reading_plan` | Read the whole Quran in N days |
| `get_rabbana_duas` | The supplications that begin with "Rabbana" |
| `get_audio_urls` | MP3 recitation links for 17 reciters |
| `list_reciters` | Available reciters |

Translations can be named by edition (`EnglishYusufAli`), id (`en.yusufali`), language (`Urdu`), or code (`id`).

Example prompts:

- "Quote Ayat al-Kursi in Arabic with English and Urdu."
- "Find verses about patience and explain the context of the first one."
- "Make me a 30-day plan to finish the Quran in Ramadan."

Everything works offline except playing the audio links.

Translation text was retrieved from the [Al Quran Cloud API](https://alquran.cloud/api). See [THIRD-PARTY-NOTICES.md](https://github.com/Mwaseemzakir/AlQuran.SDK/blob/master/THIRD-PARTY-NOTICES.md).
