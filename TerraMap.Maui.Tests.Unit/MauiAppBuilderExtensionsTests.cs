// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Maui;
using Microsoft.Maui.Hosting;
using TerraMap.Core.Models.Configurations;
using TerraMap.Maui.Views.Bases;
using TerraMap.Views.Services.Views.MapViews;

namespace TerraMap.Maui.Tests.Unit
{
    public class MauiAppBuilderExtensionsTests
    {
        [Fact]
        public async Task ShouldRegisterServicesAndCanvasHandlerAsync()
        {
            // given
            var terraMapConfiguration = new TerraMapConfiguration();
            MauiAppBuilder mauiAppBuilder = MauiApp.CreateBuilder(useDefaults: false);

            // when
            MauiAppBuilder actualBuilder = mauiAppBuilder.UseTerraMap(terraMapConfiguration);

            // then
            actualBuilder.Should().BeSameAs(mauiAppBuilder);
            await using MauiApp mauiApp = mauiAppBuilder.Build();
            mauiApp.Services.GetRequiredService<IMapViewService>().Should().NotBeNull();

            mauiApp.Services.GetRequiredService<IMauiHandlersFactory>()
                .GetHandlerType(typeof(MapBase)).Should().NotBeNull();
        }

        [Fact]
        public void ShouldThrowArgumentNullExceptionIfConfigurationIsNull()
        {
            // given
            TerraMapConfiguration nullConfiguration = null;
            MauiAppBuilder mauiAppBuilder = MauiApp.CreateBuilder(useDefaults: false);

            // when
            Action useTerraMapAction = () => mauiAppBuilder.UseTerraMap(nullConfiguration);

            // then
            useTerraMapAction.Should().Throw<ArgumentNullException>();
        }

        [Fact]
        public async Task ShouldRegisterServicesWithConfigureActionAsync()
        {
            // given
            bool isConfigured = false;
            MauiAppBuilder mauiAppBuilder = MauiApp.CreateBuilder(useDefaults: false);

            // when
            MauiAppBuilder actualBuilder = mauiAppBuilder.UseTerraMap(_ => isConfigured = true);

            // then
            actualBuilder.Should().BeSameAs(mauiAppBuilder);
            await using MauiApp mauiApp = mauiAppBuilder.Build();
            mauiApp.Services.GetRequiredService<IMapViewService>().Should().NotBeNull();
            isConfigured.Should().BeTrue();

            mauiApp.Services.GetRequiredService<IMauiHandlersFactory>()
                .GetHandlerType(typeof(MapBase)).Should().NotBeNull();
        }
    }
}
