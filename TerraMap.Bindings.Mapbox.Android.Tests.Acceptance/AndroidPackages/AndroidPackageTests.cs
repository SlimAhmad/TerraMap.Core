// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Xunit;

namespace TerraMap.Bindings.Mapbox.Android.Tests.Acceptance.AndroidPackages
{
    public class AndroidPackageTests : IClassFixture<AndroidPackageFixture>
    {
        // Android never loads these: Mapbox's lint rules, and annotations for its own build.
        private static readonly string[] buildTimePrefixes =
        [
            "com/android/tools/lint/",
            "com/google/auto/value/",
            "com/intellij/",
            "com/mapbox/maps/lint/",
            "java/lang/invoke/",
            "org/jetbrains/uast/"
        ];

        private readonly AndroidPackageFixture androidPackageFixture;

        public AndroidPackageTests(AndroidPackageFixture androidPackageFixture) =>
            this.androidPackageFixture = androidPackageFixture;

        [Fact]
        public void ShouldNotPackMapboxFiles()
        {
            // given
            using ZipArchive package = ZipFile.OpenRead(this.androidPackageFixture.PackagePath);

            // when
            IEnumerable<string> nativeFiles = package.Entries.Select(entry => entry.Name)
                .Where(name => Path.GetExtension(name) is ".aar" or ".jar" or ".so");

            // then
            nativeFiles.Should().BeEquivalentTo("gradle-wrapper.jar");
        }

        [Fact]
        public void ShouldAddNativeLibrariesToApp()
        {
            // given
            string[] expectedLibraries =
            [
                "libmapbox-common.so",
                "libmapbox-maps.so",
                "libnavigator-android.so",
                "libSearchCore.so"
            ];

            using ZipArchive app = ZipFile.OpenRead(this.androidPackageFixture.AppPath);

            // when
            IEnumerable<string> actualLibraries = app.Entries
                .Where(entry => entry.FullName.StartsWith("lib/arm64-v8a/", StringComparison.Ordinal))
                    .Select(entry => entry.Name);

            // then
            actualLibraries.Should().Contain(expectedLibraries);
        }

        [Fact]
        public void ShouldAddEveryJavaClassThatMapboxUsesToApp()
        {
            // given
            HashSet<string> availableClasses =
                JavaClassReader.ReadAppClasses(this.androidPackageFixture.AppPath)
                    .Concat(JavaClassReader.ReadPlatformClasses(GetPlatformPath()))
                        .ToHashSet();

            // when
            IEnumerable<string> missingClasses =
                Directory.GetFiles(this.androidPackageFixture.MapboxLibrariesPath)
                    .SelectMany(JavaClassReader.ReadReferencedClasses)
                        .Distinct()
                            .Except(availableClasses)
                                .Where(name => !buildTimePrefixes.Any(name.StartsWith));

            // then
            missingClasses.Should().BeEmpty();
        }

        [Fact]
        public async Task ShouldFailBuildIfMapboxVersionsDoNotMatchAsync()
        {
            // given
            string olderSearchVersion = "2.36.0";

            // when
            (int exitCode, string output) =
                await this.androidPackageFixture.BuildAppWithSearchVersionAsync(olderSearchVersion);

            // then
            exitCode.Should().NotBe(0);
            output.Should().Contain("The Mapbox Maps, Navigation and Search versions don't match");
        }

        private static string GetPlatformPath()
        {
            string platformsPath =
                Path.Combine(Environment.GetEnvironmentVariable("ANDROID_HOME"), "platforms");

            return Directory.GetFiles(platformsPath, "android.jar", SearchOption.AllDirectories)
                .OrderByDescending(path => new FileInfo(path).Length)
                    .First();
        }
    }
}
