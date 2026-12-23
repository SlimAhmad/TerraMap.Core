// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading.Tasks;
using Moq;
using TerraMap.Abstractions.Annotations;
using TerraMap.Abstractions.Layers;

namespace TerraMap.Markers.Tests.Unit.Services.Foundations.MarkerLayers
{
    public partial class MarkerLayerServiceTests
    {
        [Fact]
        public async Task ShouldAddLayerWithAllMarkersAsync()
        {
            // given
            MarkerAnnotation inputMarker = CreateRandomMarker();
            List<MapFeature> expectedMapFeatures = CreateMapFeatures(inputMarker);
            SetupIsLayerCreated(isLayerCreated: false);

            // when
            await this.markerLayerService.ModifyAllMarkersAsync(
                [inputMarker],
                TestContext.Current.CancellationToken);

            // then
            VerifyIsLayerCreatedRead();

            this.mapBrokerMock.Verify(broker =>
                broker.InsertLayerAsync(
                    It.Is(SameAs(expectedMapFeatures)),
                    TestContext.Current.CancellationToken),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldModifyAllMarkersAsync()
        {
            // given
            MarkerAnnotation inputMarker = CreateRandomMarker();
            List<MapFeature> expectedMapFeatures = CreateMapFeatures(inputMarker);
            SetupIsLayerCreated(isLayerCreated: true);

            // when
            await this.markerLayerService.ModifyAllMarkersAsync(
                [inputMarker],
                TestContext.Current.CancellationToken);

            // then
            VerifyIsLayerCreatedRead();

            this.mapBrokerMock.Verify(broker =>
                broker.UpdateLayerAsync(
                    It.Is(SameAs(expectedMapFeatures)),
                    TestContext.Current.CancellationToken),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
