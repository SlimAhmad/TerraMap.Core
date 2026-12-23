# Release checklist

Releases are made by publishing a release on GitHub. The [release workflow](../../.github/workflows/release.yml) then builds the libraries in `TerraMap.slnx`, tests the packages and publishes them on NuGet. A published version can't be deleted from NuGet, only hidden.

## Once

1. On nuget.org, open **Trusted Publishing** and add a policy: owner `SlimAhmad`, repository `TerraMap.Core`, workflow `release.yml`, environment `release`. No API key is needed.
2. In the GitHub repository, create the environment `release`. Add yourself as a required reviewer if you want to approve each release.
3. Add the secret `NUGET_USER` to that environment. It's your nuget.org profile name, not your email address.

## For each release

1. Check that all workflows on `main` have passed.
2. Read the [provider compliance](../Compliance/ProviderCompliance.md) page again, open the linked terms, and update the date.
3. Update the [support matrix](../SupportMatrix.md) with what was tested.
4. Check that [THIRD-PARTY-NOTICES](../../THIRD-PARTY-NOTICES) lists all code that was added.
5. Run `dotnet list TerraMap.slnx package --vulnerable --include-transitive`, and fix what it finds.
6. Move the entries under "Unreleased" in [CHANGELOG.md](../../CHANGELOG.md) to the new version.
7. Publish a GitHub release with the tag `v` and the version, for example `v0.1.0`. Use a version such as `0.1.0-preview.1` until the libraries have run on every platform that they claim.

Each package contains its readme, the notices, code documentation and a list of its components (SPDX, in `_manifest`). Symbols are published with it.

The Android packages in `TerraMap.Mobile.slnx` aren't published yet, because they haven't run on a device.
