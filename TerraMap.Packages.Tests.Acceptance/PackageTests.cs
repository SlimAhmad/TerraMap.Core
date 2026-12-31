// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;

namespace TerraMap.Packages.Tests.Acceptance
{
    public partial class PackageTests : IClassFixture<PackageFixture>
    {
        private readonly PackageFixture packageFixture;

        public PackageTests(PackageFixture packageFixture) =>
            this.packageFixture = packageFixture;

        private List<string> FindPackagesWithoutFile(string fileName)
        {
            return this.packageFixture.PackagePaths
                .Where(packagePath => !PackageFixture.ReadFileNames(packagePath).Contains(fileName))
                    .Select(Path.GetFileName)
                        .ToList();
        }

        private List<string> CreateExpectedPackageIds()
        {
            List<string> packageIds =
                [
                    "TerraMap.Avalonia",
                    "TerraMap.Blazor",
                    "TerraMap.Core",
                    "TerraMap.Maui",
                    "TerraMap.Providers.Mapbox",
                    "TerraMap.Rendering.MapLibre",
                    "TerraMap.Rendering.Raster"
                ];

            if (this.packageFixture.IsAndroidIncluded)
            {
                packageIds.Add("TerraMap.Bindings.Mapbox.Android");
            }

            return packageIds;
        }

        private List<XElement> ReadBundledProjects()
        {
            string targetsPath = Path.Combine(this.packageFixture.RepositoryPath, "Directory.Build.targets");

            return XDocument.Load(targetsPath).Descendants("BundledProject")
                .Where(project => project.Attribute("Include") is not null)
                    .Where(project => this.packageFixture.IsAndroidIncluded || project.Attribute("Platform") is null)
                        .ToList();
        }

        private string FindPackagePath(string packageId) =>
            this.packageFixture.PackagePaths.Single(packagePath => ReadPackageId(packagePath) == packageId);

        private static string ReadPackageId(string packagePath) =>
            ReadElements(packagePath, "id").Single().Value;

        private static List<string> ReadDependencyIds(string packagePath)
        {
            return ReadElements(packagePath, "dependency")
                .Select(dependency => dependency.Attribute("id").Value)
                    .Distinct()
                        .ToList();
        }

        private static IEnumerable<XElement> ReadElements(string packagePath, string name)
        {
            return PackageFixture.ReadManifest(packagePath).Descendants()
                .Where(element => element.Name.LocalName == name);
        }

        // What NuGet installs together with a package, as far as TerraMap's own packages say.
        private HashSet<string> FindInstalledPackageIds(string packageId)
        {
            var installedPackageIds = new HashSet<string>();
            var packageIds = new Queue<string>([packageId]);

            while (packageIds.TryDequeue(out string nextPackageId))
            {
                bool isOwnPackage = nextPackageId.StartsWith("TerraMap.");

                if (installedPackageIds.Add(nextPackageId) && isOwnPackage)
                {
                    ReadDependencyIds(FindPackagePath(nextPackageId)).ForEach(packageIds.Enqueue);
                }
            }

            return installedPackageIds;
        }

        private List<string> ReadReferences(string projectName, string elementName)
        {
            string projectPath = Path.Combine(
                this.packageFixture.RepositoryPath,
                projectName,
                $"{projectName}.csproj");

            return XDocument.Load(projectPath).Descendants(elementName)
                .Select(reference => reference.Attribute("Include").Value.Split('\\').Last())
                    .Select(reference => reference.Replace(".csproj", string.Empty))
                        .ToList();
        }
    }
}
