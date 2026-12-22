// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using TerraMap.Core.Clients.TerraMaps;
using TerraMap.Core.Models.Configurations;
using TerraMap.Views.Services.Views.MapViews;

namespace TerraMap.Views.Tests.Unit
{
    public class ServiceCollectionExtensionsTests
    {
        [Fact]
        public async Task ShouldRegisterClientAndViewServicesAsync()
        {
            // given
            var services = new ServiceCollection();

            // when
            services.AddTerraMap(new TerraMapConfiguration());
            await using ServiceProvider serviceProvider = services.BuildServiceProvider();

            // then
            serviceProvider.GetRequiredService<IMapViewService>().Should().NotBeNull();

            serviceProvider.GetRequiredService<ITerraMapClient>().Should().BeSameAs(
                serviceProvider.GetRequiredService<ITerraMapClient>());
        }

        [Fact]
        public void ShouldThrowOnRegisterIfConfigurationIsNull()
        {
            // given
            TerraMapConfiguration noTerraMapConfiguration = null;

            // when
            Action registerAction = () => new ServiceCollection().AddTerraMap(noTerraMapConfiguration);

            // then
            registerAction.Should().Throw<ArgumentNullException>();
        }
    }
}
