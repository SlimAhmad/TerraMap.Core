// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using FluentAssertions;

namespace TerraMap.Packages.Tests.Acceptance
{
    public partial class PackageTests
    {
        [Fact]
        public void ShouldCreateOnlyExpectedPackages()
        {
            // given
            List<string> expectedPackageIds = CreateExpectedPackageIds();

            // when
            List<string> actualPackageIds =
                this.packageFixture.PackagePaths.Select(ReadPackageId).ToList();

            // then
            actualPackageIds.Should().BeEquivalentTo(expectedPackageIds);
        }

        [Fact]
        public void ShouldDependOnlyOnTerraMapPackagesThatExist()
        {
            // given
            List<string> expectedPackageIds = CreateExpectedPackageIds();

            // when
            List<string> dependencyIds = this.packageFixture.PackagePaths.SelectMany(ReadDependencyIds)
                .Where(dependencyId => dependencyId.StartsWith("TerraMap."))
                    .ToList();

            // then
            dependencyIds.Should().NotBeEmpty();
            dependencyIds.Should().BeSubsetOf(expectedPackageIds);
        }

        [Fact]
        public void ShouldIncludeBundledProjectsWithWhatTheyNeed()
        {
            // given
            List<XElement> bundledProjects = ReadBundledProjects();

            Dictionary<string, string> packageIds = bundledProjects.ToDictionary(
                project => project.Attribute("Include").Value,
                project => project.Attribute("Package").Value);

            // when . then
            packageIds.Should().NotBeEmpty();

            foreach ((string projectName, string packageId) in packageIds)
            {
                string packagePath = FindPackagePath(packageId);
                HashSet<string> installedPackageIds = FindInstalledPackageIds(packageId);

                IEnumerable<string> neededPackageIds = ReadReferences(projectName, "ProjectReference")
                    .Select(name => packageIds.GetValueOrDefault(name, defaultValue: name))
                        .Concat(ReadReferences(projectName, "PackageReference"));

                PackageFixture.ReadFileNames(packagePath)
                    .Should().Contain(fileName => fileName.EndsWith($"/{projectName}.dll"));

                PackageFixture.ReadFileNames(Path.ChangeExtension(packagePath, ".snupkg"))
                    .Should().Contain(fileName => fileName.EndsWith($"/{projectName}.pdb"));

                neededPackageIds.Should().BeSubsetOf(installedPackageIds, because: projectName);
            }
        }

        [Fact]
        public void ShouldIncludeThirdPartyNoticesInEveryPackage()
        {
            // given . when
            List<string> packagesWithoutNotices = FindPackagesWithoutFile("THIRD-PARTY-NOTICES");

            // then
            this.packageFixture.PackagePaths.Should().NotBeEmpty();
            packagesWithoutNotices.Should().BeEmpty();
        }

        [Fact]
        public void ShouldIncludeReadmeInEveryPackage()
        {
            // given . when
            List<string> packagesWithoutReadme = FindPackagesWithoutFile("README.md");

            // then
            this.packageFixture.PackagePaths.Should().NotBeEmpty();
            packagesWithoutReadme.Should().BeEmpty();
        }

        [Fact]
        public void ShouldIncludeIconInEveryPackage()
        {
            // given . when
            List<string> packagesWithoutIcon = FindPackagesWithoutFile("terramap-icon.png");

            // then
            this.packageFixture.PackagePaths.Should().NotBeEmpty();
            packagesWithoutIcon.Should().BeEmpty();
        }

        [Fact]
        public void ShouldIncludeCodeDocumentationInEveryPackage()
        {
            // given . when
            List<string> packagesWithoutDocumentation = this.packageFixture.PackagePaths
                .Where(packagePath => !PackageFixture.ReadFileNames(packagePath)
                    .Any(fileName => fileName.StartsWith("lib/") && fileName.EndsWith(".xml")))
                        .Select(Path.GetFileName)
                            .ToList();

            // then
            this.packageFixture.PackagePaths.Should().NotBeEmpty();
            packagesWithoutDocumentation.Should().BeEmpty();
        }

        [Fact]
        public void ShouldCreateSymbolPackageForEveryPackage()
        {
            // given . when
            List<string> packagesWithoutSymbols = this.packageFixture.PackagePaths
                .Where(packagePath => !File.Exists(Path.ChangeExtension(packagePath, ".snupkg")))
                    .Select(Path.GetFileName)
                        .ToList();

            // then
            this.packageFixture.PackagePaths.Should().NotBeEmpty();
            packagesWithoutSymbols.Should().BeEmpty();
        }

        [Fact]
        public void ShouldIncludeSoftwareBillOfMaterialsInEveryPackage()
        {
            // given . when
            List<string> packagesWithoutSoftwareBillOfMaterials =
                FindPackagesWithoutFile("_manifest/spdx_2.2/manifest.spdx.json");

            // then
            this.packageFixture.PackagePaths.Should().NotBeEmpty();
            packagesWithoutSoftwareBillOfMaterials.Should().BeEmpty();
        }
    }
}
