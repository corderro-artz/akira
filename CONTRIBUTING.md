# Contributing

For a new provider or platform, open an issue first to agree on the approach.

1. Fork the repository and create a branch.
2. Add tests for the change. Provider tests use `FakeWmiQueryExecutor`, `FakeLinuxSystem` or `FakeMacOSSystem`, so they need no real machine data.
3. Run the checks that CI runs:

   ```bash
   dotnet build --configuration Release -warnaserror
   dotnet test --configuration Release
   dotnet format --verify-no-changes
   node docs/diagrams/check.mjs
   ```

   On Linux and macOS, leave out `tests/Akira.Tests.Windows`, which needs WMI.
4. If you changed a comment or a signature, update the reference in the manual. Describe new features in `docs/manual/guide`.

   ```bash
   dotnet tool restore
   python -m pip install -r docs/requirements.txt
   python docs/reference.py
   python -m mkdocs build --strict
   ```

   `python -m mkdocs serve` shows the manual at `http://127.0.0.1:8000`.
5. Add user-visible changes to `CHANGELOG.md` under **Unreleased**.
6. Open a pull request. It is not tested on a Mac: the **macOS** workflow does that after the merge, or by hand on your branch.

## Conventions

- Every type and member has a documentation comment, also if it is private. The build fails without it.
- Names follow the [.NET guidelines](https://learn.microsoft.com/dotnet/standard/design-guidelines/capitalization-conventions): `BiosVersion` and `MacAddress`, but `OSVersion`, because it has two letters.
- Sizes are in bytes, and codes are enums.
- [How Akira works inside](https://www.vaporsoft.dev/akira/docs/internals/) explains where the code is.

## Releasing

1. Set `<Version>` in `src/Directory.Build.props`, and rename **Unreleased** in `CHANGELOG.md` to that version.
2. Merge to `main`, and look at the **macOS** workflow there. Run it again if it got no Mac.
3. Create a GitHub Release with the tag `v<Version>`. CI stops if the tag and version differ, and otherwise publishes the packages.
