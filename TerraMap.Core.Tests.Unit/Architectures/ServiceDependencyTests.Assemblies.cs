// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using FluentAssertions;

namespace TerraMap.Core.Tests.Unit.Architectures
{
    public partial class ServiceDependencyTests
    {
        [Theory]
        [InlineData("TerraMap.Blazor")]
        [InlineData("TerraMap.Core")]
        [InlineData("TerraMap.Providers.Mapbox")]
        [InlineData("TerraMap.Providers.Nominatim")]
        [InlineData("TerraMap.Markers")]
        [InlineData("TerraMap.Navigation")]
        [InlineData("TerraMap.Providers.LocationFeed")]
        [InlineData("TerraMap.Providers.OpenStreetMap")]
        [InlineData("TerraMap.Providers.Valhalla")]
        [InlineData("TerraMap.Providers.Vroom")]
        [InlineData("TerraMap.Providers.Osrm")]
        [InlineData("TerraMap.Rendering.Mapbox")]
        [InlineData("TerraMap.Rendering.MapLibre")]
        [InlineData("TerraMap.Rendering.Raster")]
        [InlineData("TerraMap.Views")]
        public void ShouldOnlyContainServicesThatFollowHierarchy(string assemblyName)
        {
            // given
            IEnumerable<Type> serviceTypes = Assembly.Load(assemblyName).GetTypes()
                .Where(type => type.IsClass && !type.IsNested)
                    .Where(type => (type.Namespace ?? string.Empty)
                        .StartsWith($"{assemblyName}.Services"));

            // when
            IEnumerable<string> actualViolations =
                serviceTypes.SelectMany(GetDependencyViolations);

            // then
            actualViolations.Should().BeEmpty();
        }

        [Theory]
        [InlineData("TerraMap.Abstractions")]
        [InlineData("TerraMap.Core")]
        [InlineData("TerraMap.Providers.Mapbox")]
        [InlineData("TerraMap.Providers.Nominatim")]
        [InlineData("TerraMap.Markers")]
        [InlineData("TerraMap.Navigation")]
        [InlineData("TerraMap.Providers.LocationFeed")]
        [InlineData("TerraMap.Providers.OpenStreetMap")]
        [InlineData("TerraMap.Providers.Valhalla")]
        [InlineData("TerraMap.Providers.Vroom")]
        [InlineData("TerraMap.Providers.Osrm")]
        [InlineData("TerraMap.Rendering.MapLibre.Styles")]
        [InlineData("TerraMap.Rendering.Raster")]
        [InlineData("TerraMap.Setups")]
        [InlineData("TerraMap.Views")]
        public void ShouldNotReferenceUiOrRendererAssemblies(string assemblyName)
        {
            // given
            string[] forbiddenNames =
                ["Avalonia", "Mapbox", "Maplibre", "Microsoft.AspNetCore.Components", "Microsoft.Maui"];

            // when
            IEnumerable<string> actualReferences = Assembly.Load(assemblyName)
                .GetReferencedAssemblies()
                    .Select(reference => reference.Name)
                        .Where(name => forbiddenNames.Any(forbiddenName =>
                            name.Contains(forbiddenName, StringComparison.OrdinalIgnoreCase)));

            // then
            actualReferences.Should().BeEmpty();
        }
    }
}
