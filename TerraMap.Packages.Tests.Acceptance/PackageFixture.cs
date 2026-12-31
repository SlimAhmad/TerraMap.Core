// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace TerraMap.Packages.Tests.Acceptance
{
    /// <summary>
    /// Packs the built solution once, and reads the packages.
    /// </summary>
    public sealed class PackageFixture : IAsyncLifetime
    {
        private readonly string outputPath = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());

        // The Android parts need the Android workload, so only a release build packs them.
        public bool IsAndroidIncluded { get; } =
            Environment.GetEnvironmentVariable("TerraMapAndroid") is "true";

        public string RepositoryPath { get; } = FindRepositoryPath();

        public IReadOnlyList<string> PackagePaths =>
            Directory.GetFiles(this.outputPath, "*.nupkg").Order().ToList();

        public async ValueTask InitializeAsync()
        {
            string configuration = typeof(PackageFixture).Assembly
                .GetCustomAttribute<AssemblyConfigurationAttribute>().Configuration;

            var processStartInfo = new ProcessStartInfo
            {
                FileName = "dotnet",
                WorkingDirectory = this.RepositoryPath,
                RedirectStandardOutput = true
            };

            string solutionPath = IsAndroidIncluded ? "TerraMap.Packages/TerraMap.Packages.slnx" : "TerraMap.slnx";

            string[] arguments =
                [
                    "pack", solutionPath, "--no-build", "--configuration", configuration, "--output", this.outputPath,

                    // On Windows, reused build processes keep the output open, and reading it would wait for them.
                    "-nodeReuse:false"
                ];

            foreach (string argument in arguments)
            {
                processStartInfo.ArgumentList.Add(argument);
            }

            using Process process = Process.Start(processStartInfo);
            string output = await process.StandardOutput.ReadToEndAsync();
            await process.WaitForExitAsync();

            if (process.ExitCode != 0)
            {
                throw new InvalidOperationException(output);
            }
        }

        public ValueTask DisposeAsync()
        {
            Directory.Delete(this.outputPath, recursive: true);

            return ValueTask.CompletedTask;
        }

        public static List<string> ReadFileNames(string packagePath)
        {
            using ZipArchive package = ZipFile.OpenRead(packagePath);

            return package.Entries.Select(entry => entry.FullName).ToList();
        }

        public static XDocument ReadManifest(string packagePath)
        {
            using ZipArchive package = ZipFile.OpenRead(packagePath);
            ZipArchiveEntry manifest = package.Entries.Single(entry => entry.FullName.EndsWith(".nuspec"));
            using Stream stream = manifest.Open();

            return XDocument.Load(stream);
        }

        private static string FindRepositoryPath()
        {
            string path = AppContext.BaseDirectory;

            while (!File.Exists(Path.Combine(path, "TerraMap.slnx")))
            {
                path = Path.GetDirectoryName(path);
            }

            return path;
        }
    }
}
