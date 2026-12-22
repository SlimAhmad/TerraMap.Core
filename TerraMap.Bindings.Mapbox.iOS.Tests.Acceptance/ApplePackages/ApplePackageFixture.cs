// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace TerraMap.Bindings.Mapbox.iOS.Tests.Acceptance.ApplePackages
{
    public sealed class ApplePackageFixture : IAsyncLifetime
    {
        private const string PackageId = "TerraMap.Bindings.Mapbox.iOS";
        private const string ApplicationId = "com.terramap.bindings.app";
        private readonly string workingPath;
        private readonly string packageVersion;

        public ApplePackageFixture()
        {
            this.workingPath = Directory.CreateTempSubdirectory("terramap-ios-").FullName;
            this.packageVersion = $"0.0.0-test.{DateTimeOffset.UtcNow.ToUnixTimeSeconds()}";
        }

        public string PackagePath => Path.Combine(this.workingPath, "feed", $"{PackageId}.{this.packageVersion}.nupkg");

        public string AppPath =>
            Path.Combine(this.workingPath, "App/bin/Debug/net11.0-ios/iossimulator-arm64/App.app");

        public async ValueTask InitializeAsync()
        {
            string repositoryPath = typeof(ApplePackageFixture).Assembly
                .GetCustomAttributes<AssemblyMetadataAttribute>()
                    .Single(attribute => attribute.Key == "RepositoryPath").Value;

            string feedPath = Path.Combine(this.workingPath, "feed");
            string appPath = Path.Combine(this.workingPath, "App");

            await RunAsync(
                fileName: "dotnet",
                arguments:
                    $"pack {Path.Combine(repositoryPath, PackageId)} --output {feedPath} " +
                    $"--property:Version={this.packageVersion} --nodeReuse:false");

            CopyApp(sourcePath: Path.Combine(repositoryPath, $"{PackageId}.Tests.Acceptance/App"), appPath);

            await File.WriteAllTextAsync(
                path: Path.Combine(this.workingPath, "nuget.config"),
                contents:
                    "<configuration><packageSources>" +
                    $"<add key=\"test\" value=\"{feedPath}\" />" +
                    "</packageSources></configuration>");

            await RunAsync(
                fileName: "dotnet",
                arguments: $"build {appPath} --property:BindingVersion={this.packageVersion} --nodeReuse:false");
        }

        public async ValueTask<string> RunAppAsync()
        {
            string deviceId = await RetrieveSimulatorIdAsync();
            await RunAsync(fileName: "xcrun", arguments: $"simctl bootstatus {deviceId} -b");
            await RunAsync(fileName: "xcrun", arguments: $"simctl install {deviceId} {this.AppPath}");

            return await RunAsync(
                fileName: "xcrun",
                arguments: $"simctl launch --console-pty --terminate-running-process {deviceId} {ApplicationId}");
        }

        public ValueTask DisposeAsync()
        {
            string packagesPath = Environment.GetEnvironmentVariable("NUGET_PACKAGES")
                ?? Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".nuget", "packages");

            string installedPath =
                Path.Combine(packagesPath, PackageId.ToLowerInvariant(), this.packageVersion);

            if (Directory.Exists(installedPath))
            {
                Directory.Delete(installedPath, recursive: true);
            }

            Directory.Delete(this.workingPath, recursive: true);

            return ValueTask.CompletedTask;
        }

        private static async ValueTask<string> RetrieveSimulatorIdAsync()
        {
            string devices = await RunAsync(
                fileName: "xcrun",
                arguments: "simctl list devices available --json");

            using JsonDocument document = JsonDocument.Parse(devices);

            return document.RootElement.GetProperty("devices").EnumerateObject()
                .Where(runtime => runtime.Name.Contains("iOS"))
                    .SelectMany(runtime => runtime.Value.EnumerateArray())
                        .Last(device => device.GetProperty("name").GetString().StartsWith("iPhone"))
                            .GetProperty("udid").GetString();
        }

        private static void CopyApp(string sourcePath, string appPath)
        {
            Directory.CreateDirectory(appPath);

            foreach (string filePath in Directory.GetFiles(sourcePath))
            {
                File.Copy(filePath, Path.Combine(appPath, Path.GetFileName(filePath)));
            }
        }

        private static async ValueTask<string> RunAsync(string fileName, string arguments)
        {
            using var timeout = new CancellationTokenSource(TimeSpan.FromMinutes(45));

            var processStartInfo = new ProcessStartInfo
            {
                FileName = fileName,
                Arguments = arguments,
                RedirectStandardOutput = true
            };

            using Process process = Process.Start(processStartInfo);

            try
            {
                string output = await process.StandardOutput.ReadToEndAsync(timeout.Token);
                await process.WaitForExitAsync(timeout.Token);

                return process.ExitCode == 0
                    ? output
                    : throw new InvalidOperationException(
                        $"{fileName} {arguments} failed.{Environment.NewLine}{output}");
            }
            catch (OperationCanceledException)
            {
                process.Kill(entireProcessTree: true);
                throw;
            }
        }
    }
}
