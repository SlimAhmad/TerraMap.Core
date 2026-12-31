// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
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

        [Fact]
        public async Task ShouldConfigureClientWithLogsOfAppAsync()
        {
            // given
            ILoggerFactory loggerFactory = NullLoggerFactory.Instance;
            var actualLoggerFactories = new List<ILoggerFactory>();
            var services = new ServiceCollection();
            services.AddSingleton(loggerFactory);

            // when
            services.AddTerraMap(terraMapConfiguration =>
                actualLoggerFactories.Add(terraMapConfiguration.LoggerFactory));

            await using ServiceProvider serviceProvider = services.BuildServiceProvider();

            // then
            serviceProvider.GetRequiredService<IMapViewService>().Should().NotBeNull();

            serviceProvider.GetRequiredService<ITerraMapClient>().Should().BeSameAs(
                serviceProvider.GetRequiredService<ITerraMapClient>());

            actualLoggerFactories.Should().ContainSingle().Which.Should().BeSameAs(loggerFactory);
        }

        [Fact]
        public void ShouldThrowOnRegisterIfConfigureActionIsNull()
        {
            // given
            Action<TerraMapConfiguration> noConfigureAction = null;

            // when
            Action registerAction = () => new ServiceCollection().AddTerraMap(noConfigureAction);

            // then
            registerAction.Should().Throw<ArgumentNullException>();
        }
    }
}
