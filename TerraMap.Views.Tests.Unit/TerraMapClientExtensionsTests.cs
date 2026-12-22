// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Core.Clients.Capabilities;
using TerraMap.Core.Clients.TerraMaps;
using TerraMap.Core.Models.Services.Foundations.Capabilities;
using TerraMap.Views.Models.Views.MapViews;
using TerraMap.Views.Services.Views.MapViews;
using Tynamix.ObjectFiller;

namespace TerraMap.Views.Tests.Unit
{
    public class TerraMapClientExtensionsTests
    {
        [Fact]
        public async Task ShouldCreateMapViewServiceThatUsesClientAsync()
        {
            // given
            MapCapabilities mapCapabilities = new Filler<MapCapabilities>().Create();
            var capabilityClientMock = new Mock<ICapabilityClient>();
            var terraMapClientMock = new Mock<ITerraMapClient>();

            capabilityClientMock.Setup(client =>
                client.RetrieveMapCapabilitiesAsync(It.IsAny<CancellationToken>()))
                    .ReturnsAsync(mapCapabilities);

            terraMapClientMock.Setup(client => client.CapabilityClient)
                .Returns(capabilityClientMock.Object);

            // when
            IMapViewService mapViewService = terraMapClientMock.Object.CreateMapViewService();

            MapView mapView = await mapViewService.RetrieveMapViewAsync(
                mapSourceId: "streets",
                TestContext.Current.CancellationToken);

            // then
            mapView.ProviderName.Should().Be(mapCapabilities.TileProviderName);
        }

        [Fact]
        public void ShouldThrowOnCreateMapViewServiceIfClientIsNull()
        {
            // given
            ITerraMapClient noTerraMapClient = null;

            // when
            Action createAction = () => noTerraMapClient.CreateMapViewService();

            // then
            createAction.Should().Throw<ArgumentNullException>();
        }
    }
}
