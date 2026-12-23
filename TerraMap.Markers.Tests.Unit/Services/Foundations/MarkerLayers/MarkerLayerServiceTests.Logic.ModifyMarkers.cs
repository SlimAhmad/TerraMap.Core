// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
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
        public async Task ShouldAddLayerWithMarkersAsync()
        {
            // given
            MarkerAnnotation inputMarker = CreateRandomMarker();
            TimeSpan inputDuration = TimeSpan.FromSeconds(GetRandomNumber());
            List<MapFeature> expectedMapFeatures = CreateMapFeatures(inputMarker);
            SetupIsLayerCreated(isLayerCreated: false);

            // when
            await this.markerLayerService.ModifyMarkersAsync(
                [inputMarker],
                inputDuration,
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
        public async Task ShouldModifyMarkersAsync()
        {
            // given
            MarkerAnnotation inputMarker = CreateRandomMarker();
            TimeSpan inputDuration = TimeSpan.FromSeconds(GetRandomNumber());
            List<MapFeature> expectedMapFeatures = CreateMapFeatures(inputMarker);
            SetupIsLayerCreated(isLayerCreated: true);

            // when
            await this.markerLayerService.ModifyMarkersAsync(
                [inputMarker],
                inputDuration,
                TestContext.Current.CancellationToken);

            // then
            VerifyIsLayerCreatedRead();

            this.mapBrokerMock.Verify(broker =>
                broker.UpdateFeaturesAsync(
                    It.Is(SameAs(expectedMapFeatures)),
                    inputDuration,
                    TestContext.Current.CancellationToken),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
