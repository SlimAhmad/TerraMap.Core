// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.IO;
using System.Linq;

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
    }
}
