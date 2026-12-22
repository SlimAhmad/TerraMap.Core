// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Layers;
using TerraMap.Core.Models.Services.Foundations.Capabilities;
using TerraMap.Views.Models.Views.MapViews;

namespace TerraMap.Views.Tests.Unit.Services.Views.MapViews
{
    public partial class MapViewServiceTests
    {
        [Fact]
        public async Task ShouldRetrieveMapViewAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            string randomMapSourceId = GetRandomString();
            string inputMapSourceId = randomMapSourceId;
            MapCapabilities retrievedMapCapabilities = CreateRandomMapCapabilities();

            var expectedMapView = new MapView
            {
                ProviderName = retrievedMapCapabilities.TileProviderName,

                Source = new MapSource
                {
                    Id = inputMapSourceId,
                    Type = MapSourceType.RasterTiles,
                    Attribution = retrievedMapCapabilities.Tiles.Attribution
                },

                Layer = new MapLayer
                {
                    Id = inputMapSourceId,
                    SourceId = inputMapSourceId,
                    Type = MapLayerType.Raster,
                    IsVisible = true,
                    Order = 0,
                    MinimumZoom = retrievedMapCapabilities.Tiles.MinimumZoom,
                    MaximumZoom = 24
                }
            };

            this.capabilityClientMock.Setup(client =>
                client.RetrieveMapCapabilitiesAsync(It.IsAny<CancellationToken>()))
                    .ReturnsAsync(retrievedMapCapabilities);

            // when
            MapView actualMapView =
                await this.mapViewService.RetrieveMapViewAsync(inputMapSourceId, cancellationToken);

            // then
            actualMapView.Should().BeEquivalentTo(expectedMapView);

            this.capabilityClientMock.Verify(client =>
                client.RetrieveMapCapabilitiesAsync(cancellationToken),
                    Times.Once);

            this.capabilityClientMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
