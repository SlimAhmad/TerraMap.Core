// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Xunit;

namespace TerraMap.Bindings.Mapbox.iOS.Tests.Acceptance.ApplePackages
{
    public class ApplePackageTests : IClassFixture<ApplePackageFixture>
    {
        private readonly ApplePackageFixture applePackageFixture;

        public ApplePackageTests(ApplePackageFixture applePackageFixture) =>
            this.applePackageFixture = applePackageFixture;

        [Fact]
        public void ShouldNotPackMapboxFiles()
        {
            // given
            using ZipArchive package = ZipFile.OpenRead(this.applePackageFixture.PackagePath);

            // when
            IEnumerable<string> frameworkFiles = package.Entries.Select(entry => entry.FullName)
                .Where(name => name.Contains("framework/"));

            // then
            frameworkFiles.Should().BeEmpty();
        }

        [Fact]
        public void ShouldAddFrameworksToApp()
        {
            // given
            string[] expectedFrameworks =
            [
                "MapboxCommon.framework",
                "MapboxCoreMaps.framework",
                "MapboxCoreSearch.framework",
                "MapboxNavigationNative.framework",
                "TerraMapMapbox.framework",
                "Turf.framework"
            ];

            // when
            IEnumerable<string> actualFrameworks =
                Directory.GetDirectories(Path.Combine(this.applePackageFixture.AppPath, "Frameworks"))
                    .Select(Path.GetFileName);

            // then
            actualFrameworks.Should().Contain(expectedFrameworks);
        }

        [Fact]
        public async Task ShouldRunMapsNavigationAndSearchInAppAsync()
        {
            // given
            string expectedOutput = "TerraMap zoom: 12";

            // when
            string actualOutput = await this.applePackageFixture.RunAppAsync();

            // then
            actualOutput.Should().Contain(expectedOutput);
        }
    }
}
