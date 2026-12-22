# Contributing

For a new provider or platform, open an issue first to agree on the approach.

1. Fork the repository and create a branch.
2. Add tests for the change. Provider tests use `FakeWmiQueryExecutor` or `FakeLinuxSystem`, so they need no real machine data.
3. Run the checks that CI runs:

   ```bash
   dotnet build --configuration Release -warnaserror
   dotnet test --configuration Release
   dotnet format --verify-no-changes
   node docs/diagrams/check.mjs
   ```

   On Linux and macOS, test only `tests/Akira.Tests` and `tests/Akira.Tests.Linux`. The Windows tests need WMI.
4. Add user-visible changes to `CHANGELOG.md` under **Unreleased**.
5. Open a pull request.

## Releasing

1. Set `<Version>` in `src/Directory.Build.props`, and rename **Unreleased** in `CHANGELOG.md` to that version.
2. Merge to `main`.
3. Create a GitHub Release with the tag `v<Version>`. CI stops if the tag and version differ, and otherwise publishes the packages.
