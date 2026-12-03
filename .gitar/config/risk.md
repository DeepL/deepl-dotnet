## Jira projects

- AX

## 1. Risk assessment

### High risk

An MR is **High** risk when it does any of the following:

- Breaks the public API of the `DeepL` namespace in `DeepL/*.cs` and `DeepL/Model/**`: it removes or
  renames a public type, method, property, parameter, enum value, constant or exception type
  (`DeepL/DeepLException.cs`), changes a signature, a property type or a default value (for
  example in the `*Options.cs` classes), or changes the behavior of an existing public method.
- Changes `TargetFrameworks` in `DeepL/DeepL.csproj`, for example by removing `netstandard2.0` or
  raising the minimum .NET version.
- Changes how the library builds and sends requests: the server URL selection and Free/Pro key
  detection (`IsFreeAccountAuthKey`, `DeepLServerUrl*` in `DeepL/DeepLClient.cs` and
  `DeepL/DeepLAdminClient.cs`), the auth and User-Agent headers, retries, timeouts or proxy
  handling (`DeepL/Internal/DeepLHttpClient.cs`, `DeepL/Internal/ResponseBufferingHandler.cs`,
  `DeepL/BaseClientOptions.cs`).
- Changes the Admin API client, which manages API keys: `DeepL/DeepLAdminClient.cs`,
  `DeepL/IAdminManager.cs`, `DeepL/DeveloperKey*.cs`, `DeepL/Model/DeveloperKey.cs`.
- Adds, removes or updates a `PackageReference` in `DeepL/DeepL.csproj`. It changes what users of
  the published package install.
- Changes package or assembly identity in `DeepL/DeepL.csproj`: `PackageId`, `AssemblyName`,
  `AssemblyVersion`, `RootNamespace`, `SignAssembly`, the strong-name key `DeepL/sgKey.snk`, the
  `InternalsVisibleTo` key in `DeepL/Internal/DeepLHttpClient.cs`, or the files packed into the
  NuGet package.
- Changes how releases are made or published: `.releaserc.mjs`, `.bumpversion.toml`, the
  `nuget upload` job in `.gitlab-ci.yml`, or `.github/workflows/release.yml`.
- Adds an internal DeepL hostname, internal URL, internal ticket link or the name of a DeepL
  employee to any file. The repository is mirrored to public GitHub.
- Changes `.auto-approve.yaml` or `renovate.json5`. They decide which merge requests
  bots approve or merge without a review.
- Cuts a release: it updates the version numbers in `.bumpversion.toml` and in the files it lists
  (`DeepL/DeepL.csproj`, `DeepLTests/Offline/DeepLClientOptionsTest.cs`), or moves the
  `[Unreleased]` section of `CHANGELOG.md`.

### Medium risk

An MR is **Medium** risk when it does any of the following and nothing in the High list:

- Changes other logic in `DeepL/**`, including JSON parsing in `DeepL/Internal/JsonUtils.cs`,
  `DeepL/Internal/LenientJsonConverters.cs` and `DeepL/Model/**`.
- Adds, removes or updates a `PackageReference` in `DeepLTests/DeepLTests.csproj`.
- Removes, skips or weakens an existing test under `DeepLTests/`.
- Changes an entry in a released section of `CHANGELOG.md` (any section below `## [Unreleased]`).
- Changes more than 15 files or 500 lines outside `DeepLTests/` and Markdown files.
- Removes, skips or weakens a check in `.gitlab-ci.yml` or `.github/workflows/**`: it deletes a
  build, format or test job, adds `allow_failure`, or changes the test command.

## 2. Auto-approval criteria

None beyond the central policy.
