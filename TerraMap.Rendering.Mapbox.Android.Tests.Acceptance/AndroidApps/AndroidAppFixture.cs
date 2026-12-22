// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Xunit;

namespace TerraMap.Rendering.Mapbox.Android.Tests.Acceptance.AndroidApps
{
    public sealed class AndroidAppFixture : IAsyncLifetime
    {
        private static readonly string[] packageIds =
        [
            "TerraMap.Abstractions",
            "TerraMap.Core",
            "TerraMap.Rendering.MapLibre.Styles",
            "TerraMap.Rendering.Mapbox",
            "TerraMap.Bindings.Mapbox.Android",
            "TerraMap.Rendering.Mapbox.Android"
        ];

        private readonly string workingPath;
        private readonly string packageVersion;

        public AndroidAppFixture()
        {
            this.workingPath = Directory.CreateTempSubdirectory("terramap-renderer-").FullName;
            this.packageVersion = $"0.0.0-test.{DateTimeOffset.UtcNow.ToUnixTimeSeconds()}";
        }

        public string AppPath =>
            Path.Combine(this.workingPath, "App/bin/Debug/net11.0-android/com.terramap.rendering.app.apk");

        public async ValueTask InitializeAsync()
        {
            string repositoryPath = typeof(AndroidAppFixture).Assembly
                .GetCustomAttributes<AssemblyMetadataAttribute>()
                    .Single(attribute => attribute.Key == "RepositoryPath").Value;

            string feedPath = Path.Combine(this.workingPath, "feed");

            foreach (string packageId in packageIds)
            {
                await RunSuccessfullyAsync(
                    $"pack {Path.Combine(repositoryPath, packageId)} --output {feedPath} " +
                    $"--property:Version={this.packageVersion}");
            }

            CopyApp(sourcePath: Path.Combine(repositoryPath, "TerraMap.Rendering.Mapbox.Android.Tests.Acceptance/App"));

            await File.WriteAllTextAsync(
                path: Path.Combine(this.workingPath, "nuget.config"),
                contents:
                    "<configuration><packageSources>" +
                    $"<add key=\"test\" value=\"{feedPath}\" />" +
                    "</packageSources></configuration>");

            await RunSuccessfullyAsync(CreateBuildArguments(directory: "App"));
        }

        public ValueTask DisposeAsync()
        {
            string packagesPath = Environment.GetEnvironmentVariable("NUGET_PACKAGES")
                ?? Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".nuget", "packages");

            foreach (string packageId in packageIds)
            {
                string installedPath =
                    Path.Combine(packagesPath, packageId.ToLowerInvariant(), this.packageVersion);

                if (Directory.Exists(installedPath))
                {
                    Directory.Delete(installedPath, recursive: true);
                }
            }

            Directory.Delete(this.workingPath, recursive: true);

            return ValueTask.CompletedTask;
        }

        private string CreateBuildArguments(string directory) =>
            $"build {Path.Combine(this.workingPath, directory)} --property:RendererVersion={this.packageVersion}";

        private void CopyApp(string sourcePath)
        {
            string appPath = Directory.CreateDirectory(Path.Combine(this.workingPath, "App")).FullName;

            foreach (string filePath in Directory.GetFiles(sourcePath))
            {
                File.Copy(filePath, Path.Combine(appPath, Path.GetFileName(filePath)));
            }
        }

        private static async ValueTask RunSuccessfullyAsync(string arguments)
        {
            (int exitCode, string output) = await RunAsync(arguments);

            if (exitCode != 0)
            {
                throw new InvalidOperationException($"dotnet {arguments} failed.{Environment.NewLine}{output}");
            }
        }

        private static async ValueTask<(int ExitCode, string Output)> RunAsync(string arguments)
        {
            var processStartInfo = new ProcessStartInfo
            {
                FileName = "dotnet",
                Arguments = $"{arguments} --nodeReuse:false",
                RedirectStandardOutput = true
            };

            using Process process = Process.Start(processStartInfo);
            string output = await process.StandardOutput.ReadToEndAsync();
            await process.WaitForExitAsync();

            return (process.ExitCode, output);
        }
    }
}
