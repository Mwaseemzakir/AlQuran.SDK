# Releasing AlQuran.SDK

NuGet publishing is intentionally limited to explicit semantic-version tags or a manual workflow dispatch. Normal pushes to `master` only run CI.

## Tag-driven release

1. Update `<Version>` in `src/Directory.Build.props` (shared by every package). The publish workflow takes the version from the tag and writes it into `src/AlQuran.Mcp/.mcp/server.json` before packing, so that file does not need a manual update.
2. Move the relevant entries in `CHANGELOG.md` from `Unreleased` into a dated version section.
3. Run `dotnet test --configuration Release`.
4. Run `dotnet pack AlQuran.SDK.slnx --configuration Release --output nupkgs` and inspect the packages.
5. Commit and push the release changes.
6. Create and push a matching tag:

   ```shell
   git tag v1.2.0
   git push origin v1.2.0
   ```

The publish workflow validates the tag version, restores, builds, runs all tests, packs every package in the solution, publishes them, uploads the workflow artifacts, and creates a GitHub release.

## Packages

One release publishes all of these at the same version:

- `AlQuran.SDK` (metapackage: Core + English + Urdu) and `AlQuran.SDK.Core` (the `AlQuran.SDK.dll` assembly)
- `AlQuran.SDK.Translations.<Language>` for each language, and `AlQuran.SDK.Translations.All`
- `AlQuran.SDK.Extensions.DependencyInjection`
- `AlQuran.Cli`, `AlQuran.Mcp`, and `AlQuran.Templates`

`AlQuran.SDK.Core` keeps `AssemblyVersion` at `1.0.0.0` so code compiled against earlier 1.x versions keeps binding. Change it only in a major release.

## Translation data

`tools/QuranDataFetcher` downloads the Arabic text and every translation from the Al Quran Cloud API and writes the gzip-compressed resources:

```shell
dotnet run --project tools/QuranDataFetcher               # only missing files
dotnet run --project tools/QuranDataFetcher -- --force    # re-download everything
dotnet run --project tools/QuranDataFetcher -- tr.diyanet # selected editions
```

To add a language: add the edition to `TranslationEdition`, `TranslationCatalog`, and the fetcher's list; create `src/Translations/AlQuran.SDK.Translations.<Language>` (a `.csproj` and `README.md`, as in the other language folders); reference it from `AlQuran.SDK.Translations.All`; add it to the solution; then run the fetcher.

## Demo site

`.github/workflows/demo-pages.yml` publishes `samples/AlQuran.SDK.BlazorDemo` to GitHub Pages on pushes to `master`. Enable it once under **Settings > Pages > Build and deployment > Source: GitHub Actions**.

The repository must have a valid `NUGET_API_KEY` Actions secret before publishing.

## Manual release

Use the `Publish NuGet Package` workflow's **Run workflow** action and provide a semantic version such as `1.1.0`. A manual run publishes NuGet artifacts but does not create a Git tag or GitHub release.
