# Release checklist

Merging a pull request into `main` publishes a release if its title starts with `RELEASES:` and it has the label `RELEASES`, which the PR linter adds. The [build workflow](../../.github/workflows/build.yml) then:

1. builds and tests everything (`build`)
2. creates the tag and the GitHub release, with the notes from `CHANGELOG.md` (`add_tag`)
3. builds, tests and publishes the eight packages, with their Android parts, on NuGet (`publish`)

A published version can't be deleted from NuGet, only hidden. So use the title `RELEASES:` for nothing else, and `INFRA:` for work on the workflow itself.

## Once

1. On nuget.org, open **Trusted Publishing** and add a policy: owner `SlimAhmad`, repository `TerraMap.Core`, workflow `build.yml`, environment `release`. No API key is needed.
2. In the GitHub repository, create the environment `release`. Add yourself as a required reviewer if you want to approve each release before it's published.
3. Add the secret `NUGET_USER` to that environment. It's your nuget.org profile name, not your email address.

## For each release

1. Check that all workflows on `main` have passed.
2. Read the [provider compliance](../Compliance/ProviderCompliance.md) page again, open the linked terms, and update the date.
3. Update the [support matrix](../SupportMatrix.md) with what was tested.
4. Check that [THIRD-PARTY-NOTICES](../../THIRD-PARTY-NOTICES) lists all code that was added.
5. Run `dotnet list TerraMap.slnx package --vulnerable --include-transitive`, and fix what it finds.
6. Create a branch, for example `users/SlimAhmad/RELEASES-version-update`. Set `Version` in [Directory.Build.props](../../Directory.Build.props). Use a version such as `0.1.0-preview.1` until the libraries have run on every platform that they claim. GitHub then marks the release as a pre-release.
7. In [CHANGELOG.md](../../CHANGELOG.md), move the entries under "Unreleased" to a heading with exactly that version, for example `## 0.1.0-preview.1`. Without it, the release stops before anything is tagged.
8. Open a pull request with a title such as `RELEASES: Publish 0.1.0-preview.1`. Wait for its checks and the label, then merge it.

If `publish` fails, fix the cause and choose **Re-run failed jobs**. Packages that are already on NuGet are skipped. A version that already has a GitHub release can't be released again.

Each package contains its readme, the notices, code documentation and a list of its components (SPDX, in `_manifest`). Symbols are published with it.

The Android parts have only run on an emulator, not on a phone. The package readmes say so.

## Once, after the first release with eight packages

On nuget.org, deprecate the 17 packages that no longer exist. Choose **Legacy**, all versions, and the replacement that the [changelog](../../CHANGELOG.md) names. Apps that use them keep working, and NuGet shows the replacement.
