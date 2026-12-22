// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using FluentAssertions;
using Xunit;

namespace TerraMap.Rendering.Mapbox.Android.Tests.Acceptance.AndroidApps
{
    public class AndroidAppTests : IClassFixture<AndroidAppFixture>
    {
        private readonly AndroidAppFixture androidAppFixture;

        public AndroidAppTests(AndroidAppFixture androidAppFixture) =>
            this.androidAppFixture = androidAppFixture;

        [Fact]
        public void ShouldAddMapboxLibrariesToApp()
        {
            // given
            using ZipArchive app = ZipFile.OpenRead(this.androidAppFixture.AppPath);

            // when
            IEnumerable<string> actualFiles = app.Entries.Select(entry => entry.FullName);

            // then
            actualFiles.Should().Contain("lib/arm64-v8a/libmapbox-maps.so");
        }

        [Theory]
        [InlineData("TileInterceptor")]
        [InlineData("MapboxBroker_CameraChangedCallback")]
        [InlineData("MapboxBroker_FeaturesCallback")]
        [InlineData("MapboxBroker_MapClickListener")]
        [InlineData("MapboxBroker_MapLoadingErrorCallback")]
        [InlineData("MapboxBroker_StyleLoadedCallback")]
        public void ShouldAddJavaClassesThatMapboxCallsToApp(string className)
        {
            // given
            using ZipArchive app = ZipFile.OpenRead(this.androidAppFixture.AppPath);

            // when
            bool isClassFound = app.Entries.Where(entry => entry.FullName.EndsWith(".dex"))
                .Any(entry => ReadText(entry).Contains($"/{className};"));

            // then
            isClassFound.Should().BeTrue();
        }

        private static string ReadText(ZipArchiveEntry entry)
        {
            using var reader = new StreamReader(entry.Open(), Encoding.Latin1);

            return reader.ReadToEnd();
        }
    }
}
