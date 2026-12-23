// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.IO;
using System.Linq;
using FluentAssertions;

namespace TerraMap.Packages.Tests.Acceptance
{
    public partial class PackageTests
    {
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
    }
}
