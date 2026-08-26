# Releasing AlQuran.SDK

NuGet publishing is intentionally limited to explicit semantic-version tags or a manual workflow dispatch. Normal pushes to `master` only run CI.

## Tag-driven release

1. Update the version in `src/AlQuran.SDK/AlQuran.SDK.csproj`.
2. Move the relevant entries in `CHANGELOG.md` from `Unreleased` into a dated version section.
3. Run `dotnet test --configuration Release`.
4. Run `dotnet pack src/AlQuran.SDK/AlQuran.SDK.csproj --configuration Release` and inspect the package.
5. Commit and push the release changes.
6. Create and push a matching tag:

   ```shell
   git tag v1.1.0
   git push origin v1.1.0
   ```

The publish workflow validates the tag version, restores, builds, runs all tests, creates the NuGet and symbol packages, publishes them, uploads the workflow artifacts, and creates a GitHub release.

The repository must have a valid `NUGET_API_KEY` Actions secret before publishing.

## Manual release

Use the `Publish NuGet Package` workflow's **Run workflow** action and provide a semantic version such as `1.1.0`. A manual run publishes NuGet artifacts but does not create a Git tag or GitHub release.
